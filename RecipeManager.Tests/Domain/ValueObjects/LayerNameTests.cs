using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.ValueObjects;
/// <summary>
/// LayerName（レイヤー名）のテスト。
/// 空でないことと長さの上限による生成の可否、および値による等価性を確認する。
/// 呼称および書式が未確定であるため、書式に関する検証は行っていない。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class LayerNameTests
{
    /// <summary>通常の名称で生成できることを確認する。</summary>
    [TestMethod("名称を指定して生成できる")]
    public void Constructor_ValidName_CreatesInstance()
    {
        var layerName = new LayerName("レイヤーA");

        Assert.AreEqual("レイヤーA", layerName.Value);
    }

    /// <summary>上限の長さちょうどであれば生成できることを確認する。</summary>
    [TestMethod("上限の長さで生成できる")]
    public void Constructor_MaximumLength_CreatesInstance()
    {
        var value = new string('A', LayerName.MaximumLength);

        var layerName = new LayerName(value);

        Assert.AreEqual(LayerName.MaximumLength, layerName.Value.Length);
    }

    /// <summary>レイヤーを特定できない名称は成立しないことを確認する。</summary>
    [TestMethod("空文字では生成できない")]
    public void Constructor_EmptyString_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new LayerName(string.Empty));
    }

    /// <summary>空白のみの文字列も、値を持たないものとして扱われることを確認する。</summary>
    [TestMethod("空白のみでは生成できない")]
    public void Constructor_WhiteSpaceOnly_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new LayerName("   "));
    }

    /// <summary>null では生成できないことを確認する。</summary>
    [TestMethod("nullでは生成できない")]
    public void Constructor_Null_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new LayerName(null!));
    }

    /// <summary>上限の長さを超える名称では生成できないことを確認する。</summary>
    [TestMethod("上限の長さを超えると生成できない")]
    public void Constructor_ExceedsMaximumLength_ThrowsDomainException()
    {
        var value = new string('A', LayerName.MaximumLength + 1);

        Assert.ThrowsException<DomainException>(() => new LayerName(value));
    }

    /// <summary>別インスタンスであっても、値が同じであれば等価となることを確認する。</summary>
    [TestMethod("値が同じであれば等価とみなされる")]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = new LayerName("レイヤーA");
        var b = new LayerName("レイヤーA");

        Assert.AreEqual(a, b);
    }

    /// <summary>値が異なる場合は等価とならないことを確認する。</summary>
    [TestMethod("値が異なれば等価とみなされない")]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = new LayerName("レイヤーA");
        var b = new LayerName("レイヤーB");

        Assert.AreNotEqual(a, b);
    }

    /// <summary>等価な値オブジェクトが同じハッシュ値を持つことを確認する。</summary>
    [TestMethod("等価なレイヤー名は同じハッシュ値を持つ")]
    public void GetHashCode_SameValue_ReturnsSameHashCode()
    {
        var a = new LayerName("レイヤーA");
        var b = new LayerName("レイヤーA");

        Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
    }

    /// <summary>
    /// 等価比較の演算子が値による比較となることを確認する。
    /// 演算子を定義していない場合は参照比較となり、
    /// 別インスタンスであれば false となってしまう。
    /// </summary>
    [TestMethod("等価比較の演算子が値で判定される")]
    public void EqualityOperators_SameValue_CompareByValue()
    {
        var a = new LayerName("レイヤーA");
        var b = new LayerName("レイヤーA");

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
    }

    /// <summary>値が異なる場合、等価比較の演算子が false を返すことを確認する。</summary>
    [TestMethod("値が異なれば等価比較の演算子はfalseとなる")]
    public void EqualityOperators_DifferentValue_ReturnFalse()
    {
        var a = new LayerName("レイヤーA");
        var b = new LayerName("レイヤーB");

        Assert.IsFalse(a == b);
        Assert.IsTrue(a != b);
    }
}