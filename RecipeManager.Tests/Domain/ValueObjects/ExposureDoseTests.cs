using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.ValueObjects;
/// <summary>
/// ExposureDose（露光量）のテスト。
/// 値域による生成の可否と、値による等価性を確認する。
/// 本クラスのテストは値オブジェクトの性質を最も単純な形で示すものであり、
/// 他の値オブジェクトのテストも同じ構成で記述している。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// DisplayName はテストエクスプローラーに表示される。
/// </summary>
[TestClass]
public class ExposureDoseTests
{
    /// <summary>範囲内の値であれば生成できることを確認する。</summary>
    [TestMethod("範囲内の値で生成できる")]
    public void Constructor_ValueInRange_CreatesInstance()
    {
        var dose = new ExposureDose(20.0);

        Assert.AreEqual(20.0, dose.Value);
    }

    /// <summary>下限値そのものは有効な値であることを確認する。</summary>
    [TestMethod("下限値で生成できる")]
    public void Constructor_MinimumValue_CreatesInstance()
    {
        var dose = new ExposureDose(ExposureDose.Minimum);

        Assert.AreEqual(ExposureDose.Minimum, dose.Value);
    }

    /// <summary>上限値そのものは有効な値であることを確認する。</summary>
    [TestMethod("上限値で生成できる")]
    public void Constructor_MaximumValue_CreatesInstance()
    {
        var dose = new ExposureDose(ExposureDose.Maximum);

        Assert.AreEqual(ExposureDose.Maximum, dose.Value);
    }

    /// <summary>下限を下回る場合、業務ルール違反として例外が送出されることを確認する。</summary>
    [TestMethod("下限を下回る値では生成できない")]
    public void Constructor_BelowMinimum_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(
            () => new ExposureDose(ExposureDose.Minimum - 0.1));
    }

    /// <summary>上限を上回る場合、業務ルール違反として例外が送出されることを確認する。</summary>
    [TestMethod("上限を上回る値では生成できない")]
    public void Constructor_AboveMaximum_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(
            () => new ExposureDose(ExposureDose.Maximum + 0.1));
    }

    /// <summary>
    /// NaN は業務ルール以前の誤りであるため、DomainException ではなく
    /// ArgumentException が送出されることを確認する。
    /// </summary>
    [TestMethod("数値以外では生成できない")]
    public void Constructor_NaN_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(
            () => new ExposureDose(double.NaN));
    }

    /// <summary>
    /// 値オブジェクトの核心。別インスタンスであっても、値が同じであれば等価となる。
    /// </summary>
    [TestMethod("値が同じであれば等価とみなされる")]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = new ExposureDose(20.0);
        var b = new ExposureDose(20.0);

        Assert.AreEqual(a, b);
    }

    /// <summary>値が異なる場合は等価とならないことを確認する。</summary>
    [TestMethod("値が異なれば等価とみなされない")]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = new ExposureDose(20.0);
        var b = new ExposureDose(30.0);

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// 等価な値オブジェクトが同じハッシュ値を持つことを確認する。
    /// Dictionary や HashSet で正しく扱われるための条件となる。
    /// </summary>
    [TestMethod("等価な値は同じハッシュ値を持つ")]
    public void GetHashCode_SameValue_ReturnsSameHashCode()
    {
        var a = new ExposureDose(20.0);
        var b = new ExposureDose(20.0);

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
        var a = new ExposureDose(20.0);
        var b = new ExposureDose(20.0);

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
    }

    /// <summary>値が異なる場合、等価比較の演算子が false を返すことを確認する。</summary>
    [TestMethod("値が異なれば等価比較の演算子はfalseとなる")]
    public void EqualityOperators_DifferentValue_ReturnFalse()
    {
        var a = new ExposureDose(20.0);
        var b = new ExposureDose(30.0);

        Assert.IsFalse(a == b);
        Assert.IsTrue(a != b);
    }
}