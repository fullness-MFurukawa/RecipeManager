using External.RecipeDataAccess;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.Factories;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Infrastructure.Adapters;
using RecipeManager.Infrastructure.Exceptions;
using RecipeManager.Infrastructure.Repositories;

namespace RecipeManager.Tests.Infrastructure.Repositories;
/// <summary>
/// RecipeDbRepository（データアクセスライブラリを使用するレシピのリポジトリ）のテスト。
/// 取得と保存の結果が保存データと一致すること、およびライブラリの例外が
/// インフラストラクチャ層の例外に変換されることを検証する。
/// 
/// データアクセスライブラリ、Adapter、ファクトリには実際のクラスを用いる。
/// 研修用のライブラリはメモリ上にデータを保持するため、データベースを用意せずに検証できる。
/// 保存データはテストごとに用意し、他のテストの結果に依存しないようにしている。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class RecipeDbRepositoryTests
{
    /// <summary>
    /// テスト用のデータエンティティを生成する。
    /// 指定されたレシピ ID と名称を用いる以外は、既定の値とする。
    /// </summary>
    private static RecipeEntity CreateEntity(string recipeId, string name)
    {
        return new RecipeEntity
        {
            RecipeId = recipeId,
            Revision = 3,
            Name = name,
            LayerName = "レイヤーA",
            MagnificationDenominator = 5,
            ReticleId = "RT00001",
            ExposureDose = 20.0,
            FocusOffset = 0.5,
            Shots = new List<ShotEntity>
            {
                new ShotEntity { X = 0.0, Y = 0.0 },
                new ShotEntity { X = 10.0, Y = 0.0 }
            }
        };
    }

    /// <summary>
    /// 指定されたデータエンティティを保持する RecipeDataAccessor を生成する。
    /// </summary>
    private static RecipeDataAccessor CreateDataAccessor(params RecipeEntity[] entities)
    {
        return new RecipeDataAccessor(entities);
    }

    /// <summary>
    /// 検証対象のリポジトリを生成する。
    /// Adapter とファクトリは実際のクラスを用いる。
    /// </summary>
    private static RecipeDbRepository CreateRepository(RecipeDataAccessor dataAccessor)
    {
        return new RecipeDbRepository(
            dataAccessor,
            new RecipeRestoreAdapter(new RecipeFactory()),
            new RecipeEntityAdapter());
    }

    /// <summary>
    /// 保存の対象とするレシピを生成する。
    /// レシピ ID は「ABC-0009」、リビジョンは初版とする。
    /// </summary>
    private static Recipe CreateRecipe()
    {
        return new Recipe(
            new RecipeId("ABC-0009"),
            RecipeRevision.Initial,
            "レイヤーA 追加条件",
            new LayerName("レイヤーA"),
            new Magnification(4),
            new ReticleId("RT00002"),
            new ExposureDose(30.0),
            new FocusOffset(-0.5),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0), new ShotPosition(0.0, 10.0) }));
    }

    // ---- 1 件の取得（FindById） ----

    /// <summary>
    /// 保存されているレシピ ID を指定した場合、
    /// 保存データの各項目が、復元されたレシピの値と一致することを確認する。
    /// </summary>
    [TestMethod("取得_保存されているレシピIDを指定すると保存データの内容のレシピを返す")]
    public void FindById_StoredRecipeId_ReturnsRestoredRecipe()
    {
        var dataAccessor = CreateDataAccessor(CreateEntity("ABC-0001", "レイヤーA 標準条件"));
        var repository = CreateRepository(dataAccessor);

        var recipe = repository.FindById(new RecipeId("ABC-0001"));

        Assert.IsNotNull(recipe);
        Assert.AreEqual(new RecipeId("ABC-0001"), recipe.Id);
        Assert.AreEqual(3, recipe.Revision.Value);
        Assert.AreEqual("レイヤーA 標準条件", recipe.Name);
        Assert.AreEqual(new LayerName("レイヤーA"), recipe.LayerName);
        Assert.AreEqual(new Magnification(5), recipe.Magnification);
        Assert.AreEqual(new ReticleId("RT00001"), recipe.ReticleId);
        Assert.AreEqual(new ExposureDose(20.0), recipe.ExposureDose);
        Assert.AreEqual(new FocusOffset(0.5), recipe.FocusOffset);
        Assert.AreEqual(2, recipe.ShotLayout.Count);
        Assert.AreEqual(new ShotPosition(10.0, 0.0), recipe.ShotLayout.Positions[1]);
    }

    /// <summary>
    /// 保存されていないレシピ ID を指定した場合、null が返されることを確認する。
    /// 例外として扱うかは、呼び出し側が決定する。
    /// </summary>
    [TestMethod("取得_保存されていないレシピIDを指定するとnullを返す")]
    public void FindById_UnknownRecipeId_ReturnsNull()
    {
        var dataAccessor = CreateDataAccessor(CreateEntity("ABC-0001", "レイヤーA 標準条件"));
        var repository = CreateRepository(dataAccessor);

        var recipe = repository.FindById(new RecipeId("ABC-0002"));

        Assert.IsNull(recipe);
    }

    /// <summary>
    /// 保存データが業務ルールに違反している場合、
    /// 値オブジェクトがスローした DomainException が伝播することを確認する。
    /// 値域の詳細は ExposureDose のテストで検証済みであるため、代表的な 1 件のみを検証する。
    /// </summary>
    [TestMethod("取得_保存データが業務ルールに違反していればDomainExceptionが伝播する")]
    public void FindById_EntityViolatingBusinessRule_ThrowsDomainException()
    {
        var entity = CreateEntity("ABC-0001", "レイヤーA 標準条件");
        entity.ExposureDose = 0.0;
        var repository = CreateRepository(CreateDataAccessor(entity));

        Assert.ThrowsException<DomainException>(
            () => repository.FindById(new RecipeId("ABC-0001")));
    }

    /// <summary>
    /// ライブラリが例外をスローした場合、InternalException に変換され、
    /// 元の例外が InnerException として保持されることを確認する。
    /// </summary>
    [TestMethod("取得_ライブラリが例外をスローするとInternalExceptionに変換する")]
    public void FindById_DataAccessFails_ThrowsInternalException()
    {
        var dataAccessor = CreateDataAccessor(CreateEntity("ABC-0001", "レイヤーA 標準条件"));
        dataAccessor.SimulateFailure = true;
        var repository = CreateRepository(dataAccessor);

        var exception = Assert.ThrowsException<InternalException>(
            () => repository.FindById(new RecipeId("ABC-0001")));

        Assert.IsInstanceOfType(exception.InnerException, typeof(DataAccessException));
    }

    // ---- 一覧の取得（FindAll） ----

    /// <summary>
    /// 保存データが存在しない場合、空のリストが返されることを確認する。
    /// </summary>
    [TestMethod("一覧取得_保存データが存在しなければ空のリストを返す")]
    public void FindAll_NoEntities_ReturnsEmptyList()
    {
        var repository = CreateRepository(CreateDataAccessor());

        var recipes = repository.FindAll();

        Assert.AreEqual(0, recipes.Count);
    }

    /// <summary>
    /// 保存データが 2 件存在する場合、2 件のレシピが返されることを確認する。
    /// </summary>
    [TestMethod("一覧取得_保存データが2件存在すれば2件のレシピを返す")]
    public void FindAll_TwoEntities_ReturnsTwoRecipes()
    {
        var dataAccessor = CreateDataAccessor(
            CreateEntity("ABC-0001", "レイヤーA 標準条件"),
            CreateEntity("ABC-0002", "レイヤーA 評価条件"));
        var repository = CreateRepository(dataAccessor);

        var recipes = repository.FindAll();

        Assert.AreEqual(2, recipes.Count);
    }

    /// <summary>
    /// ライブラリが例外をスローした場合、InternalException に変換されることを確認する。
    /// </summary>
    [TestMethod("一覧取得_ライブラリが例外をスローするとInternalExceptionに変換する")]
    public void FindAll_DataAccessFails_ThrowsInternalException()
    {
        var dataAccessor = CreateDataAccessor();
        dataAccessor.SimulateFailure = true;
        var repository = CreateRepository(dataAccessor);

        Assert.ThrowsException<InternalException>(() => repository.FindAll());
    }

    // ---- 保存（Save） ----

    /// <summary>
    /// レシピを保存した場合、レシピの各項目が、保存データの値と一致することを確認する。
    /// </summary>
    [TestMethod("保存_レシピの内容と一致する保存データを登録する")]
    public void Save_NewRecipe_StoresEntity()
    {
        var dataAccessor = CreateDataAccessor();
        var repository = CreateRepository(dataAccessor);

        repository.Save(CreateRecipe());

        var entity = dataAccessor.Select("ABC-0009");
        Assert.IsNotNull(entity);
        Assert.AreEqual(1, entity.Revision);
        Assert.AreEqual("レイヤーA 追加条件", entity.Name);
        Assert.AreEqual("レイヤーA", entity.LayerName);
        Assert.AreEqual(4, entity.MagnificationDenominator);
        Assert.AreEqual("RT00002", entity.ReticleId);
        Assert.AreEqual(30.0, entity.ExposureDose);
        Assert.AreEqual(-0.5, entity.FocusOffset);
        Assert.AreEqual(2, entity.Shots.Count);
        Assert.AreEqual(10.0, entity.Shots[1].Y);
    }

    /// <summary>
    /// 保存済みのレシピを変更して保存した場合、保存データが置き換えられることを確認する。
    /// </summary>
    [TestMethod("保存_保存済みのレシピを変更して保存すると保存データを置き換える")]
    public void Save_StoredRecipe_ReplacesEntity()
    {
        var dataAccessor = CreateDataAccessor(CreateEntity("ABC-0001", "レイヤーA 標準条件"));
        var repository = CreateRepository(dataAccessor);
        var recipe = repository.FindById(new RecipeId("ABC-0001"));
        Assert.IsNotNull(recipe);

        recipe.ChangeExposureCondition(new ExposureDose(25.0), new FocusOffset(0.0));
        repository.Save(recipe);

        var entity = dataAccessor.Select("ABC-0001");
        Assert.IsNotNull(entity);
        Assert.AreEqual(4, entity.Revision);
        Assert.AreEqual(25.0, entity.ExposureDose);
        Assert.AreEqual(0.0, entity.FocusOffset);
    }

    /// <summary>
    /// 保存したレシピを取得した場合、保存した内容と一致することを確認する。
    /// 保存の変換と復元の変換が、対応していることの確認となる。
    /// </summary>
    [TestMethod("保存_保存したレシピを取得すると保存した内容と一致する")]
    public void Save_ThenFindById_ReturnsSameContent()
    {
        var repository = CreateRepository(CreateDataAccessor());
        var saved = CreateRecipe();

        repository.Save(saved);
        var found = repository.FindById(new RecipeId("ABC-0009"));

        Assert.IsNotNull(found);
        Assert.AreEqual(saved.Revision, found.Revision);
        Assert.AreEqual(saved.Name, found.Name);
        Assert.AreEqual(saved.LayerName, found.LayerName);
        Assert.AreEqual(saved.Magnification, found.Magnification);
        Assert.AreEqual(saved.ReticleId, found.ReticleId);
        Assert.AreEqual(saved.ExposureDose, found.ExposureDose);
        Assert.AreEqual(saved.FocusOffset, found.FocusOffset);
        Assert.AreEqual(saved.ShotLayout, found.ShotLayout);
    }

    /// <summary>
    /// ライブラリが例外をスローした場合、InternalException に変換されることを確認する。
    /// </summary>
    [TestMethod("保存_ライブラリが例外をスローするとInternalExceptionに変換する")]
    public void Save_DataAccessFails_ThrowsInternalException()
    {
        var dataAccessor = CreateDataAccessor();
        dataAccessor.SimulateFailure = true;
        var repository = CreateRepository(dataAccessor);

        Assert.ThrowsException<InternalException>(() => repository.Save(CreateRecipe()));
    }

    // ---- 引数の検査 ----

    /// <summary>レシピ ID を指定しない場合は取得できないことを確認する。</summary>
    [TestMethod("取得_レシピIDがnullでは取得できない")]
    public void FindById_NullId_ThrowsArgumentNullException()
    {
        var repository = CreateRepository(CreateDataAccessor());

        Assert.ThrowsException<ArgumentNullException>(() => repository.FindById(null!));
    }

    /// <summary>レシピを指定しない場合は保存できないことを確認する。</summary>
    [TestMethod("保存_レシピがnullでは保存できない")]
    public void Save_NullRecipe_ThrowsArgumentNullException()
    {
        var repository = CreateRepository(CreateDataAccessor());

        Assert.ThrowsException<ArgumentNullException>(() => repository.Save(null!));
    }

    /// <summary>
    /// ライブラリのクラスを指定しない場合は生成できないことを確認する。
    /// 他の引数についても、同じ方法で検証できる。
    /// </summary>
    [TestMethod("ライブラリのクラスがnullでは生成できない")]
    public void Constructor_NullDataAccessor_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new RecipeDbRepository(
                null!,
                new RecipeRestoreAdapter(new RecipeFactory()),
                new RecipeEntityAdapter()));
    }
}