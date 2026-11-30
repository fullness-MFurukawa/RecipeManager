using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Repositories;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Infrastructure.Repositories;
/// <summary>
/// IReticleRepository の実装クラス。
/// レチクルの情報を、クラスの内部（メモリ上）に保持する。
/// 
/// ファイルやデータベースを用意できない環境で、ReticleFileRepository の代わりに用いる。
/// </summary>
public class InMemoryReticleRepository : IReticleRepository
{
    /// <summary>レチクル ID の文字列をキーとして、レチクルを保持する。</summary>
    private readonly Dictionary<string, Reticle> _reticles = new Dictionary<string, Reticle>();

    /// <summary>
    /// 研修用のレチクルを保持した状態で生成する。
    /// 保持する内容は、reticles.json と同じである。
    /// </summary>
    public InMemoryReticleRepository()
    {
        Add("RT00001", "レイヤーA用");
        Add("RT00002", "レイヤーB用");
        Add("RT00003", "レイヤーC用");
    }

    /// <summary>
    /// レチクルを生成し、一覧に追加する。
    /// </summary>
    private void Add(string reticleId, string name)
    {
        _reticles.Add(reticleId, new Reticle(new ReticleId(reticleId), name));
    }


    /// <summary>
    /// 指定されたレチクル ID のレチクルを取得する。
    /// 対象が存在しない場合は、ReticleFileRepository と同じく null を返す。
    /// </summary>
    /// <param name="reticleId">取得するレチクルのレチクル ID。</param>
    /// <returns>レチクル。存在しない場合は null。</returns>
    public Reticle? FindById(ReticleId reticleId)
    {
        ArgumentNullException.ThrowIfNull(reticleId);

        if (_reticles.TryGetValue(reticleId.Value, out var reticle))
        {
            return reticle;
        }

        return null;
    }
}