using RecipeManager.Application.Adapters;
using RecipeManager.Application.Commands;
using RecipeManager.Application.Exceptions;
using RecipeManager.Application.Interactors;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Tests.Fakes;

namespace RecipeManager.Tests.Application.Interactors;
/// <summary>
/// SelectAndExecuteRecipeInteractor（ユースケース「レシピを選択して実行する」）のテスト。
/// ユースケースの手順が正しく進行することを検証する。
/// 
/// リポジトリには仮実装（フェイク）を用い、Adapter には実際のクラスを用いる。
/// Adapter は外部の資源に依存しないため、差し替える必要がない。
/// 業務ルールの境界値はドメイン層のテストで検証済みであるため、
/// 本テストでは業務ルールの違反を代表的な 1 件のみ検証する。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class SelectAndExecuteRecipeInteractorTests
{
    /// <summary>
    /// テスト用のレシピを生成する。
    /// 指定されたレシピ ID と名称を用いる以外は、既定の条件とする。
    /// </summary>
    private static Recipe CreateRecipe(RecipeId recipeId, string name)
    {
        return new Recipe(
            recipeId,
            RecipeRevision.Initial,
            name,
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.5),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) }));
    }

    /// <summary>
    /// 検証対象の Interactor を生成する。
    /// リポジトリは指定された仮実装（フェイク）を用い、Adapter は実際のクラスを用いる。
    /// </summary>
    private static SelectAndExecuteRecipeInteractor CreateInteractor(
        FakeRecipeRepository recipeRepository)
    {
        return new SelectAndExecuteRecipeInteractor(
            recipeRepository,
            new ExecuteRecipeCommandAdapter(),
            new RecipeSummaryResultAdapter(),
            new ExecuteRecipeResultAdapter());
    }

    // ---- レシピの一覧の取得（GetRecipes） ----

    /// <summary>
    /// レシピが 1 件も登録されていない場合、空のリストが返されることを確認する。
    /// </summary>
    [TestMethod("一覧取得_レシピが登録されていなければ空のリストを返す")]
    public void GetRecipes_NoRecipes_ReturnsEmptyList()
    {
        var recipeRepository = new FakeRecipeRepository();
        var interactor = CreateInteractor(recipeRepository);

        var results = interactor.GetRecipes();

        Assert.AreEqual(0, results.Count);
    }

    /// <summary>
    /// レシピが 2 件登録されている場合、2 件の Result が返されることを確認する。
    /// </summary>
    [TestMethod("一覧取得_レシピが2件登録されていれば2件を返す")]
    public void GetRecipes_TwoRecipes_ReturnsTwoResults()
    {
        var recipeRepository = new FakeRecipeRepository();
        recipeRepository.Save(CreateRecipe(new RecipeId("ABC-0001"), "レイヤーA 標準条件"));
        recipeRepository.Save(CreateRecipe(new RecipeId("ABC-0002"), "レイヤーA 評価条件"));
        var interactor = CreateInteractor(recipeRepository);

        var results = interactor.GetRecipes();

        Assert.AreEqual(2, results.Count);
    }

    /// <summary>
    /// 返された Result の内容が、登録されているレシピの内容と一致することを確認する。
    /// </summary>
    [TestMethod("一覧取得_Resultの内容は登録されているレシピと一致する")]
    public void GetRecipes_RegisteredRecipe_ResultMatchesRecipe()
    {
        var recipeRepository = new FakeRecipeRepository();
        recipeRepository.Save(CreateRecipe(new RecipeId("ABC-0001"), "レイヤーA 標準条件"));
        var interactor = CreateInteractor(recipeRepository);

        var results = interactor.GetRecipes();

        Assert.AreEqual("ABC-0001", results[0].RecipeId);
        Assert.AreEqual("レイヤーA 標準条件", results[0].Name);
        Assert.AreEqual(1, results[0].Revision);
    }

    // ---- レシピの実行（Execute） ----

    /// <summary>
    /// 登録されているレシピ ID を指定した場合、
    /// Result の内容がレシピの内容と一致することを確認する。
    /// </summary>
    [TestMethod("実行_登録されているレシピIDを指定するとレシピの内容を返す")]
    public void Execute_RegisteredRecipeId_ReturnsResultMatchingRecipe()
    {
        var recipeRepository = new FakeRecipeRepository();
        recipeRepository.Save(CreateRecipe(new RecipeId("ABC-0001"), "レイヤーA 標準条件"));
        var interactor = CreateInteractor(recipeRepository);

        var result = interactor.Execute(new ExecuteRecipeCommand("ABC-0001"));

        Assert.AreEqual("ABC-0001", result.RecipeId);
        Assert.AreEqual("レイヤーA 標準条件", result.Name);
        Assert.AreEqual(1, result.Revision);
        Assert.AreEqual("レイヤーA", result.LayerName);
        Assert.AreEqual(5, result.MagnificationDenominator);
        Assert.AreEqual("RT00001", result.ReticleId);
        Assert.AreEqual(20.0, result.ExposureDose);
        Assert.AreEqual(0.5, result.FocusOffset);
        Assert.AreEqual(1, result.ShotCount);
    }

    /// <summary>
    /// 登録されていないレシピ ID を指定した場合、
    /// アプリケーション層の例外がスローされることを確認する。
    /// </summary>
    [TestMethod("実行_登録されていないレシピIDを指定するとRecipeNotFoundExceptionをスローする")]
    public void Execute_UnregisteredRecipeId_ThrowsRecipeNotFoundException()
    {
        var recipeRepository = new FakeRecipeRepository();
        recipeRepository.Save(CreateRecipe(new RecipeId("ABC-0001"), "レイヤーA 標準条件"));
        var interactor = CreateInteractor(recipeRepository);

        Assert.ThrowsException<RecipeNotFoundException>(
            () => interactor.Execute(new ExecuteRecipeCommand("ABC-0002")));
    }

    /// <summary>
    /// 例外が、指定されたレシピ ID を保持していることを確認する。
    /// 利用者が原因を特定できる情報を含める必要があるため。
    /// </summary>
    [TestMethod("実行_例外は指定されたレシピIDを保持する")]
    public void Execute_UnregisteredRecipeId_ExceptionHoldsRecipeId()
    {
        var recipeRepository = new FakeRecipeRepository();
        var interactor = CreateInteractor(recipeRepository);

        var exception = Assert.ThrowsException<RecipeNotFoundException>(
            () => interactor.Execute(new ExecuteRecipeCommand("ABC-0002")));

        Assert.AreEqual("ABC-0002", exception.RecipeId);
    }

    /// <summary>
    /// 書式が正しくないレシピ ID を指定した場合、
    /// 値オブジェクトがスローした DomainException が伝播することを確認する。
    /// 書式の詳細は RecipeId のテストで検証済みであるため、代表的な 1 件のみを検証する。
    /// </summary>
    [TestMethod("実行_書式が正しくないレシピIDを指定するとDomainExceptionが伝播する")]
    public void Execute_InvalidRecipeIdFormat_ThrowsDomainException()
    {
        var recipeRepository = new FakeRecipeRepository();
        var interactor = CreateInteractor(recipeRepository);

        Assert.ThrowsException<DomainException>(
            () => interactor.Execute(new ExecuteRecipeCommand("abc-1")));
    }

    // ---- 引数の検査 ----

    /// <summary>Command を指定しない場合は実行できないことを確認する。</summary>
    [TestMethod("実行_Commandがnullでは実行できない")]
    public void Execute_NullCommand_ThrowsArgumentNullException()
    {
        var interactor = CreateInteractor(new FakeRecipeRepository());

        Assert.ThrowsException<ArgumentNullException>(
            () => interactor.Execute(null!));
    }

    /// <summary>リポジトリを指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("リポジトリがnullでは生成できない")]
    public void Constructor_NullRecipeRepository_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new SelectAndExecuteRecipeInteractor(
                null!,
                new ExecuteRecipeCommandAdapter(),
                new RecipeSummaryResultAdapter(),
                new ExecuteRecipeResultAdapter()));
    }

    /// <summary>Command の Adapter を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("CommandのAdapterがnullでは生成できない")]
    public void Constructor_NullCommandAdapter_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new SelectAndExecuteRecipeInteractor(
                new FakeRecipeRepository(),
                null!,
                new RecipeSummaryResultAdapter(),
                new ExecuteRecipeResultAdapter()));
    }

    /// <summary>一覧用の Result の Adapter を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("一覧用のResultのAdapterがnullでは生成できない")]
    public void Constructor_NullSummaryResultAdapter_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new SelectAndExecuteRecipeInteractor(
                new FakeRecipeRepository(),
                new ExecuteRecipeCommandAdapter(),
                null!,
                new ExecuteRecipeResultAdapter()));
    }

    /// <summary>実行用の Result の Adapter を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("実行用のResultのAdapterがnullでは生成できない")]
    public void Constructor_NullExecuteResultAdapter_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new SelectAndExecuteRecipeInteractor(
                new FakeRecipeRepository(),
                new ExecuteRecipeCommandAdapter(),
                new RecipeSummaryResultAdapter(),
                null!));
    }
}