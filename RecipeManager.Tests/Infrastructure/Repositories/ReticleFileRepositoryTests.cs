using System.Text.Json;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Infrastructure.Adapters;
using RecipeManager.Infrastructure.Exceptions;
using RecipeManager.Infrastructure.Repositories;

namespace RecipeManager.Tests.Infrastructure.Repositories;
/// <summary>
/// ReticleFileRepository（ファイルを読み取るレチクルのリポジトリ）のテスト。
/// ファイルの内容からレチクルが復元されること、および入出力の例外が
/// インフラストラクチャ層の例外に変換されることを検証する。
/// 
/// ファイルはテストごとに一時フォルダに作成し、テストの終了時に削除する。
/// アプリケーション用のファイル（reticles.json）の内容に、テストの結果が依存しないようにしている。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class ReticleFileRepositoryTests
{
    /// <summary>
    /// 3 件のレチクルを記録した、正しい形式のファイルの内容。
    /// </summary>
    private const string ValidContent = """
        [
          { "reticleId": "RT00001", "name": "レイヤーA用" },
          { "reticleId": "RT00002", "name": "レイヤーB用" },
          { "reticleId": "RT00003", "name": "レイヤーC用" }
        ]
        """;

    /// <summary>テストの中で作成したファイルのパス。終了時に削除する。</summary>
    private readonly List<string> _createdFiles = new List<string>();

    /// <summary>
    /// 他のファイルと重複しないパスを、一時フォルダの中に生成する。
    /// ファイルは作成しない。
    /// </summary>
    private static string CreateFilePath()
    {
        return Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".json");
    }

    /// <summary>
    /// 指定された内容のファイルを一時フォルダに作成し、そのパスを返す。
    /// </summary>
    private string CreateFile(string content)
    {
        var filePath = CreateFilePath();
        File.WriteAllText(filePath, content);
        _createdFiles.Add(filePath);
        return filePath;
    }

    /// <summary>
    /// 検証対象のリポジトリを生成する。
    /// Adapter は実際のクラスを用いる。
    /// </summary>
    private static ReticleFileRepository CreateRepository(string filePath)
    {
        return new ReticleFileRepository(filePath, new ReticleRestoreAdapter());
    }

    /// <summary>
    /// テストの終了時に、作成したファイルを削除する。
    /// </summary>
    [TestCleanup]
    public void Cleanup()
    {
        foreach (var filePath in _createdFiles)
        {
            File.Delete(filePath);
        }
    }

    // ---- 取得 ----

    /// <summary>
    /// ファイルに記録されているレチクル ID を指定した場合、
    /// ファイルの内容と一致するレチクルが返されることを確認する。
    /// </summary>
    [TestMethod("記録されているレチクルIDを指定するとファイルの内容のレチクルを返す")]
    public void FindById_RecordedReticleId_ReturnsReticle()
    {
        var repository = CreateRepository(CreateFile(ValidContent));

        var reticle = repository.FindById(new ReticleId("RT00002"));

        Assert.IsNotNull(reticle);
        Assert.AreEqual(new ReticleId("RT00002"), reticle.Id);
        Assert.AreEqual("レイヤーB用", reticle.Name);
    }

    // ---- 対象が存在しない場合 ----

    /// <summary>
    /// ファイルに記録されていないレチクル ID を指定した場合、null が返されることを確認する。
    /// 例外として扱うかは、呼び出し側が決定する。
    /// </summary>
    [TestMethod("記録されていないレチクルIDを指定するとnullを返す")]
    public void FindById_UnknownReticleId_ReturnsNull()
    {
        var repository = CreateRepository(CreateFile(ValidContent));

        var reticle = repository.FindById(new ReticleId("RT00009"));

        Assert.IsNull(reticle);
    }

    /// <summary>
    /// ファイルに 1 件も記録されていない場合、null が返されることを確認する。
    /// </summary>
    [TestMethod("1件も記録されていなければnullを返す")]
    public void FindById_NoItems_ReturnsNull()
    {
        var repository = CreateRepository(CreateFile("[]"));

        var reticle = repository.FindById(new ReticleId("RT00001"));

        Assert.IsNull(reticle);
    }



    // ---- 業務ルールに違反するファイルの値 ----

    /// <summary>
    /// ファイルの値が業務ルールに違反している場合、
    /// ドメイン層がスローした DomainException が伝播することを確認する。
    /// 名称が空のレチクルは、Reticle のコンストラクタが生成を許可しない。
    /// </summary>
    [TestMethod("ファイルの値が業務ルールに違反していればDomainExceptionが伝播する")]
    public void FindById_ItemViolatingBusinessRule_ThrowsDomainException()
    {
        var content = """
            [
              { "reticleId": "RT00001", "name": "" }
            ]
            """;
        var repository = CreateRepository(CreateFile(content));

        Assert.ThrowsException<DomainException>(
            () => repository.FindById(new ReticleId("RT00001")));
    }

    // ---- 技術的な障害 ----

    /// <summary>
    /// ファイルが存在しない場合、InternalException に変換され、
    /// 元の例外が InnerException として保持されることを確認する。
    /// </summary>
    [TestMethod("ファイルが存在しなければInternalExceptionに変換する")]
    public void FindById_FileNotFound_ThrowsInternalException()
    {
        var repository = CreateRepository(CreateFilePath());

        var exception = Assert.ThrowsException<InternalException>(
            () => repository.FindById(new ReticleId("RT00001")));

        Assert.IsInstanceOfType(exception.InnerException, typeof(IOException));
    }

    /// <summary>
    /// ファイルの内容が JSON の形式でない場合、InternalException に変換され、
    /// 元の例外が InnerException として保持されることを確認する。
    /// </summary>
    [TestMethod("ファイルの内容がJSONの形式でなければInternalExceptionに変換する")]
    public void FindById_InvalidJson_ThrowsInternalException()
    {
        var repository = CreateRepository(CreateFile("JSON の形式ではない内容"));

        var exception = Assert.ThrowsException<InternalException>(
            () => repository.FindById(new ReticleId("RT00001")));

        Assert.IsInstanceOfType(exception.InnerException, typeof(JsonException));
    }

    /// <summary>
    /// ファイルの内容が null と記述されている場合、
    /// InternalException がスローされることを確認する。
    /// 元の例外が存在しないため、InnerException は設定されない。
    /// </summary>
    [TestMethod("ファイルの内容がnullであればInternalExceptionをスローする")]
    public void FindById_NullContent_ThrowsInternalException()
    {
        var repository = CreateRepository(CreateFile("null"));

        var exception = Assert.ThrowsException<InternalException>(
            () => repository.FindById(new ReticleId("RT00001")));

        Assert.IsNull(exception.InnerException);
    }


    // ---- 引数の検査 ----

    /// <summary>レチクル ID を指定しない場合は取得できないことを確認する。</summary>
    [TestMethod("レチクルIDがnullでは取得できない")]
    public void FindById_NullId_ThrowsArgumentNullException()
    {
        var repository = CreateRepository(CreateFile(ValidContent));

        Assert.ThrowsException<ArgumentNullException>(() => repository.FindById(null!));
    }

    /// <summary>
    /// ファイルのパスを指定しない場合は生成できないことを確認する。
    /// 他の引数についても、同じ方法で検証できる。
    /// </summary>
    [TestMethod("ファイルのパスがnullでは生成できない")]
    public void Constructor_NullFilePath_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new ReticleFileRepository(null!, new ReticleRestoreAdapter()));
    }
}