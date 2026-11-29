using RecipeManager.Domain.Entities;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Domain.Factories;
/// <summary>
/// レシピの生成を担うファクトリのインターフェイス。
/// 生成には新規作成・派生・復元という3つの状況があり、状況ごとにメソッドを分けている。
/// 
/// インターフェイスとして定義する理由は次のとおりである。
/// ・ファクトリは、アプリケーション層（新規作成、派生）とインフラストラクチャ層（復元）の
///   両方から利用される。利用側が具象クラスではなくインターフェイスに依存することで、
///   依存の向きをドメイン層の抽象に統一できる。
/// ・利用側のテストにおいて、ファクトリを仮実装に差し替えることができる。
/// 
/// 本インターフェイスは集約の組み立てのみを対象とする。
/// 保存データなど他の形式からの変換は対象とせず、変換済みの値オブジェクトを引数に受け取る。
/// </summary>
public interface IRecipeFactory
{
    /// <summary>
    /// 新しいレシピを作成する。
    /// リビジョンを引数に取らず、新規作成されたレシピは必ず初版から始まる。
    /// </summary>
    Recipe Create(
        RecipeId id,
        string name,
        LayerName layerName,
        Magnification magnification,
        ReticleId reticleId,
        ExposureDose exposureDose,
        FocusOffset focusOffset,
        ShotLayout shotLayout);

    /// <summary>
    /// 既存のレシピから派生版を作成する。
    /// 派生版は元のレシピの条件を引き継ぐが、別の識別子を持つ独立したレシピであり、
    /// リビジョンは初版から始まる。元のレシピは変更しない。
    /// </summary>
    /// <param name="source">条件の引き継ぎ元となるレシピ。</param>
    /// <param name="newId">派生版に与える識別子。元のレシピとは異なるものを指定する。</param>
    /// <param name="newName">派生版に与える名称。</param>
    Recipe Derive(Recipe source, RecipeId newId, string newName);

    /// <summary>
    /// 保存済みのデータからレシピを復元する。
    /// 保存されていたリビジョンを引数に取り、そのまま用いる。
    /// </summary>
    Recipe Restore(
        RecipeId id,
        RecipeRevision revision,
        string name,
        LayerName layerName,
        Magnification magnification,
        ReticleId reticleId,
        ExposureDose exposureDose,
        FocusOffset focusOffset,
        ShotLayout shotLayout);
}