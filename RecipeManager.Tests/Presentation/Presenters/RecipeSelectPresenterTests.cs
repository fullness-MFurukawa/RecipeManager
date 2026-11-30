using RecipeManager.Application.Exceptions;
using RecipeManager.Application.Results;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Presentation.Adapters;
using RecipeManager.Presentation.Presenters;
using RecipeManager.Tests.Fakes;

namespace RecipeManager.Tests.Presentation.Presenters;
/// <summary>
/// RecipeSelectPresenter（レシピ選択画面の Presenter）のテスト。
/// 利用者の操作に対する表示の依頼と、例外の種類に応じた通知を検証する。
/// 
/// IView とユースケースには仮実装（フェイク）を用い、Adapter には実際のクラスを用いる。
/// 画面を起動せずに、Presenter の動作を検証できる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class RecipeSelectPresenterTests
{
    /// <summary>技術的な障害の場合に表示される、定型のメッセージ。</summary>
    private const string UnexpectedErrorMessage =
        "システムで障害が発生しました。管理者に連絡してください。";

    /// <summary>
    /// 検証対象の Presenter を生成し、仮実装（フェイク）の View を設定する。
    /// </summary>
    private static RecipeSelectPresenter CreatePresenter(
        FakeSelectAndExecuteRecipeUsecase usecase,
        FakeRecipeSelectView view)
    {
        var presenter = new RecipeSelectPresenter(
            usecase,
            new RecipeSummaryViewModelAdapter(),
            new ExecutedRecipeViewModelAdapter());
        presenter.SetView(view);
        return presenter;
    }

    /// <summary>
    /// ユースケースが返す、実行対象のレシピの Result を生成する。
    /// </summary>
    private static ExecuteRecipeResult CreateExecuteResult()
    {
        return new ExecuteRecipeResult(
            "ABC-0001", "レイヤーA 標準条件", 3, "レイヤーA", 5, "RT00001", 20.0, 0.5, 2);
    }

    // ---- レシピの一覧の表示（LoadRecipes） ----

    /// <summary>
    /// ユースケースが返したレシピの一覧が、表示する形式で依頼されることを確認する。
    /// </summary>
    [TestMethod("一覧表示_ユースケースが返したレシピの一覧の表示を依頼する")]
    public void LoadRecipes_TwoRecipes_ShowsRecipes()
    {
        var usecase = new FakeSelectAndExecuteRecipeUsecase();
        usecase.RecipesToReturn.Add(new RecipeSummaryResult("ABC-0001", "レイヤーA 標準条件", 3));
        usecase.RecipesToReturn.Add(new RecipeSummaryResult("ABC-0002", "レイヤーA 評価条件", 1));
        var view = new FakeRecipeSelectView();
        var presenter = CreatePresenter(usecase, view);

        presenter.LoadRecipes();

        Assert.IsNotNull(view.ShownRecipes);
        Assert.AreEqual(2, view.ShownRecipes.Count);
        Assert.AreEqual("ABC-0001", view.ShownRecipes[0].RecipeId);
        Assert.AreEqual("レイヤーA 標準条件", view.ShownRecipes[0].Name);
        Assert.AreEqual("v3", view.ShownRecipes[0].Revision);
    }

    /// <summary>
    /// 技術的な障害が発生した場合、定型のメッセージが ShowError で通知されることを確認する。
    /// 例外のメッセージは、画面に表示されない。
    /// </summary>
    [TestMethod("一覧表示_技術的な障害が発生すると定型のメッセージをShowErrorで通知する")]
    public void LoadRecipes_UnexpectedException_ShowsError()
    {
        var usecase = new FakeSelectAndExecuteRecipeUsecase();
        usecase.ExceptionToThrow = new InvalidOperationException("技術的な情報を含むメッセージ");
        var view = new FakeRecipeSelectView();
        var presenter = CreatePresenter(usecase, view);

        presenter.LoadRecipes();

        Assert.AreEqual(UnexpectedErrorMessage, view.ErrorMessage);
        Assert.IsNull(view.ShownRecipes);
    }

    // ---- レシピの実行（Execute） ----

    /// <summary>
    /// レシピが選択されている場合、実行対象として確定したレシピの内容が、
    /// 表示する形式で依頼されることを確認する。
    /// </summary>
    [TestMethod("実行_レシピが選択されていればレシピの内容の表示を依頼する")]
    public void Execute_RecipeSelected_ShowsExecutedRecipe()
    {
        var usecase = new FakeSelectAndExecuteRecipeUsecase();
        usecase.ResultToReturn = CreateExecuteResult();
        var view = new FakeRecipeSelectView();
        view.SelectedRecipeId = "ABC-0001";
        var presenter = CreatePresenter(usecase, view);

        presenter.Execute();

        Assert.IsNotNull(view.ShownExecutedRecipe);
        Assert.AreEqual("ABC-0001", view.ShownExecutedRecipe.RecipeId);
        Assert.AreEqual("レイヤーA 標準条件", view.ShownExecutedRecipe.Name);
        Assert.AreEqual("v3", view.ShownExecutedRecipe.Revision);
        Assert.AreEqual("レイヤーA", view.ShownExecutedRecipe.LayerName);
        Assert.AreEqual("1/5", view.ShownExecutedRecipe.Magnification);
        Assert.AreEqual("RT00001", view.ShownExecutedRecipe.ReticleId);
        Assert.AreEqual("20.0 mJ/cm²", view.ShownExecutedRecipe.ExposureDose);
        Assert.AreEqual("0.50 μm", view.ShownExecutedRecipe.FocusOffset);
        Assert.AreEqual("2 ショット", view.ShownExecutedRecipe.ShotCount);
    }

    /// <summary>
    /// 選択されたレシピ ID が、Command としてユースケースに渡されることを確認する。
    /// </summary>
    [TestMethod("実行_選択されたレシピIDをCommandとしてユースケースに渡す")]
    public void Execute_RecipeSelected_PassesSelectedRecipeIdToUsecase()
    {
        var usecase = new FakeSelectAndExecuteRecipeUsecase();
        usecase.ResultToReturn = CreateExecuteResult();
        var view = new FakeRecipeSelectView();
        view.SelectedRecipeId = "ABC-0001";
        var presenter = CreatePresenter(usecase, view);

        presenter.Execute();

        Assert.IsNotNull(usecase.LastCommand);
        Assert.AreEqual("ABC-0001", usecase.LastCommand.RecipeId);
    }

    /// <summary>
    /// レシピが選択されていない場合、ユースケースが呼び出されず、
    /// ShowWarning で通知されることを確認する。
    /// </summary>
    [TestMethod("実行_レシピが選択されていなければユースケースを呼び出さずShowWarningで通知する")]
    public void Execute_NoRecipeSelected_ShowsWarningWithoutCallingUsecase()
    {
        var usecase = new FakeSelectAndExecuteRecipeUsecase();
        var view = new FakeRecipeSelectView();
        view.SelectedRecipeId = null;
        var presenter = CreatePresenter(usecase, view);

        presenter.Execute();

        Assert.AreEqual("レシピを選択してください。", view.WarningMessage);
        Assert.IsNull(usecase.LastCommand);
    }

    /// <summary>
    /// 業務ルールの違反が発生した場合、例外のメッセージが ShowWarning で通知されることを確認する。
    /// </summary>
    [TestMethod("実行_DomainExceptionが発生すると例外のメッセージをShowWarningで通知する")]
    public void Execute_DomainException_ShowsWarningWithExceptionMessage()
    {
        var usecase = new FakeSelectAndExecuteRecipeUsecase();
        usecase.ExceptionToThrow = new DomainException("レシピ ID の書式が正しくありません。");
        var view = new FakeRecipeSelectView();
        view.SelectedRecipeId = "abc-1";
        var presenter = CreatePresenter(usecase, view);

        presenter.Execute();

        Assert.AreEqual("レシピ ID の書式が正しくありません。", view.WarningMessage);
        Assert.IsNull(view.ErrorMessage);
    }

    /// <summary>
    /// 対象のレシピが存在しない場合、例外のメッセージが ShowWarning で通知されることを確認する。
    /// </summary>
    [TestMethod("実行_RecipeNotFoundExceptionが発生すると例外のメッセージをShowWarningで通知する")]
    public void Execute_RecipeNotFoundException_ShowsWarningWithExceptionMessage()
    {
        var usecase = new FakeSelectAndExecuteRecipeUsecase();
        var exception = new RecipeNotFoundException("ABC-0009");
        usecase.ExceptionToThrow = exception;
        var view = new FakeRecipeSelectView();
        view.SelectedRecipeId = "ABC-0009";
        var presenter = CreatePresenter(usecase, view);

        presenter.Execute();

        Assert.AreEqual(exception.Message, view.WarningMessage);
        Assert.IsNull(view.ErrorMessage);
    }

    /// <summary>
    /// 技術的な障害が発生した場合、定型のメッセージが ShowError で通知されることを確認する。
    /// 例外のメッセージは、画面に表示されない。
    /// </summary>
    [TestMethod("実行_技術的な障害が発生すると定型のメッセージをShowErrorで通知する")]
    public void Execute_UnexpectedException_ShowsError()
    {
        var usecase = new FakeSelectAndExecuteRecipeUsecase();
        usecase.ExceptionToThrow = new InvalidOperationException("技術的な情報を含むメッセージ");
        var view = new FakeRecipeSelectView();
        view.SelectedRecipeId = "ABC-0001";
        var presenter = CreatePresenter(usecase, view);

        presenter.Execute();

        Assert.AreEqual(UnexpectedErrorMessage, view.ErrorMessage);
        Assert.IsNull(view.WarningMessage);
    }

    // ---- 引数と状態の検査 ----

    /// <summary>
    /// View が設定されていない場合は、操作できないことを確認する。
    /// </summary>
    [TestMethod("Viewが設定されていなければ実行できない")]
    public void Execute_ViewNotSet_ThrowsInvalidOperationException()
    {
        var presenter = new RecipeSelectPresenter(
            new FakeSelectAndExecuteRecipeUsecase(),
            new RecipeSummaryViewModelAdapter(),
            new ExecutedRecipeViewModelAdapter());

        Assert.ThrowsException<InvalidOperationException>(() => presenter.Execute());
    }

    /// <summary>View を指定しない場合は設定できないことを確認する。</summary>
    [TestMethod("Viewがnullでは設定できない")]
    public void SetView_NullView_ThrowsArgumentNullException()
    {
        var presenter = new RecipeSelectPresenter(
            new FakeSelectAndExecuteRecipeUsecase(),
            new RecipeSummaryViewModelAdapter(),
            new ExecutedRecipeViewModelAdapter());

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
            () => new RecipeSelectPresenter(
                null!,
                new RecipeSummaryViewModelAdapter(),
                new ExecutedRecipeViewModelAdapter()));
    }
}
