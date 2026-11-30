using RecipeManager.Application.Adapters;
using RecipeManager.Application.Commands;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Application.Adapters;
/// <summary>
/// DeriveRecipeCommandAdapter のテスト。
/// Command の各項目が値オブジェクトに変換されることを検証する。
/// 
/// Adapter は業務ルールの検証を実装していないため、
/// 業務ルールに違反する値については、値オブジェクトがスローした
/// DomainException が伝播することのみを検証する。
/// 業務ルールの境界値は、ドメイン層のテストで検証済みである。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class DeriveRecipeCommandAdapterTests
{
    /// <summary>
    /// Command の各項目が、対応する値オブジェクトに変換されることを確認する。
    /// 値オブジェクトは値によって等価性を判定するため、
    /// 同じ値から生成した値オブジェクトと比較する。
    /// </summary>
    [TestMethod("Commandの各項目を値オブジェクトに変換する")]
    public void Convert_ValidCommand_ReturnsConvertedValues()
    {
        var adapter = new DeriveRecipeCommandAdapter();
        var command = new DeriveRecipeCommand("ABC-0001", "ABC-0002", "レイヤーA 評価条件", 25.0, 0.5);

        var parameter = adapter.Convert(command);

        Assert.AreEqual(new RecipeId("ABC-0001"), parameter.SourceRecipeId);
        Assert.AreEqual(new RecipeId("ABC-0002"), parameter.NewRecipeId);
        Assert.AreEqual("レイヤーA 評価条件", parameter.NewName);
        Assert.AreEqual(new ExposureDose(25.0), parameter.ExposureDose);
        Assert.AreEqual(new FocusOffset(0.5), parameter.FocusOffset);
    }


    /// <summary>
    /// 派生元のレシピ ID の書式が正しくない場合、
    /// RecipeId がスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("派生元のレシピIDの書式が正しくなければDomainExceptionが伝播する")]
    public void Convert_InvalidSourceRecipeId_ThrowsDomainException()
    {
        var adapter = new DeriveRecipeCommandAdapter();
        var command = new DeriveRecipeCommand("abc-1", "ABC-0002", "レイヤーA 評価条件", 25.0, 0.5);

        Assert.ThrowsException<DomainException>(() => adapter.Convert(command));
    }

    /// <summary>
    /// 新しいレシピ ID の書式が正しくない場合、
    /// RecipeId がスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("新しいレシピIDの書式が正しくなければDomainExceptionが伝播する")]
    public void Convert_InvalidNewRecipeId_ThrowsDomainException()
    {
        var adapter = new DeriveRecipeCommandAdapter();
        var command = new DeriveRecipeCommand("ABC-0001", "abc-2", "レイヤーA 評価条件", 25.0, 0.5);

        Assert.ThrowsException<DomainException>(() => adapter.Convert(command));
    }

    /// <summary>
    /// 露光量が範囲外である場合、
    /// ExposureDose がスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("露光量が範囲外であればDomainExceptionが伝播する")]
    public void Convert_ExposureDoseOutOfRange_ThrowsDomainException()
    {
        var adapter = new DeriveRecipeCommandAdapter();
        var command = new DeriveRecipeCommand("ABC-0001", "ABC-0002", "レイヤーA 評価条件", -1.0, 0.5);

        Assert.ThrowsException<DomainException>(() => adapter.Convert(command));
    }

    /// <summary>
    /// フォーカス補正値が範囲外である場合、
    /// FocusOffset がスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("フォーカス補正値が範囲外であればDomainExceptionが伝播する")]
    public void Convert_FocusOffsetOutOfRange_ThrowsDomainException()
    {
        var adapter = new DeriveRecipeCommandAdapter();
        var command = new DeriveRecipeCommand("ABC-0001", "ABC-0002", "レイヤーA 評価条件", 25.0, 1.5);

        Assert.ThrowsException<DomainException>(() => adapter.Convert(command));
    }

    /// <summary>Command を指定しない場合は変換できないことを確認する。</summary>
    [TestMethod("Commandがnullでは変換できない")]
    public void Convert_NullCommand_ThrowsArgumentNullException()
    {
        var adapter = new DeriveRecipeCommandAdapter();

        Assert.ThrowsException<ArgumentNullException>(() => adapter.Convert(null!));
    }
}
