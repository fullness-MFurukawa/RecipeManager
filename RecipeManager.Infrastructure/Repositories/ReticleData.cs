namespace RecipeManager.Infrastructure.Repositories;
/// <summary>
/// レチクルのファイルの 1 件分の項目を表す型。
/// ファイルから読み取った値を、組み込み型のまま保持する。
/// 
/// 値の書式は検証しない。業務ルールの検証は、ドメインモデルに変換する時点で
/// 値オブジェクトとエンティティが行う。
/// 本クラスは、インフラストラクチャ層の内部でのみ用いる。
/// </summary>
public class ReticleData
{
    /// <summary>レチクル ID。</summary>
    public string ReticleId { get; set; } = string.Empty;

    /// <summary>名称。</summary>
    public string Name { get; set; } = string.Empty;
}