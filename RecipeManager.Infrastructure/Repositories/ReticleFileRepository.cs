using System.Text.Json;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Repositories;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Infrastructure.Exceptions;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Infrastructure.Repositories;
/// <summary>
/// ファイルを読み取る、レチクルのリポジトリの実装クラス。
/// ドメイン層で定義された IReticleRepository を実装する。
/// 
/// 本クラスは、ファイルの読み取りと、例外の変換のみを行う。
/// ファイルの項目とドメインモデルの変換は Adapter に委譲し、業務ルールは実装しない。
/// ファイルの形式と入出力の例外は、本クラスの外に公開しない。
/// </summary>
public class ReticleFileRepository : IReticleRepository
{
    /// <summary>
    /// JSON の読み取りの設定。
    /// 項目名の大文字と小文字を区別せずに、プロパティと対応させる。
    /// </summary>
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly string _filePath;
    private readonly IAdapter<ReticleData, Reticle> _restoreAdapter;

    /// <summary>
    /// 依存する要素をコンストラクタインジェクションで受け取る。
    /// </summary>
    /// <param name="filePath">レチクルのファイルのパス。</param>
    /// <param name="restoreAdapter">ファイルの項目をレチクルに変換する Adapter。</param>
    public ReticleFileRepository(string filePath, IAdapter<ReticleData, Reticle> restoreAdapter)
    {
        ArgumentNullException.ThrowIfNull(filePath);
        ArgumentNullException.ThrowIfNull(restoreAdapter);

        _filePath = filePath;
        _restoreAdapter = restoreAdapter;
    }


    /// <summary>
    /// ファイルを読み取り、項目の一覧に変換する。
    /// 入出力の例外と、形式の誤りによる例外は、インフラストラクチャ層の例外に変換する。
    /// </summary>
    private List<ReticleData> Load()
    {
        List<ReticleData>? items;
        try
        {
            var json = File.ReadAllText(_filePath);
            items = JsonSerializer.Deserialize<List<ReticleData>>(json, Options);
        }
        catch (IOException exception)
        {
            // ファイルが存在しない場合や、読み取ることができない場合。
            throw new InternalException(
                $"レチクルのファイルの読み取りに失敗しました。ファイル：{_filePath}", exception);
        }
        catch (JsonException exception)
        {
            // ファイルの内容が JSON の形式でない場合。
            throw new InternalException(
                $"レチクルのファイルの内容が正しくありません。ファイル：{_filePath}", exception);
        }

        // 内容が null と記述されている場合は、元の例外が存在しないため、メッセージのみを指定する。
        if (items is null)
        {
            throw new InternalException(
                $"レチクルのファイルに内容がありません。ファイル：{_filePath}");
        }

        return items;
    }


    /// <summary>
    /// レチクル ID を指定して、レチクルを取得する。
    /// 該当するレチクルが存在しない場合は null を返す。
    /// </summary>
    /// <exception cref="InternalException">ファイルの読み取りに失敗した場合。</exception>
    public Reticle? FindById(ReticleId id)
    {
        ArgumentNullException.ThrowIfNull(id);

        // 1. ファイルを読み取り、項目の一覧に変換する。
        var items = Load();

        // 2. 指定されたレチクル ID と一致する項目を検索する。
        foreach (var item in items)
        {
            if (string.Equals(item.ReticleId, id.Value, StringComparison.Ordinal))
            {
                // 3. 一致する項目を、レチクルに変換して返す。
                //    ファイルの値が業務ルールに違反する場合は、DomainException がスローされる。
                return _restoreAdapter.Convert(item);
            }
        }

        // 4. 一致する項目がない場合は null を返す。
        //    例外として扱うかは、呼び出し側が決定する。
        return null;
    }
}