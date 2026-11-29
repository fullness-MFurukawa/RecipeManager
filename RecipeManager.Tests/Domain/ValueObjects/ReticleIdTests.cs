using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.ValueObjects;
/// <summary>
/// ReticleId（レチクル ID）のテスト。
/// 書式による生成の可否と、値による等価性を確認する。
/// レシピ ID とは異なる書式を持つため、取り違えが検出されることも確認する。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class ReticleIdTests
{
    /// <summary>書式に従う値であれば生成できることを確認する。</summary>
    [TestMethod("正しい書式で生成できる")]
    public void Constructor_ValidFormat_CreatesInstance()
    {
        var id = new ReticleId("RT00001");

        Assert.AreEqual("RT00001", id.Value);
    }

    /// <summary>空文字では対象を特定できないため生成できないことを確認する。</summary>
    [TestMethod("空文字では生成できない")]
    public void Constructor_EmptyString_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new ReticleId(string.Empty));
    }

    /// <summary>空白のみの文字列も、値を持たないものとして扱われることを確認する。</summary>
    [TestMethod("空白のみでは生成できない")]
    public void Constructor_WhiteSpaceOnly_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new ReticleId("   "));
    }

    /// <summary>null では生成できないことを確認する。</summary>
    [TestMethod("nullでは生成できない")]
    public void Constructor_Null_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new ReticleId(null!));
    }

    /// <summary>英字部分が小文字の場合は書式に従わないことを確認する。</summary>
    [TestMethod("小文字では生成できない")]
    public void Constructor_LowerCase_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new ReticleId("rt00001"));
    }

    /// <summary>数字部分の桁数が不足する場合は生成できないことを確認する。</summary>
    [TestMethod("数字の桁数が不足すると生成できない")]
    public void Constructor_TooFewDigits_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new ReticleId("RT0001"));
    }

    /// <summary>
    /// レシピ ID の書式では生成できないことを確認する。
    /// 両者が異なる書式を持つことにより、取り違えを生成の時点で検出できる。
    /// </summary>
    [TestMethod("レシピIDの書式では生成できない")]
    public void Constructor_RecipeIdFormat_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new ReticleId("ABC-0001"));
    }

    /// <summary>別インスタンスであっても、値が同じであれば等価となることを確認する。</summary>
    [TestMethod("値が同じであれば等価とみなされる")]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = new ReticleId("RT00001");
        var b = new ReticleId("RT00001");

        Assert.AreEqual(a, b);
    }

    /// <summary>値が異なる場合は等価とならないことを確認する。</summary>
    [TestMethod("値が異なれば等価とみなされない")]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = new ReticleId("RT00001");
        var b = new ReticleId("RT00002");

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// 等価な識別子が同じハッシュ値を持つことを確認する。
    /// レチクルを識別子で検索する際に、この性質が必要となる。
    /// </summary>
    [TestMethod("等価な識別子は同じハッシュ値を持つ")]
    public void GetHashCode_SameValue_ReturnsSameHashCode()
    {
        var a = new ReticleId("RT00001");
        var b = new ReticleId("RT00001");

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
        var a = new ReticleId("RT00001");
        var b = new ReticleId("RT00001");

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
    }

    /// <summary>値が異なる場合、等価比較の演算子が false を返すことを確認する。</summary>
    [TestMethod("値が異なれば等価比較の演算子はfalseとなる")]
    public void EqualityOperators_DifferentValue_ReturnFalse()
    {
        var a = new ReticleId("RT00001");
        var b = new ReticleId("RT00002");

        Assert.IsFalse(a == b);
        Assert.IsTrue(a != b);
    }
}