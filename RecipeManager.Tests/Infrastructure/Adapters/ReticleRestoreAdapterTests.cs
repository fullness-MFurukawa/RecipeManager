using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Infrastructure.Adapters;
using RecipeManager.Infrastructure.Repositories;

namespace RecipeManager.Tests.Infrastructure.Adapters;
/// <summary>
/// ReticleRestoreAdapter のテスト。
/// ファイルの 1 件分の項目が、レチクルに変換されることを検証する。
/// 
/// Adapter は業務ルールの検証を実装していないため、
/// 業務ルールに違反する値については、ドメイン層がスローした
/// DomainException が伝播することのみを検証する。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class ReticleRestoreAdapterTests
{
    /// <summary>
    /// ファイルの項目が、レチクルに変換されることを確認する。
    /// </summary>
    [TestMethod("ファイルの項目をレチクルに変換する")]
    public void Convert_ValidData_ReturnsReticle()
    {
        var adapter = new ReticleRestoreAdapter();
        var data = new ReticleData { ReticleId = "RT00001", Name = "レイヤーA用" };

        var reticle = adapter.Convert(data);

        Assert.AreEqual(new ReticleId("RT00001"), reticle.Id);
        Assert.AreEqual("レイヤーA用", reticle.Name);
    }

    /// <summary>
    /// レチクル ID の書式が正しくない場合、
    /// ReticleId がスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("レチクルIDの書式が正しくなければDomainExceptionが伝播する")]
    public void Convert_InvalidReticleId_ThrowsDomainException()
    {
        var adapter = new ReticleRestoreAdapter();
        var data = new ReticleData { ReticleId = "rt-1", Name = "レイヤーA用" };

        Assert.ThrowsException<DomainException>(() => adapter.Convert(data));
    }

    /// <summary>
    /// 名称が空である場合、
    /// Reticle がスローした DomainException が伝播することを確認する。
    /// </summary>
    [TestMethod("名称が空であればDomainExceptionが伝播する")]
    public void Convert_EmptyName_ThrowsDomainException()
    {
        var adapter = new ReticleRestoreAdapter();
        var data = new ReticleData { ReticleId = "RT00001", Name = "" };

        Assert.ThrowsException<DomainException>(() => adapter.Convert(data));
    }

    /// <summary>項目を指定しない場合は変換できないことを確認する。</summary>
    [TestMethod("項目がnullでは変換できない")]
    public void Convert_NullData_ThrowsArgumentNullException()
    {
        var adapter = new ReticleRestoreAdapter();

        Assert.ThrowsException<ArgumentNullException>(() => adapter.Convert(null!));
    }
}
