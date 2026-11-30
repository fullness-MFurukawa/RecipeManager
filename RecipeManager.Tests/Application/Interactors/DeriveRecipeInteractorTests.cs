using RecipeManager.Application.Adapters;
using RecipeManager.Application.Commands;
using RecipeManager.Application.Exceptions;
using RecipeManager.Application.Interactors;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.Factories;
using RecipeManager.Domain.Services;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Tests.Fakes;

namespace RecipeManager.Tests.Application.Interactors;
/// <summary>
/// DeriveRecipeInteractor（ユースケース「レシピを編集して派生版を作成する」）のテスト。
/// ユースケースの手順が正しく進行することを検証する。
/// 
/// リポジトリには仮実装（フェイク）を用い、ファクトリ、ドメインサービス、Adapter には
/// 実際のクラスを用いる。これらは外部の資源に依存しないため、差し替える必要がない。
/// 業務ルールの境界値はドメイン層のテストで検証済みであるため、
/// 本テストでは業務ルールの違反を代表的な場合のみ検証する。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class DeriveRecipeInteractorTests
{
    /// <summary>
    /// 派生元のレシピ（ABC-0001）を保存したリポジトリを生成する。
    /// </summary>
    private static FakeRecipeRepository CreateRecipeRepository()
    {
        var recipeRepository = new FakeRecipeRepository();
        recipeRepository.Save(new Recipe(
            new RecipeId("ABC-0001"),
            RecipeRevision.Initial,
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) })));
        return recipeRepository;
    }

    /// <summary>
    /// 派生元のレシピが指定するレチクル（RT00001）を登録したリポジトリを生成する。
    /// </summary>
    private static FakeReticleRepository CreateReticleRepository()
    {
        var reticleRepository = new FakeReticleRepository();
        reticleRepository.Add(new Reticle(new ReticleId("RT00001"), "レイヤーA用"));
        return reticleRepository;
    }

    /// <summary>
    /// 検証対象の Interactor を生成する。
    /// リポジトリは指定された仮実装（フェイク）を用い、
    /// ファクトリ、ドメインサービス、Adapter は実際のクラスを用いる。
    /// </summary>
    private static DeriveRecipeInteractor CreateInteractor(
        FakeRecipeRepository recipeRepository,
        FakeReticleRepository reticleRepository)
    {
        return new DeriveRecipeInteractor(
            recipeRepository,
            new RecipeFactory(),
            new RecipeValidationService(reticleRepository, recipeRepository),
            new DeriveRecipeCommandAdapter(),
            new DeriveRecipeResultAdapter());
    }

    /// <summary>
    /// 既定の Command を生成する。
    /// ABC-0001 を派生元として、ABC-0002 を作成する内容とする。
    /// </summary>
    private static DeriveRecipeCommand CreateCommand()
    {
        return new DeriveRecipeCommand("ABC-0001", "ABC-0002", "レイヤーA 評価条件", 25.0, 0.5);
    }


    // ---- 正常な手順 ----

    /// <summary>
    /// Result の内容が、作成した派生版の内容と一致することを確認する。
    /// 派生版は初版として生成された後、露光条件の変更によってリビジョンが 1 つ進むため、
    /// リビジョンは 2 となる。
    /// </summary>
    [TestMethod("派生版の内容をResultとして返す")]
    public void Derive_ValidCommand_ReturnsResultOfDerivedRecipe()
    {
        var recipeRepository = CreateRecipeRepository();
        var interactor = CreateInteractor(recipeRepository, CreateReticleRepository());

        var result = interactor.Derive(CreateCommand());

        Assert.AreEqual("ABC-0002", result.RecipeId);
        Assert.AreEqual("レイヤーA 評価条件", result.Name);
        Assert.AreEqual(2, result.Revision);
        Assert.AreEqual(25.0, result.ExposureDose);
        Assert.AreEqual(0.5, result.FocusOffset);
    }

    // ---- 保存の結果 ----

    /// <summary>
    /// 派生版が保存され、その状態が期待する状態と一致することを確認する。
    /// 露光条件は Command の値に変更され、その他の項目は派生元から引き継がれる。
    /// </summary>
    [TestMethod("派生版を保存する")]
    public void Derive_ValidCommand_SavesDerivedRecipe()
    {
        var recipeRepository = CreateRecipeRepository();
        var interactor = CreateInteractor(recipeRepository, CreateReticleRepository());

        interactor.Derive(CreateCommand());

        var saved = recipeRepository.FindById(new RecipeId("ABC-0002"));
        Assert.IsNotNull(saved);
        Assert.AreEqual("レイヤーA 評価条件", saved.Name);
        Assert.AreEqual(2, saved.Revision.Value);
        Assert.AreEqual(new ExposureDose(25.0), saved.ExposureDose);
        Assert.AreEqual(new FocusOffset(0.5), saved.FocusOffset);
        Assert.AreEqual(new LayerName("レイヤーA"), saved.LayerName);
        Assert.AreEqual(new Magnification(5), saved.Magnification);
        Assert.AreEqual(new ReticleId("RT00001"), saved.ReticleId);
    }

    /// <summary>
    /// 派生版を作成しても、派生元のレシピが変更されていないことを確認する。
    /// </summary>
    [TestMethod("派生元のレシピは変更しない")]
    public void Derive_ValidCommand_DoesNotChangeSourceRecipe()
    {
        var recipeRepository = CreateRecipeRepository();
        var interactor = CreateInteractor(recipeRepository, CreateReticleRepository());

        interactor.Derive(CreateCommand());

        var source = recipeRepository.FindById(new RecipeId("ABC-0001"));
        Assert.IsNotNull(source);
        Assert.AreEqual(1, source.Revision.Value);
        Assert.AreEqual(new ExposureDose(20.0), source.ExposureDose);
        Assert.AreEqual(new FocusOffset(0.0), source.FocusOffset);
    }


    // ---- 対象が存在しない場合 ----

    /// <summary>
    /// 登録されていないレシピ ID を派生元に指定した場合、
    /// アプリケーション層の例外がスローされ、指定されたレシピ ID を保持していることを確認する。
    /// </summary>
    [TestMethod("派生元のレシピが存在しなければRecipeNotFoundExceptionをスローする")]
    public void Derive_UnregisteredSourceRecipeId_ThrowsRecipeNotFoundException()
    {
        var recipeRepository = CreateRecipeRepository();
        var interactor = CreateInteractor(recipeRepository, CreateReticleRepository());
        var command = new DeriveRecipeCommand("ABC-0009", "ABC-0002", "レイヤーA 評価条件", 25.0, 0.5);

        var exception = Assert.ThrowsException<RecipeNotFoundException>(
            () => interactor.Derive(command));

        Assert.AreEqual("ABC-0009", exception.RecipeId);
    }


    // ---- 業務ルールの違反 ----

    /// <summary>
    /// 露光量が範囲外である場合、
    /// 値オブジェクトがスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("露光量が範囲外であればDomainExceptionが伝播する")]
    public void Derive_ExposureDoseOutOfRange_ThrowsDomainException()
    {
        var recipeRepository = CreateRecipeRepository();
        var interactor = CreateInteractor(recipeRepository, CreateReticleRepository());
        var command = new DeriveRecipeCommand("ABC-0001", "ABC-0002", "レイヤーA 評価条件", -1.0, 0.5);

        Assert.ThrowsException<DomainException>(() => interactor.Derive(command));
    }

    /// <summary>
    /// 新しいレシピ ID が登録済みのレシピと重複する場合、
    /// ドメインサービスがスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("新しいレシピIDが重複していればDomainExceptionが伝播する")]
    public void Derive_DuplicatedNewRecipeId_ThrowsDomainException()
    {
        var recipeRepository = CreateRecipeRepository();
        var interactor = CreateInteractor(recipeRepository, CreateReticleRepository());
        var command = new DeriveRecipeCommand("ABC-0001", "ABC-0001", "レイヤーA 評価条件", 25.0, 0.5);

        Assert.ThrowsException<DomainException>(() => interactor.Derive(command));
    }

    /// <summary>
    /// 派生元のレシピが指定するレチクルが登録されていない場合、
    /// ドメインサービスがスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("レチクルが登録されていなければDomainExceptionが伝播する")]
    public void Derive_UnregisteredReticle_ThrowsDomainException()
    {
        var recipeRepository = CreateRecipeRepository();
        var interactor = CreateInteractor(recipeRepository, new FakeReticleRepository());

        Assert.ThrowsException<DomainException>(() => interactor.Derive(CreateCommand()));
    }

    // ---- 例外が発生した場合 ----

    /// <summary>
    /// 業務ルールの違反によって例外がスローされた場合、
    /// 派生版が保存されていないことを確認する。
    /// </summary>
    [TestMethod("業務ルールに違反した場合は派生版を保存しない")]
    public void Derive_UnregisteredReticle_DoesNotSaveDerivedRecipe()
    {
        var recipeRepository = CreateRecipeRepository();
        var interactor = CreateInteractor(recipeRepository, new FakeReticleRepository());

        Assert.ThrowsException<DomainException>(() => interactor.Derive(CreateCommand()));

        Assert.IsNull(recipeRepository.FindById(new RecipeId("ABC-0002")));
    }


    // ---- 引数の検査 ----

    /// <summary>Command を指定しない場合は実行できないことを確認する。</summary>
    [TestMethod("Commandがnullでは実行できない")]
    public void Derive_NullCommand_ThrowsArgumentNullException()
    {
        var interactor = CreateInteractor(CreateRecipeRepository(), CreateReticleRepository());

        Assert.ThrowsException<ArgumentNullException>(() => interactor.Derive(null!));
    }

    /// <summary>
    /// リポジトリを指定しない場合は生成できないことを確認する。
    /// 他の引数についても、同じ方法で検証できる。
    /// </summary>
    [TestMethod("リポジトリがnullでは生成できない")]
    public void Constructor_NullRecipeRepository_ThrowsArgumentNullException()
    {
        var recipeRepository = CreateRecipeRepository();

        Assert.ThrowsException<ArgumentNullException>(
            () => new DeriveRecipeInteractor(
                null!,
                new RecipeFactory(),
                new RecipeValidationService(CreateReticleRepository(), recipeRepository),
                new DeriveRecipeCommandAdapter(),
                new DeriveRecipeResultAdapter()));
    }
}
