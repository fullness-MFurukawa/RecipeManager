using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.Factories;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.Factories;
/// <summary>
/// RecipeFactory（レシピのファクトリ）のテスト。
/// 新規作成・派生・復元という3つの状況ごとに、適用される生成規則を確認する。
/// 新規作成と派生ではリビジョンが初版となり、復元では保存されていたリビジョンが
/// そのまま用いられることが、本クラスで確認する中心的な性質となる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class RecipeFactoryTests
{
    /// <summary>
    /// 派生のテストで用いる、引き継ぎ元のレシピを生成する。
    /// リビジョンを 3 としているのは、派生版のリビジョンが初版に戻ることを
    /// 確認できるようにするためである。
    /// ファクトリを経由せずコンストラクタを直接呼び出しているのは、
    /// 検証対象であるファクトリの動作に、準備の処理が依存しないようにするためである。
    /// </summary>
    private static Recipe CreateSourceRecipe()
    {
        return new Recipe(
            new RecipeId("ABC-0001"),
            new RecipeRevision(3),
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[]
            {
                new ShotPosition(0.0, 0.0),
                new ShotPosition(10.0, 0.0),
            }));
    }

    /// <summary>新規作成したレシピが、指定した要素を持つことを確認する。</summary>
    [TestMethod("新規作成したレシピは指定した要素を持つ")]
    public void Create_AllElementsSpecified_ReturnsRecipeWithSpecifiedElements()
    {
        IRecipeFactory factory = new RecipeFactory();

        var recipe = factory.Create(
            new RecipeId("ABC-0001"),
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) }));

        Assert.AreEqual(new RecipeId("ABC-0001"), recipe.Id);
        Assert.AreEqual("レイヤーA 標準条件", recipe.Name);
        Assert.AreEqual(new LayerName("レイヤーA"), recipe.LayerName);
        Assert.AreEqual(new Magnification(5), recipe.Magnification);
        Assert.AreEqual(new ReticleId("RT00001"), recipe.ReticleId);
        Assert.AreEqual(new ExposureDose(20.0), recipe.ExposureDose);
        Assert.AreEqual(new FocusOffset(0.0), recipe.FocusOffset);
        Assert.AreEqual(1, recipe.ShotLayout.Count);
    }

    /// <summary>
    /// 新規作成したレシピのリビジョンが初版となることを確認する。
    /// Create はリビジョンを引数に取らないため、呼び出し側が誤った値を指定する余地がない。
    /// </summary>
    [TestMethod("新規作成したレシピのリビジョンは初版となる")]
    public void Create_Always_ReturnsRecipeWithInitialRevision()
    {
        IRecipeFactory factory = new RecipeFactory();

        var recipe = factory.Create(
            new RecipeId("ABC-0001"),
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) }));

        Assert.AreEqual(RecipeRevision.Initial, recipe.Revision);
    }

    /// <summary>派生版が、指定した新しい識別子と名称を持つことを確認する。</summary>
    [TestMethod("派生版は新しい識別子と名称を持つ")]
    public void Derive_NewIdAndName_ReturnsRecipeWithNewIdAndName()
    {
        IRecipeFactory factory = new RecipeFactory();
        var source = CreateSourceRecipe();

        var derived = factory.Derive(source, new RecipeId("ABC-0002"), "レイヤーA 調整条件");

        Assert.AreEqual(new RecipeId("ABC-0002"), derived.Id);
        Assert.AreEqual("レイヤーA 調整条件", derived.Name);
    }

    /// <summary>
    /// 派生版が、元のレシピの条件を引き継ぐことを確認する。
    /// レイヤー名と縮小倍率も引き継がれる。
    /// </summary>
    [TestMethod("派生版は元のレシピの条件を引き継ぐ")]
    public void Derive_FromSource_InheritsConditions()
    {
        IRecipeFactory factory = new RecipeFactory();
        var source = CreateSourceRecipe();

        var derived = factory.Derive(source, new RecipeId("ABC-0002"), "レイヤーA 調整条件");

        Assert.AreEqual(source.LayerName, derived.LayerName);
        Assert.AreEqual(source.Magnification, derived.Magnification);
        Assert.AreEqual(source.ReticleId, derived.ReticleId);
        Assert.AreEqual(source.ExposureDose, derived.ExposureDose);
        Assert.AreEqual(source.FocusOffset, derived.FocusOffset);
        Assert.AreEqual(source.ShotLayout, derived.ShotLayout);
    }

    /// <summary>
    /// 派生版のリビジョンが初版となることを確認する。
    /// 元のレシピのリビジョンは 3 であるが、派生版は独立したレシピであるため引き継がない。
    /// </summary>
    [TestMethod("派生版のリビジョンは初版となる")]
    public void Derive_FromRevisedSource_ReturnsRecipeWithInitialRevision()
    {
        IRecipeFactory factory = new RecipeFactory();
        var source = CreateSourceRecipe();

        var derived = factory.Derive(source, new RecipeId("ABC-0002"), "レイヤーA 調整条件");

        Assert.AreEqual(RecipeRevision.Initial, derived.Revision);
    }

    /// <summary>
    /// 派生版を作成しても、元のレシピが変更されないことを確認する。
    /// 派生は元のレシピの改訂ではないためである。
    /// </summary>
    [TestMethod("派生版を作成しても元のレシピは変更されない")]
    public void Derive_FromSource_DoesNotChangeSource()
    {
        IRecipeFactory factory = new RecipeFactory();
        var source = CreateSourceRecipe();

        factory.Derive(source, new RecipeId("ABC-0002"), "レイヤーA 調整条件");

        Assert.AreEqual(new RecipeId("ABC-0001"), source.Id);
        Assert.AreEqual("レイヤーA 標準条件", source.Name);
        Assert.AreEqual(new RecipeRevision(3), source.Revision);
    }

    /// <summary>
    /// 派生版が、元のレシピとは別のレシピとして扱われることを確認する。
    /// 条件が同じであっても、識別子が異なるためである。
    /// </summary>
    [TestMethod("派生版は元のレシピとは別のレシピとみなされる")]
    public void Derive_FromSource_ReturnsDifferentRecipe()
    {
        IRecipeFactory factory = new RecipeFactory();
        var source = CreateSourceRecipe();

        var derived = factory.Derive(source, new RecipeId("ABC-0002"), "レイヤーA 調整条件");

        Assert.AreNotEqual(source, derived);
    }

    /// <summary>引き継ぎ元のレシピを指定しない場合は、派生版を作成できないことを確認する。</summary>
    [TestMethod("元のレシピがnullでは派生版を作成できない")]
    public void Derive_NullSource_ThrowsArgumentNullException()
    {
        IRecipeFactory factory = new RecipeFactory();

        Assert.ThrowsException<ArgumentNullException>(
            () => factory.Derive(null!, new RecipeId("ABC-0002"), "レイヤーA 調整条件"));
    }

    /// <summary>
    /// 復元したレシピが、保存されていたリビジョンをそのまま持つことを確認する。
    /// 新規作成の規則（初版から始まる）が適用されないことの確認となる。
    /// </summary>
    [TestMethod("復元したレシピは保存されていたリビジョンを持つ")]
    public void Restore_SavedRevision_ReturnsRecipeWithSavedRevision()
    {
        IRecipeFactory factory = new RecipeFactory();

        var recipe = factory.Restore(
            new RecipeId("ABC-0001"),
            new RecipeRevision(5),
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) }));

        Assert.AreEqual(new RecipeRevision(5), recipe.Revision);
    }

    /// <summary>復元したレシピが、指定した要素を持つことを確認する。</summary>
    [TestMethod("復元したレシピは指定した要素を持つ")]
    public void Restore_AllElementsSpecified_ReturnsRecipeWithSpecifiedElements()
    {
        IRecipeFactory factory = new RecipeFactory();

        var recipe = factory.Restore(
            new RecipeId("ABC-0001"),
            new RecipeRevision(5),
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) }));

        Assert.AreEqual(new RecipeId("ABC-0001"), recipe.Id);
        Assert.AreEqual("レイヤーA 標準条件", recipe.Name);
        Assert.AreEqual(new LayerName("レイヤーA"), recipe.LayerName);
        Assert.AreEqual(new Magnification(5), recipe.Magnification);
        Assert.AreEqual(new ReticleId("RT00001"), recipe.ReticleId);
        Assert.AreEqual(new ExposureDose(20.0), recipe.ExposureDose);
        Assert.AreEqual(new FocusOffset(0.0), recipe.FocusOffset);
        Assert.AreEqual(1, recipe.ShotLayout.Count);
    }

    /// <summary>
    /// 復元においても不変条件が検証されることを確認する。
    /// 保存済みのデータが常に正しいとは限らないためである。
    /// </summary>
    [TestMethod("復元においても名称が空では生成できない")]
    public void Restore_EmptyName_ThrowsDomainException()
    {
        IRecipeFactory factory = new RecipeFactory();

        Assert.ThrowsException<DomainException>(() => factory.Restore(
            new RecipeId("ABC-0001"),
            new RecipeRevision(5),
            string.Empty,
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) })));
    }
}