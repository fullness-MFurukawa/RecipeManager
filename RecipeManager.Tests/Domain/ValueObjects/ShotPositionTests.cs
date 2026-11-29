using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.ValueObjects;
/// <summary>
/// ShotPosition（ショット座標）のテスト。
/// 値域による生成の可否と、X・Y の両方を含めた等価性を確認する。
/// 2つの値が対で1つの意味を持つ値オブジェクトの例となる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class ShotPositionTests
{
    /// <summary>範囲内の値であれば生成できることを確認する。</summary>
    [TestMethod("範囲内の値で生成できる")]
    public void Constructor_ValuesInRange_CreatesInstance()
    {
        var position = new ShotPosition(10.0, 20.0);

        Assert.AreEqual(10.0, position.X);
        Assert.AreEqual(20.0, position.Y);
    }

    /// <summary>ウェハ中心を表せることを確認する。</summary>
    [TestMethod("原点で生成できる")]
    public void Constructor_Origin_CreatesInstance()
    {
        var position = new ShotPosition(0.0, 0.0);

        Assert.AreEqual(0.0, position.X);
        Assert.AreEqual(0.0, position.Y);
    }

    /// <summary>座標は中心からの位置を表すため、負の値を取りうることを確認する。</summary>
    [TestMethod("負の値で生成できる")]
    public void Constructor_NegativeValues_CreatesInstance()
    {
        var position = new ShotPosition(-10.0, -20.0);

        Assert.AreEqual(-10.0, position.X);
        Assert.AreEqual(-20.0, position.Y);
    }

    /// <summary>上限値そのものは有効な値であることを確認する。</summary>
    [TestMethod("上限値で生成できる")]
    public void Constructor_UpperLimit_CreatesInstance()
    {
        var position = new ShotPosition(ShotPosition.Limit, ShotPosition.Limit);

        Assert.AreEqual(ShotPosition.Limit, position.X);
        Assert.AreEqual(ShotPosition.Limit, position.Y);
    }

    /// <summary>下限値そのものは有効な値であることを確認する。</summary>
    [TestMethod("下限値で生成できる")]
    public void Constructor_LowerLimit_CreatesInstance()
    {
        var position = new ShotPosition(-ShotPosition.Limit, -ShotPosition.Limit);

        Assert.AreEqual(-ShotPosition.Limit, position.X);
        Assert.AreEqual(-ShotPosition.Limit, position.Y);
    }

    /// <summary>X のみが範囲外の場合も生成できないことを確認する。</summary>
    [TestMethod("X座標が範囲外では生成できない")]
    public void Constructor_XOutOfRange_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(
            () => new ShotPosition(ShotPosition.Limit + 0.1, 0.0));
    }

    /// <summary>Y のみが範囲外の場合も生成できないことを確認する。</summary>
    [TestMethod("Y座標が範囲外では生成できない")]
    public void Constructor_YOutOfRange_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(
            () => new ShotPosition(0.0, ShotPosition.Limit + 0.1));
    }

    /// <summary>負の方向に範囲外の場合も生成できないことを確認する。</summary>
    [TestMethod("負の方向に範囲外では生成できない")]
    public void Constructor_BelowLowerLimit_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(
            () => new ShotPosition(-ShotPosition.Limit - 0.1, 0.0));
    }

    /// <summary>
    /// X が NaN の場合、業務ルール以前の誤りとして ArgumentException が
    /// 送出されることを確認する。
    /// </summary>
    [TestMethod("X座標が数値以外では生成できない")]
    public void Constructor_XNaN_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(
            () => new ShotPosition(double.NaN, 0.0));
    }

    /// <summary>
    /// Y が NaN の場合、業務ルール以前の誤りとして ArgumentException が
    /// 送出されることを確認する。
    /// </summary>
    [TestMethod("Y座標が数値以外では生成できない")]
    public void Constructor_YNaN_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(
            () => new ShotPosition(0.0, double.NaN));
    }

    /// <summary>X・Y がともに一致する場合に等価となることを確認する。</summary>
    [TestMethod("XとYがともに同じであれば等価とみなされる")]
    public void Equals_SameXAndY_ReturnsTrue()
    {
        var a = new ShotPosition(10.0, 20.0);
        var b = new ShotPosition(10.0, 20.0);

        Assert.AreEqual(a, b);
    }

    /// <summary>
    /// X のみが異なる場合は等価とならないことを確認する。
    /// 等価性の判定が X にも及んでいることの確認となる。
    /// </summary>
    [TestMethod("X座標が異なれば等価とみなされない")]
    public void Equals_DifferentX_ReturnsFalse()
    {
        var a = new ShotPosition(10.0, 20.0);
        var b = new ShotPosition(30.0, 20.0);

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// Y のみが異なる場合は等価とならないことを確認する。
    /// 等価性の判定が Y にも及んでいることの確認となる。
    /// </summary>
    [TestMethod("Y座標が異なれば等価とみなされない")]
    public void Equals_DifferentY_ReturnsFalse()
    {
        var a = new ShotPosition(10.0, 20.0);
        var b = new ShotPosition(10.0, 40.0);

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// X と Y を入れ替えた座標は別物であることを確認する。
    /// 値オブジェクトが「対で1つの意味を持つ」ことを示す。
    /// </summary>
    [TestMethod("XとYを入れ替えた座標は等価とみなされない")]
    public void Equals_SwappedXAndY_ReturnsFalse()
    {
        var a = new ShotPosition(10.0, 20.0);
        var b = new ShotPosition(20.0, 10.0);

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// 等価な値オブジェクトが同じハッシュ値を持つことを確認する。
    /// ShotLayout が重複を検出する際に用いられるため、この性質が必要となる。
    /// </summary>
    [TestMethod("等価な座標は同じハッシュ値を持つ")]
    public void GetHashCode_SameXAndY_ReturnsSameHashCode()
    {
        var a = new ShotPosition(10.0, 20.0);
        var b = new ShotPosition(10.0, 20.0);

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
        var a = new ShotPosition(10.0, 20.0);
        var b = new ShotPosition(10.0, 20.0);

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
    }

    /// <summary>値が異なる場合、等価比較の演算子が false を返すことを確認する。</summary>
    [TestMethod("値が異なれば等価比較の演算子はfalseとなる")]
    public void EqualityOperators_DifferentValue_ReturnFalse()
    {
        var a = new ShotPosition(10.0, 20.0);
        var b = new ShotPosition(20.0, 10.0);

        Assert.IsFalse(a == b);
        Assert.IsTrue(a != b);
    }
}