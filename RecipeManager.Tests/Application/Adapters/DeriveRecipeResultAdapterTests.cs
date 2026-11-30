using RecipeManager.Application.Adapters;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Application.Adapters;
/// <summary>
/// DeriveRecipeResultAdapter のテスト。
/// レシピの各項目が、Result の組み込み型の項目に変換されることを検証する。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class DeriveRecipeResultAdapterTests
{
    /// <summary>
    /// テスト用のレシピを生成する。
    /// レシピ ID は「ABC-0002」、リビジョンは初版とする。
    /// </summary>
    private static Recipe CreateRecipe()
    {
        return new Recipe(
            new RecipeId("ABC-0002"),
            RecipeRevision.Initial,
            "レイヤーA 評価条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.5),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) }));
    }

    /// <summary>
    /// レシピの各項目が、Result の項目に変換されることを確認する。
    /// </summary>
    [TestMethod("レシピの各項目をResultに変換する")]
    public void Convert_Recipe_ReturnsResultMatchingRecipe()
    {
        var adapter = new DeriveRecipeResultAdapter();
        var recipe = CreateRecipe();

        var result = adapter.Convert(recipe);

        Assert.AreEqual("ABC-0002", result.RecipeId);
        Assert.AreEqual("レイヤーA 評価条件", result.Name);
        Assert.AreEqual(1, result.Revision);
        Assert.AreEqual(20.0, result.ExposureDose);
        Assert.AreEqual(0.5, result.FocusOffset);
    }

    /// <summary>
    /// 露光条件を変更したレシピを変換した場合、
    /// 変更後の値と、1 つ進んだリビジョンが Result に設定されることを確認する。
    /// </summary>
    [TestMethod("露光条件を変更したレシピは変更後の内容をResultに変換する")]
    public void Convert_RecipeAfterChangingExposureCondition_ReturnsChangedValues()
    {
        var adapter = new DeriveRecipeResultAdapter();
        var recipe = CreateRecipe();
        recipe.ChangeExposureCondition(new ExposureDose(25.0), new FocusOffset(0.0));

        var result = adapter.Convert(recipe);

        Assert.AreEqual(2, result.Revision);
        Assert.AreEqual(25.0, result.ExposureDose);
        Assert.AreEqual(0.0, result.FocusOffset);
    }

    /// <summary>レシピを指定しない場合は変換できないことを確認する。</summary>
    [TestMethod("レシピがnullでは変換できない")]
    public void Convert_NullRecipe_ThrowsArgumentNullException()
    {
        var adapter = new DeriveRecipeResultAdapter();

        Assert.ThrowsException<ArgumentNullException>(() => adapter.Convert(null!));
    }
}