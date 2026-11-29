using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.ValueObjects;
/// <summary>
/// RecipeRevision（レシピリビジョン）のテスト。
/// リビジョンの生成、次のリビジョンの取得、新旧の比較、および値による等価性を確認する。
/// 値を保持するだけでなく振る舞いを持つ値オブジェクトの例となる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class RecipeRevisionTests
{
    /// <summary>1以上の値であれば生成できることを確認する。</summary>
    [TestMethod("正の値で生成できる")]
    public void Constructor_PositiveValue_CreatesInstance()
    {
        var revision = new RecipeRevision(3);

        Assert.AreEqual(3, revision.Value);
    }

    /// <summary>最小のリビジョンである1で生成できることを確認する。</summary>
    [TestMethod("最小値で生成できる")]
    public void Constructor_MinimumValue_CreatesInstance()
    {
        var revision = new RecipeRevision(1);

        Assert.AreEqual(1, revision.Value);
    }

    /// <summary>リビジョンは1から始まるため、0では生成できないことを確認する。</summary>
    [TestMethod("ゼロでは生成できない")]
    public void Constructor_Zero_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeRevision(0));
    }

    /// <summary>負のリビジョンは存在しないため、生成できないことを確認する。</summary>
    [TestMethod("負の値では生成できない")]
    public void Constructor_NegativeValue_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeRevision(-1));
    }

    /// <summary>Initial が最初のリビジョンを表すことを確認する。</summary>
    [TestMethod("最初のリビジョンは1である")]
    public void Initial_Always_ReturnsRevisionOne()
    {
        Assert.AreEqual(1, RecipeRevision.Initial.Value);
    }

    /// <summary>次のリビジョンが1つ進んだ値となることを確認する。</summary>
    [TestMethod("次のリビジョンは1つ進んだ値となる")]
    public void Next_CurrentRevision_ReturnsIncrementedRevision()
    {
        var revision = new RecipeRevision(3);

        var next = revision.Next();

        Assert.AreEqual(4, next.Value);
    }

    /// <summary>
    /// 次のリビジョンを取得しても、元の値オブジェクトは変化しないことを確認する。
    /// 値オブジェクトは生成後に変化しないため、更新ではなく差し替えとなる。
    /// </summary>
    [TestMethod("次のリビジョンを取得しても元のリビジョンは変化しない")]
    public void Next_CurrentRevision_DoesNotChangeOriginal()
    {
        var revision = new RecipeRevision(3);

        revision.Next();

        Assert.AreEqual(3, revision.Value);
    }

    /// <summary>後のリビジョンが前のリビジョンより大きいと判定されることを確認する。</summary>
    [TestMethod("後のリビジョンは前のリビジョンより大きい")]
    public void CompareTo_EarlierRevision_ReturnsPositive()
    {
        var older = new RecipeRevision(1);
        var newer = new RecipeRevision(2);

        Assert.IsTrue(newer.CompareTo(older) > 0);
    }

    /// <summary>前のリビジョンが後のリビジョンより小さいと判定されることを確認する。</summary>
    [TestMethod("前のリビジョンは後のリビジョンより小さい")]
    public void CompareTo_LaterRevision_ReturnsNegative()
    {
        var older = new RecipeRevision(1);
        var newer = new RecipeRevision(2);

        Assert.IsTrue(older.CompareTo(newer) < 0);
    }

    /// <summary>同じリビジョンは比較において差がないと判定されることを確認する。</summary>
    [TestMethod("同じリビジョンは比較において差がない")]
    public void CompareTo_SameRevision_ReturnsZero()
    {
        var a = new RecipeRevision(2);
        var b = new RecipeRevision(2);

        Assert.AreEqual(0, a.CompareTo(b));
    }

    /// <summary>別インスタンスであっても、値が同じであれば等価となることを確認する。</summary>
    [TestMethod("値が同じであれば等価とみなされる")]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = new RecipeRevision(2);
        var b = new RecipeRevision(2);

        Assert.AreEqual(a, b);
    }

    /// <summary>値が異なる場合は等価とならないことを確認する。</summary>
    [TestMethod("値が異なれば等価とみなされない")]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = new RecipeRevision(1);
        var b = new RecipeRevision(2);

        Assert.AreNotEqual(a, b);
    }

    /// <summary>等価な値オブジェクトが同じハッシュ値を持つことを確認する。</summary>
    [TestMethod("等価なリビジョンは同じハッシュ値を持つ")]
    public void GetHashCode_SameValue_ReturnsSameHashCode()
    {
        var a = new RecipeRevision(2);
        var b = new RecipeRevision(2);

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
        var a = new RecipeRevision(2);
        var b = new RecipeRevision(2);

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
    }

    /// <summary>値が異なる場合、等価比較の演算子が false を返すことを確認する。</summary>
    [TestMethod("値が異なれば等価比較の演算子はfalseとなる")]
    public void EqualityOperators_DifferentValue_ReturnFalse()
    {
        var a = new RecipeRevision(1);
        var b = new RecipeRevision(2);

        Assert.IsFalse(a == b);
        Assert.IsTrue(a != b);
    }
}