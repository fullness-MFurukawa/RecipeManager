using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Domain.ValueObjects;
/// <summary>
/// RecipeId（レシピ ID）のテスト。
/// 書式による生成の可否と、値による等価性を確認する。
/// 値域ではなく書式を不変条件とする値オブジェクトの例となる。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class RecipeIdTests
{
    /// <summary>書式に従う値であれば生成できることを確認する。</summary>
    [TestMethod("正しい書式で生成できる")]
    public void Constructor_ValidFormat_CreatesInstance()
    {
        var id = new RecipeId("ABC-0001");

        Assert.AreEqual("ABC-0001", id.Value);
    }

    /// <summary>空文字では対象を特定できないため生成できないことを確認する。</summary>
    [TestMethod("空文字では生成できない")]
    public void Constructor_EmptyString_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeId(string.Empty));
    }

    /// <summary>空白のみの文字列も、値を持たないものとして扱われることを確認する。</summary>
    [TestMethod("空白のみでは生成できない")]
    public void Constructor_WhiteSpaceOnly_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeId("   "));
    }

    /// <summary>null では生成できないことを確認する。</summary>
    [TestMethod("nullでは生成できない")]
    public void Constructor_Null_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeId(null!));
    }

    /// <summary>英字部分が小文字の場合は書式に従わないことを確認する。</summary>
    [TestMethod("小文字では生成できない")]
    public void Constructor_LowerCase_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeId("abc-0001"));
    }

    /// <summary>数字部分の桁数が不足する場合は生成できないことを確認する。</summary>
    [TestMethod("数字の桁数が不足すると生成できない")]
    public void Constructor_TooFewDigits_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeId("ABC-001"));
    }

    /// <summary>区切りのハイフンがない場合は生成できないことを確認する。</summary>
    [TestMethod("区切り文字がないと生成できない")]
    public void Constructor_NoSeparator_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeId("ABC0001"));
    }

    /// <summary>
    /// 書式に従う部分の前後に余分な文字がある場合も生成できないことを確認する。
    /// 部分一致ではなく全体一致で判定していることの確認となる。
    /// </summary>
    [TestMethod("余分な文字が付くと生成できない")]
    public void Constructor_ExtraCharacters_ThrowsDomainException()
    {
        Assert.ThrowsException<DomainException>(() => new RecipeId("XABC-0001X"));
    }

    /// <summary>別インスタンスであっても、値が同じであれば等価となることを確認する。</summary>
    [TestMethod("値が同じであれば等価とみなされる")]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = new RecipeId("ABC-0001");
        var b = new RecipeId("ABC-0001");

        Assert.AreEqual(a, b);
    }

    /// <summary>値が異なる場合は等価とならないことを確認する。</summary>
    [TestMethod("値が異なれば等価とみなされない")]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = new RecipeId("ABC-0001");
        var b = new RecipeId("ABC-0002");

        Assert.AreNotEqual(a, b);
    }

    /// <summary>
    /// 等価な識別子が同じハッシュ値を持つことを確認する。
    /// 識別子をキーとして集約を保持する際に、この性質が必要となる。
    /// </summary>
    [TestMethod("等価な識別子は同じハッシュ値を持つ")]
    public void GetHashCode_SameValue_ReturnsSameHashCode()
    {
        var a = new RecipeId("ABC-0001");
        var b = new RecipeId("ABC-0001");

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
        var a = new RecipeId("ABC-0001");
        var b = new RecipeId("ABC-0001");

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
    }

    /// <summary>値が異なる場合、等価比較の演算子が false を返すことを確認する。</summary>
    [TestMethod("値が異なれば等価比較の演算子はfalseとなる")]
    public void EqualityOperators_DifferentValue_ReturnFalse()
    {
        var a = new RecipeId("ABC-0001");
        var b = new RecipeId("ABC-0002");

        Assert.IsFalse(a == b);
        Assert.IsTrue(a != b);
    }
}