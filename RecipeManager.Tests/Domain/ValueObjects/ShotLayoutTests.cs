using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.ValueObjects;
/// <summary>
/// ShotLayout（ショットレイアウト）のテスト。
/// 集合としての不変条件と、保持する座標による等価性を確認する。
/// 単一の値ではなく値の集合を持つ値オブジェクトの例となる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class ShotLayoutTests
{
    /// <summary>複数のショットを持つレイアウトを生成できることを確認する。</summary>
    [TestMethod("複数のショットで生成できる")]
    public void Constructor_MultipleShots_CreatesInstance()
    {
        var layout = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
            new ShotPosition(20.0, 0.0),
        });

        Assert.AreEqual(3, layout.Count);
    }

    /// <summary>ショットが1つだけのレイアウトも成立することを確認する。</summary>
    [TestMethod("ショットが1つでも生成できる")]
    public void Constructor_SingleShot_CreatesInstance()
    {
        var layout = new ShotLayout(new[] { new ShotPosition(0.0, 0.0) });

        Assert.AreEqual(1, layout.Count);
    }

    /// <summary>上限数ちょうどのレイアウトは生成できることを確認する。</summary>
    [TestMethod("上限数のショットで生成できる")]
    public void Constructor_MaximumCount_CreatesInstance()
    {
        var positions = Enumerable
            .Range(0, ShotLayout.MaximumCount)
            .Select(i => new ShotPosition(i, 0.0));

        var layout = new ShotLayout(positions);

        Assert.AreEqual(ShotLayout.MaximumCount, layout.Count);
    }

    /// <summary>露光するショットがないレイアウトは成立しないことを確認する。</summary>
    [TestMethod("ショットが空では生成できない")]
    public void Constructor_NoShots_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(
            () => new ShotLayout(Array.Empty<ShotPosition>()));
    }

    /// <summary>上限数を超えるレイアウトは生成できないことを確認する。</summary>
    [TestMethod("上限数を超えると生成できない")]
    public void Constructor_ExceedsMaximumCount_ThrowsDomainException()
    {
        var positions = Enumerable
            .Range(0, ShotLayout.MaximumCount + 1)
            .Select(i => new ShotPosition(i, 0.0));

        Assert.ThrowsException<DomainException>(() => new ShotLayout(positions));
    }

    /// <summary>
    /// 同一座標が含まれる場合は生成できないことを確認する。
    /// 重複の判定は ShotPosition の等価性に依存している。
    /// 値オブジェクトが値で比較できることにより、集合としての不変条件が成立している。
    /// </summary>
    [TestMethod("座標が重複すると生成できない")]
    public void Constructor_DuplicatedPositions_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new ShotLayout(new[]
        {
            new ShotPosition(10.0, 20.0),
            new ShotPosition(10.0, 20.0),
        }));
    }

    /// <summary>保持する座標が順序も含めて一致すれば等価となることを確認する。</summary>
    [TestMethod("同じ座標を同じ順序で持てば等価とみなされる")]
    public void Equals_SamePositionsInSameOrder_ReturnsTrue()
    {
        var a = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        var b = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        Assert.AreEqual(a, b);
    }

    /// <summary>
    /// 同じ座標でも順序が異なれば別のレイアウトとなることを確認する。
    /// 露光の順序に意味があるという設計判断を表す。
    /// </summary>
    [TestMethod("順序が異なれば等価とみなされない")]
    public void Equals_DifferentOrder_ReturnsFalse()
    {
        var a = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        var b = new ShotLayout(new[]
        {
            new ShotPosition(10.0, 0.0),
            new ShotPosition(0.0, 0.0),
        });

        Assert.AreNotEqual(a, b);
    }

    /// <summary>ショットの数が異なれば等価とならないことを確認する。</summary>
    [TestMethod("ショット数が異なれば等価とみなされない")]
    public void Equals_DifferentCount_ReturnsFalse()
    {
        var a = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        var b = new ShotLayout(new[] { new ShotPosition(0.0, 0.0) });

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// 生成後に内部の座標を変更できないことを確認する。
    /// 値オブジェクトは生成後に変化しない。
    /// Positions は読み取り専用のコレクションとして返しているため、
    /// 追加を試みると NotSupportedException となる。
    /// </summary>
    [TestMethod("生成後に座標を追加できない")]
    public void Positions_AddAfterCreation_ThrowsNotSupportedException()
    {
        var layout = new ShotLayout(new[] { new ShotPosition(0.0, 0.0) });

        Assert.ThrowsException<NotSupportedException>(
            () => ((IList<ShotPosition>)layout.Positions).Add(new ShotPosition(10.0, 0.0)));
    }

    /// <summary>
    /// 等価なレイアウトが同じハッシュ値を持つことを確認する。
    /// 保持するすべての座標から算出しているため、内容が一致すれば同じ値となる。
    /// </summary>
    [TestMethod("等価なレイアウトは同じハッシュ値を持つ")]
    public void GetHashCode_SamePositions_ReturnsSameHashCode()
    {
        var a = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        var b = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
    }

    /// <summary>
    /// 等価比較の演算子が内容による比較となることを確認する。
    /// 演算子を定義していない場合は参照比較となり、
    /// 別インスタンスであれば false となってしまう。
    /// </summary>
    [TestMethod("等価比較の演算子が内容で判定される")]
    public void EqualityOperators_SamePositions_CompareByContent()
    {
        var a = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        var b = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
    }

    /// <summary>内容が異なる場合、等価比較の演算子が false を返すことを確認する。</summary>
    [TestMethod("内容が異なれば等価比較の演算子はfalseとなる")]
    public void EqualityOperators_DifferentPositions_ReturnFalse()
    {
        var a = new ShotLayout(new[]
        {
            new ShotPosition(0.0, 0.0),
            new ShotPosition(10.0, 0.0),
        });

        var b = new ShotLayout(new[] { new ShotPosition(0.0, 0.0) });

        Assert.IsFalse(a == b);
        Assert.IsTrue(a != b);
    }
}