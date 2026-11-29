using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.ValueObjects;

/// <summary>
/// Magnification（縮小倍率）のテスト。
/// 分母としての値域による生成の可否、比率への変換、および値による等価性を確認する。
/// 保持する値の解釈を型が定めている値オブジェクトの例となる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class MagnificationTests
{
    /// <summary>値域の範囲内であれば生成できることを確認する。</summary>
    [TestMethod("範囲内の値で生成できる")]
    public void Constructor_ValueInRange_CreatesInstance()
    {
        var magnification = new Magnification(5);

        Assert.AreEqual(5, magnification.Denominator);
    }

    /// <summary>下限値そのものは有効な値であることを確認する。</summary>
    [TestMethod("下限値で生成できる")]
    public void Constructor_MinimumValue_CreatesInstance()
    {
        var magnification = new Magnification(Magnification.Minimum);

        Assert.AreEqual(Magnification.Minimum, magnification.Denominator);
    }

    /// <summary>上限値そのものは有効な値であることを確認する。</summary>
    [TestMethod("上限値で生成できる")]
    public void Constructor_MaximumValue_CreatesInstance()
    {
        var magnification = new Magnification(Magnification.Maximum);

        Assert.AreEqual(Magnification.Maximum, magnification.Denominator);
    }

    /// <summary>分母に 0 は指定できないことを確認する。</summary>
    [TestMethod("ゼロでは生成できない")]
    public void Constructor_Zero_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new Magnification(0));
    }

    /// <summary>分母に負の値は指定できないことを確認する。</summary>
    [TestMethod("負の値では生成できない")]
    public void Constructor_NegativeValue_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new Magnification(-1));
    }

    /// <summary>上限を上回る値では生成できないことを確認する。</summary>
    [TestMethod("上限を上回る値では生成できない")]
    public void Constructor_AboveMaximum_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(
            () => new Magnification(Magnification.Maximum + 1));
    }

    /// <summary>
    /// 保持する分母から比率が算出されることを確認する。
    /// 1/5 であれば 0.2 となる。
    /// </summary>
    [TestMethod("分母から比率が算出される")]
    public void Ratio_Denominator_ReturnsReciprocal()
    {
        var magnification = new Magnification(5);

        Assert.AreEqual(0.2, magnification.Ratio, 1e-10);
    }

    /// <summary>
    /// 文字列表現が分母を用いた形式となることを確認する。
    /// 保持しているのが分母であることが、表示からも読み取れる。
    /// </summary>
    [TestMethod("文字列表現は分母を用いた形式となる")]
    public void ToString_Denominator_ReturnsFractionFormat()
    {
        var magnification = new Magnification(5);

        Assert.AreEqual("1/5", magnification.ToString());
    }

    /// <summary>別インスタンスであっても、値が同じであれば等価となることを確認する。</summary>
    [TestMethod("値が同じであれば等価とみなされる")]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = new Magnification(5);
        var b = new Magnification(5);

        Assert.AreEqual(a, b);
    }

    /// <summary>値が異なる場合は等価とならないことを確認する。</summary>
    [TestMethod("値が異なれば等価とみなされない")]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = new Magnification(4);
        var b = new Magnification(5);

        Assert.AreNotEqual(a, b);
    }

    /// <summary>等価な値オブジェクトが同じハッシュ値を持つことを確認する。</summary>
    [TestMethod("等価な縮小倍率は同じハッシュ値を持つ")]
    public void GetHashCode_SameValue_ReturnsSameHashCode()
    {
        var a = new Magnification(5);
        var b = new Magnification(5);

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
        var a = new Magnification(5);
        var b = new Magnification(5);

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
    }

    /// <summary>値が異なる場合、等価比較の演算子が false を返すことを確認する。</summary>
    [TestMethod("値が異なれば等価比較の演算子はfalseとなる")]
    public void EqualityOperators_DifferentValue_ReturnFalse()
    {
        var a = new Magnification(4);
        var b = new Magnification(5);

        Assert.IsFalse(a == b);
        Assert.IsTrue(a != b);
    }
}