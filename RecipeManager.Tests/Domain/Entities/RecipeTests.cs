using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.Entities;
/// <summary>
/// Recipe（レシピ）のテスト。
/// 集約ルートとしての同一性、状態の変更、および変更に伴うリビジョンの進行を確認する。
/// 集約の内側でリビジョンが管理されることが、本クラスの中心的な性質となる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// DisplayName はテストエクスプローラーに表示される。
/// </summary>
[TestClass]
public class RecipeTests
{
    /// <summary>
    /// 各テストの出発点となるレシピを生成する。
    /// リビジョンは初版、レイヤー名は「レイヤーA」、縮小倍率は 1/5、露光量 20.0、
    /// フォーカス補正値 0.0、ショット2点という既定の状態とする。
    /// 変更後の状態を検証するテストが多いため、変更前の状態を1か所に集約している。
    /// なお、生成時の検証を確認するテストでは、何が原因で例外となったかを明確にするため
    /// 本メソッドを使わず、コンストラクタを直接呼び出している。
    /// </summary>
    private static Recipe CreateRecipe()
    {
        return new Recipe(
            new RecipeId("ABC-0001"),
            RecipeRevision.Initial,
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

    /// <summary>必要な要素をすべて指定して生成できることを確認する。</summary>
    [TestMethod("必要な要素を指定して生成できる")]
    public void Constructor_AllElementsSpecified_CreatesInstance()
    {
        var recipe = CreateRecipe();

        Assert.AreEqual(new RecipeId("ABC-0001"), recipe.Id);
        Assert.AreEqual(RecipeRevision.Initial, recipe.Revision);
        Assert.AreEqual("レイヤーA 標準条件", recipe.Name);
        Assert.AreEqual(new LayerName("レイヤーA"), recipe.LayerName);
        Assert.AreEqual(new Magnification(5), recipe.Magnification);
        Assert.AreEqual(new ReticleId("RT00001"), recipe.ReticleId);
        Assert.AreEqual(new ExposureDose(20.0), recipe.ExposureDose);
        Assert.AreEqual(new FocusOffset(0.0), recipe.FocusOffset);
        Assert.AreEqual(2, recipe.ShotLayout.Count);
    }

    /// <summary>名称を持たないレシピは選択できないため、生成できないことを確認する。</summary>
    [TestMethod("名称が空では生成できない")]
    public void Constructor_EmptyName_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new Recipe(
            new RecipeId("ABC-0001"),
            RecipeRevision.Initial,
            string.Empty,
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) })));
    }

    /// <summary>レイヤー名を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("レイヤー名がnullでは生成できない")]
    public void Constructor_NullLayerName_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new Recipe(
            new RecipeId("ABC-0001"),
            RecipeRevision.Initial,
            "レイヤーA 標準条件",
            null!,
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) })));
    }

    /// <summary>縮小倍率を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("縮小倍率がnullでは生成できない")]
    public void Constructor_NullMagnification_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new Recipe(
            new RecipeId("ABC-0001"),
            RecipeRevision.Initial,
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            null!,
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) })));
    }

    /// <summary>露光量を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("露光量がnullでは生成できない")]
    public void Constructor_NullExposureDose_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new Recipe(
            new RecipeId("ABC-0001"),
            RecipeRevision.Initial,
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            null!,
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) })));
    }

    /// <summary>ショットの配置を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("ショット配置がnullでは生成できない")]
    public void Constructor_NullShotLayout_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new Recipe(
            new RecipeId("ABC-0001"),
            RecipeRevision.Initial,
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            null!));
    }

    /// <summary>露光条件を変更できることを確認する。</summary>
    [TestMethod("露光条件を変更できる")]
    public void ChangeExposureCondition_ValidCondition_UpdatesDoseAndFocusOffset()
    {
        var recipe = CreateRecipe();

        recipe.ChangeExposureCondition(new ExposureDose(30.0), new FocusOffset(0.5));

        Assert.AreEqual(new ExposureDose(30.0), recipe.ExposureDose);
        Assert.AreEqual(new FocusOffset(0.5), recipe.FocusOffset);
    }

    /// <summary>
    /// 露光条件の変更によりリビジョンが進むことを確認する。
    /// リビジョンの管理は集約の内側で行われるため、呼び出し側が進める必要はない。
    /// </summary>
    [TestMethod("露光条件を変更するとリビジョンが進む")]
    public void ChangeExposureCondition_Changed_AdvancesRevision()
    {
        var recipe = CreateRecipe();

        recipe.ChangeExposureCondition(new ExposureDose(30.0), new FocusOffset(0.5));

        Assert.AreEqual(new RecipeRevision(2), recipe.Revision);
    }

    /// <summary>
    /// 露光量とフォーカス補正値が同時に変更されることを確認する。
    /// 一体で意味を持つ条件であるため、片方だけが変わった状態は作れない。
    /// </summary>
    [TestMethod("露光量とフォーカス補正値は同時に変更される")]
    public void ChangeExposureCondition_Changed_UpdatesBothAtOnce()
    {
        var recipe = CreateRecipe();

        recipe.ChangeExposureCondition(new ExposureDose(30.0), new FocusOffset(0.5));

        Assert.AreNotEqual(new ExposureDose(20.0), recipe.ExposureDose);
        Assert.AreNotEqual(new FocusOffset(0.0), recipe.FocusOffset);
    }

    /// <summary>ショットの配置を変更できることを確認する。</summary>
    [TestMethod("ショット配置を変更できる")]
    public void ChangeShotLayout_NewLayout_UpdatesShotLayout()
    {
        var recipe = CreateRecipe();

        recipe.ChangeShotLayout(new ShotLayout(new[] { new ShotPosition(5.0, 5.0) }));

        Assert.AreEqual(1, recipe.ShotLayout.Count);
    }

    /// <summary>ショット配置の変更によりリビジョンが進むことを確認する。</summary>
    [TestMethod("ショット配置を変更するとリビジョンが進む")]
    public void ChangeShotLayout_Changed_AdvancesRevision()
    {
        var recipe = CreateRecipe();

        recipe.ChangeShotLayout(new ShotLayout(new[] { new ShotPosition(5.0, 5.0) }));

        Assert.AreEqual(new RecipeRevision(2), recipe.Revision);
    }

    /// <summary>使用するレチクルを変更できることを確認する。</summary>
    [TestMethod("レチクルを変更できる")]
    public void ChangeReticle_NewReticleId_UpdatesReticleId()
    {
        var recipe = CreateRecipe();

        recipe.ChangeReticle(new ReticleId("RT00002"));

        Assert.AreEqual(new ReticleId("RT00002"), recipe.ReticleId);
    }

    /// <summary>レチクルの変更によりリビジョンが進むことを確認する。</summary>
    [TestMethod("レチクルを変更するとリビジョンが進む")]
    public void ChangeReticle_Changed_AdvancesRevision()
    {
        var recipe = CreateRecipe();

        recipe.ChangeReticle(new ReticleId("RT00002"));

        Assert.AreEqual(new RecipeRevision(2), recipe.Revision);
    }

    /// <summary>名称を変更できることを確認する。</summary>
    [TestMethod("名称を変更できる")]
    public void Rename_NewName_UpdatesName()
    {
        var recipe = CreateRecipe();

        recipe.Rename("レイヤーA 調整条件");

        Assert.AreEqual("レイヤーA 調整条件", recipe.Name);
    }

    /// <summary>
    /// 名称の変更ではリビジョンが進まないことを確認する。
    /// 露光の条件が変わっていないため、改訂には当たらないという業務上の判断による。
    /// </summary>
    [TestMethod("名称を変更してもリビジョンは進まない")]
    public void Rename_Changed_DoesNotAdvanceRevision()
    {
        var recipe = CreateRecipe();

        recipe.Rename("レイヤーA 調整条件");

        Assert.AreEqual(RecipeRevision.Initial, recipe.Revision);
    }

    /// <summary>変更後の名称も空にはできないことを確認する。</summary>
    [TestMethod("空の名称には変更できない")]
    public void Rename_EmptyName_ThrowsDomainException()
    {
        var recipe = CreateRecipe();

        Assert.ThrowsException<DomainException>(() => recipe.Rename(string.Empty));
    }

    /// <summary>
    /// 条件を変更してもレイヤー名と縮小倍率が変わらないことを確認する。
    /// これらはレシピの性格を定めるものであり、生成後に変更する手段を設けていない。
    /// </summary>
    [TestMethod("条件を変更してもレイヤー名と縮小倍率は変わらない")]
    public void ChangeCondition_Changed_KeepsLayerNameAndMagnification()
    {
        var recipe = CreateRecipe();

        recipe.ChangeExposureCondition(new ExposureDose(30.0), new FocusOffset(0.5));
        recipe.ChangeReticle(new ReticleId("RT00002"));

        Assert.AreEqual(new LayerName("レイヤーA"), recipe.LayerName);
        Assert.AreEqual(new Magnification(5), recipe.Magnification);
    }

    /// <summary>
    /// 変更を重ねるたびにリビジョンが進むことを確認する。
    /// リビジョンの進行が集約の内側で一貫して行われていることの確認となる。
    /// </summary>
    [TestMethod("変更を重ねるたびにリビジョンが進む")]
    public void Changes_Repeated_AdvanceRevisionEachTime()
    {
        var recipe = CreateRecipe();

        recipe.ChangeExposureCondition(new ExposureDose(30.0), new FocusOffset(0.5));
        recipe.ChangeShotLayout(new ShotLayout(new[] { new ShotPosition(5.0, 5.0) }));
        recipe.ChangeReticle(new ReticleId("RT00002"));

        Assert.AreEqual(new RecipeRevision(4), recipe.Revision);
    }

    /// <summary>
    /// 識別子が同じであれば、条件が異なっていても同じレシピとして扱われることを確認する。
    /// 集約ルートの同一性も識別子のみで決まる。
    /// </summary>
    [TestMethod("識別子が同じであれば条件が異なっても同一とみなされる")]
    public void Equals_SameIdDifferentCondition_ReturnsTrue()
    {
        var a = CreateRecipe();
        var b = CreateRecipe();

        b.ChangeExposureCondition(new ExposureDose(50.0), new FocusOffset(0.8));

        Assert.AreEqual(a, b);
    }

    /// <summary>識別子が異なれば別のレシピとして扱われることを確認する。</summary>
    [TestMethod("識別子が異なれば別物とみなされる")]
    public void Equals_DifferentId_ReturnsFalse()
    {
        var a = CreateRecipe();

        var b = new Recipe(
            new RecipeId("ABC-0002"),
            RecipeRevision.Initial,
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            new ReticleId("RT00001"),
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) }));

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// 同一とみなされる実体は、同じハッシュ値を持つことを確認する。
    /// 条件が異なっていても、識別子が同じであれば同じ値となる。
    /// </summary>
    [TestMethod("同一の実体は同じハッシュ値を持つ")]
    public void GetHashCode_SameId_ReturnsSameHashCode()
    {
        var a = CreateRecipe();
        var b = CreateRecipe();

        b.ChangeExposureCondition(new ExposureDose(50.0), new FocusOffset(0.8));

        Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
    }

    /// <summary>
    /// 条件を変更してもハッシュ値が変わらないことを確認する。
    /// ハッシュ値を識別子のみから算出しているため、状態の変化に影響されない。
    /// </summary>
    [TestMethod("条件を変更してもハッシュ値は変わらない")]
    public void GetHashCode_ConditionChanged_RemainsSame()
    {
        var recipe = CreateRecipe();

        var before = recipe.GetHashCode();
        recipe.ChangeExposureCondition(new ExposureDose(30.0), new FocusOffset(0.5));
        var after = recipe.GetHashCode();

        Assert.AreEqual(before, after);
    }
}