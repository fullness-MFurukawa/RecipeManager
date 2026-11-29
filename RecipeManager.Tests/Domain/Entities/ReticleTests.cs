using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.Entities;
/// <summary>
/// Reticle（レチクル）のテスト。
/// 生成時の検査、名称の変更、および識別子による同一性を確認する。
/// 値オブジェクトのテストと対比して、同一性が識別子のみで決まることを示す。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class ReticleTests
{
    /// <summary>識別子と名称を指定して生成できることを確認する。</summary>
    [TestMethod("識別子と名称を指定して生成できる")]
    public void Constructor_IdAndNameSpecified_CreatesInstance()
    {
        var reticle = new Reticle(new ReticleId("RT00001"), "レイヤーA用レチクル");

        Assert.AreEqual(new ReticleId("RT00001"), reticle.Id);
        Assert.AreEqual("レイヤーA用レチクル", reticle.Name);
    }

    /// <summary>名称を持たないレチクルは成立しないため、生成できないことを確認する。</summary>
    [TestMethod("名称が空では生成できない")]
    public void Constructor_EmptyName_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(
            () => new Reticle(new ReticleId("RT00001"), string.Empty));
    }

    /// <summary>
    /// 識別子を指定しない場合はプログラムの誤りであるため、
    /// ArgumentNullException が送出されることを確認する。
    /// </summary>
    [TestMethod("識別子がnullでは生成できない")]
    public void Constructor_NullId_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new Reticle(null!, "レイヤーA用レチクル"));
    }

    /// <summary>名称を変更できることを確認する。</summary>
    [TestMethod("名称を変更できる")]
    public void Rename_NewName_UpdatesName()
    {
        var reticle = new Reticle(new ReticleId("RT00001"), "レイヤーA用レチクル");

        reticle.Rename("レイヤーA用レチクル 改");

        Assert.AreEqual("レイヤーA用レチクル 改", reticle.Name);
    }

    /// <summary>変更後の名称も空にはできないことを確認する。</summary>
    [TestMethod("空の名称には変更できない")]
    public void Rename_EmptyName_ThrowsDomainException()
    {
        var reticle = new Reticle(new ReticleId("RT00001"), "レイヤーA用レチクル");

        Assert.ThrowsException<DomainException>(() => reticle.Rename(string.Empty));
    }

    /// <summary>
    /// 識別子が同じであれば、名称が異なっていても同じレチクルとして扱われることを確認する。
    /// 値がすべて一致したときに等価となる値オブジェクトとの違いを示す。
    /// </summary>
    [TestMethod("識別子が同じであれば名称が異なっても同一とみなされる")]
    public void Equals_SameIdDifferentName_ReturnsTrue()
    {
        var a = new Reticle(new ReticleId("RT00001"), "レイヤーA用レチクル");
        var b = new Reticle(new ReticleId("RT00001"), "別の名称");

        Assert.AreEqual(a, b);
    }

    /// <summary>識別子が異なれば、名称が同じでも別のレチクルとして扱われることを確認する。</summary>
    [TestMethod("識別子が異なれば名称が同じでも別物とみなされる")]
    public void Equals_DifferentIdSameName_ReturnsFalse()
    {
        var a = new Reticle(new ReticleId("RT00001"), "レイヤーA用レチクル");
        var b = new Reticle(new ReticleId("RT00002"), "レイヤーA用レチクル");

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// 同一とみなされる実体は、同じハッシュ値を持つことを確認する。
    /// 名称が異なっていても、識別子が同じであれば同じ値となる。
    /// </summary>
    [TestMethod("同一の実体は同じハッシュ値を持つ")]
    public void GetHashCode_SameId_ReturnsSameHashCode()
    {
        var a = new Reticle(new ReticleId("RT00001"), "レイヤーA用レチクル");
        var b = new Reticle(new ReticleId("RT00001"), "別の名称");

        Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
    }

    /// <summary>
    /// 名称を変更してもハッシュ値が変わらないことを確認する。
    /// ハッシュ値を識別子のみから算出しているため、状態の変化に影響されない。
    /// </summary>
    [TestMethod("名称を変更してもハッシュ値は変わらない")]
    public void GetHashCode_NameChanged_RemainsSame()
    {
        var reticle = new Reticle(new ReticleId("RT00001"), "レイヤーA用レチクル");

        var before = reticle.GetHashCode();
        reticle.Rename("レイヤーA用レチクル 改");
        var after = reticle.GetHashCode();

        Assert.AreEqual(before, after);
    }
}