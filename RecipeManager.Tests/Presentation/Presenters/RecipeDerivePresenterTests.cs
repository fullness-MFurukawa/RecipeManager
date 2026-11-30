using RecipeManager.Application.Exceptions;
using RecipeManager.Application.Results;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Presentation.Adapters;
using RecipeManager.Presentation.Presenters;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Tests.Fakes;

namespace RecipeManager.Tests.Presentation.Presenters;
/// <summary>
/// RecipeDerivePresenter（派生版作成画面の Presenter）のテスト。
/// 入力値の受け渡し、表示の依頼、例外の種類に応じた通知を検証する。
/// 
/// IView とユースケースには仮実装（フェイク）を用い、Adapter には実際のクラスを用いる。
/// 画面を起動せずに、Presenter の動作を検証できる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class RecipeDerivePresenterTests
{
    /// <summary>技術的な障害の場合に表示される、定型のメッセージ。</summary>
    private const string UnexpectedErrorMessage =
        "システムで障害が発生しました。管理者に連絡してください。";

    /// <summary>
    /// 検証対象の Presenter を生成し、仮実装（フェイク）の View を設定する。
    /// </summary>
    private static RecipeDerivePresenter CreatePresenter(
        FakeDeriveRecipeUsecase usecase,
        FakeRecipeDeriveView view)
    {
        var presenter = new RecipeDerivePresenter(
            usecase,
            new DeriveRecipeInputViewModelAdapter(),
            new DerivedRecipeViewModelAdapter());
        presenter.SetView(view);
        return presenter;
    }

    /// <summary>
    /// 画面で入力されている値を生成する。
    /// 露光量とフォーカス補正値は、テストごとに指定する。
    /// </summary>
    private static DeriveRecipeInputViewModel CreateInput(string exposureDose, string focusOffset)
    {
        return new DeriveRecipeInputViewModel(
            "ABC-0001", "ABC-0003", "レイヤーA 派生版", exposureDose, focusOffset);
    }

    /// <summary>
    /// ユースケースが返す、作成した派生版の Result を生成する。
    /// </summary>
    private static DeriveRecipeResult CreateDeriveResult()
    {
        return new DeriveRecipeResult("ABC-0003", "レイヤーA 派生版", 2, 25.0, 0.5);
    }


    // ---- 入力値の受け渡しと表示 ----

    /// <summary>
    /// 画面の入力値が Command に変換され、ユースケースに渡されることを確認する。
    /// 文字列で入力された露光量とフォーカス補正値は、数値に変換される。
    /// </summary>
    [TestMethod("作成_入力値をCommandに変換してユースケースに渡す")]
    public void Derive_ValidInput_PassesCommandToUsecase()
    {
        var usecase = new FakeDeriveRecipeUsecase();
        usecase.ResultToReturn = CreateDeriveResult();
        var view = new FakeRecipeDeriveView();
        view.Input = CreateInput("25.0", "0.5");
        var presenter = CreatePresenter(usecase, view);

        presenter.Derive();

        Assert.IsNotNull(usecase.LastCommand);
        Assert.AreEqual("ABC-0001", usecase.LastCommand.SourceRecipeId);
        Assert.AreEqual("ABC-0003", usecase.LastCommand.NewRecipeId);
        Assert.AreEqual("レイヤーA 派生版", usecase.LastCommand.NewName);
        Assert.AreEqual(25.0, usecase.LastCommand.ExposureDose);
        Assert.AreEqual(0.5, usecase.LastCommand.FocusOffset);
    }

    /// <summary>
    /// 作成した派生版の内容が、表示する形式で依頼されることを確認する。
    /// </summary>
    [TestMethod("作成_作成した派生版の内容の表示を依頼する")]
    public void Derive_ValidInput_ShowsDerivedRecipe()
    {
        var usecase = new FakeDeriveRecipeUsecase();
        usecase.ResultToReturn = CreateDeriveResult();
        var view = new FakeRecipeDeriveView();
        view.Input = CreateInput("25.0", "0.5");
        var presenter = CreatePresenter(usecase, view);

        presenter.Derive();

        Assert.IsNotNull(view.ShownDerivedRecipe);
        Assert.AreEqual("ABC-0003", view.ShownDerivedRecipe.RecipeId);
        Assert.AreEqual("レイヤーA 派生版", view.ShownDerivedRecipe.Name);
        Assert.AreEqual("v2", view.ShownDerivedRecipe.Revision);
        Assert.AreEqual("25.0 mJ/cm²", view.ShownDerivedRecipe.ExposureDose);
        Assert.AreEqual("0.50 μm", view.ShownDerivedRecipe.FocusOffset);
        Assert.IsNull(view.WarningMessage);
        Assert.IsNull(view.ErrorMessage);
    }


    // ---- 入力の誤り ----

    /// <summary>
    /// 露光量を数値として解釈できない場合、ユースケースが呼び出されず、
    /// ShowWarning で通知されることを確認する。
    /// </summary>
    [TestMethod("作成_露光量を数値として解釈できなければユースケースを呼び出さずShowWarningで通知する")]
    public void Derive_NonNumericExposureDose_ShowsWarningWithoutCallingUsecase()
    {
        var usecase = new FakeDeriveRecipeUsecase();
        var view = new FakeRecipeDeriveView();
        view.Input = CreateInput("abc", "0.5");
        var presenter = CreatePresenter(usecase, view);

        presenter.Derive();

        Assert.AreEqual("露光量には数値を入力してください。", view.WarningMessage);
        Assert.IsNull(view.ErrorMessage);
        Assert.IsNull(usecase.LastCommand);
    }

    /// <summary>
    /// フォーカス補正値が入力されていない場合、ユースケースが呼び出されず、
    /// ShowWarning で通知されることを確認する。
    /// </summary>
    [TestMethod("作成_フォーカス補正値が入力されていなければユースケースを呼び出さずShowWarningで通知する")]
    public void Derive_EmptyFocusOffset_ShowsWarningWithoutCallingUsecase()
    {
        var usecase = new FakeDeriveRecipeUsecase();
        var view = new FakeRecipeDeriveView();
        view.Input = CreateInput("25.0", "");
        var presenter = CreatePresenter(usecase, view);

        presenter.Derive();

        Assert.AreEqual("フォーカス補正値には数値を入力してください。", view.WarningMessage);
        Assert.IsNull(view.ErrorMessage);
        Assert.IsNull(usecase.LastCommand);
    }


    // ---- ユースケースからの例外 ----

    /// <summary>
    /// 業務ルールの違反が発生した場合、例外のメッセージが ShowWarning で通知されることを確認する。
    /// </summary>
    [TestMethod("作成_DomainExceptionが発生すると例外のメッセージをShowWarningで通知する")]
    public void Derive_DomainException_ShowsWarningWithExceptionMessage()
    {
        var usecase = new FakeDeriveRecipeUsecase();
        usecase.ExceptionToThrow = new DomainException("レシピ ID の書式が正しくありません。");
        var view = new FakeRecipeDeriveView();
        view.Input = CreateInput("25.0", "0.5");
        var presenter = CreatePresenter(usecase, view);

        presenter.Derive();

        Assert.AreEqual("レシピ ID の書式が正しくありません。", view.WarningMessage);
        Assert.IsNull(view.ErrorMessage);
    }

    /// <summary>
    /// 派生元のレシピが存在しない場合、例外のメッセージが ShowWarning で通知されることを確認する。
    /// </summary>
    [TestMethod("作成_RecipeNotFoundExceptionが発生すると例外のメッセージをShowWarningで通知する")]
    public void Derive_RecipeNotFoundException_ShowsWarningWithExceptionMessage()
    {
        var usecase = new FakeDeriveRecipeUsecase();
        var exception = new RecipeNotFoundException("ABC-0001");
        usecase.ExceptionToThrow = exception;
        var view = new FakeRecipeDeriveView();
        view.Input = CreateInput("25.0", "0.5");
        var presenter = CreatePresenter(usecase, view);

        presenter.Derive();

        Assert.AreEqual(exception.Message, view.WarningMessage);
        Assert.IsNull(view.ErrorMessage);
    }


    // ---- 障害 ----

    /// <summary>
    /// 技術的な障害が発生した場合、定型のメッセージが ShowError で通知されることを確認する。
    /// 例外のメッセージは、画面に表示されない。
    /// </summary>
    [TestMethod("作成_技術的な障害が発生すると定型のメッセージをShowErrorで通知する")]
    public void Derive_UnexpectedException_ShowsError()
    {
        var usecase = new FakeDeriveRecipeUsecase();
        usecase.ExceptionToThrow = new InvalidOperationException("技術的な情報を含むメッセージ");
        var view = new FakeRecipeDeriveView();
        view.Input = CreateInput("25.0", "0.5");
        var presenter = CreatePresenter(usecase, view);

        presenter.Derive();

        Assert.AreEqual(UnexpectedErrorMessage, view.ErrorMessage);
        Assert.IsNull(view.WarningMessage);
    }


    // ---- 引数と状態の検査 ----

    /// <summary>
    /// View が設定されていない場合は、操作できないことを確認する。
    /// </summary>
    [TestMethod("Viewが設定されていなければ作成できない")]
    public void Derive_ViewNotSet_ThrowsInvalidOperationException()
    {
        var presenter = new RecipeDerivePresenter(
            new FakeDeriveRecipeUsecase(),
            new DeriveRecipeInputViewModelAdapter(),
            new DerivedRecipeViewModelAdapter());

        Assert.ThrowsException<InvalidOperationException>(() => presenter.Derive());
    }

    /// <summary>View を指定しない場合は設定できないことを確認する。</summary>
    [TestMethod("Viewがnullでは設定できない")]
    public void SetView_NullView_ThrowsArgumentNullException()
    {
        var presenter = new RecipeDerivePresenter(
            new FakeDeriveRecipeUsecase(),
            new DeriveRecipeInputViewModelAdapter(),
            new DerivedRecipeViewModelAdapter());

        Assert.ThrowsException<ArgumentNullException>(() => presenter.SetView(null!));
    }

    /// <summary>
    /// ユースケースを指定しない場合は生成できないことを確認する。
    /// 他の引数についても、同じ方法で検証できる。
    /// </summary>
    [TestMethod("ユースケースがnullでは生成できない")]
    public void Constructor_NullUsecase_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new RecipeDerivePresenter(
                null!,
                new DeriveRecipeInputViewModelAdapter(),
                new DerivedRecipeViewModelAdapter()));
    }
}
