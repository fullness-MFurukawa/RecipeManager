using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Repositories;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Fakes;

/// <summary>
/// テスト用の IReticleRepository 実装。
/// レチクルをメモリ上に保持し、データベースやファイルを用いずに動作する。
/// インターフェイスがドメイン層に定義されているため、
/// インフラストラクチャ層の実装がなくてもドメイン層の検証が行える。
/// 呼び出された回数や引数を記録するモックとは異なり、
/// 本クラスは実際に動作する簡易な実装である。
/// この形であれば、インフラストラクチャ層が完成するまでの間、
/// アプリケーションを動かして確認することもできる。
/// </summary>
public class FakeReticleRepository : IReticleRepository
{
    /// <summary>
    /// 保持しているレチクル。
    /// 識別子をキーとするため、ReticleId が値として比較できることに依存している。
    /// </summary>
    private readonly Dictionary<ReticleId, Reticle> _reticles = new();

    /// <summary>
    /// テストの前提として、取得できるレチクルを登録する。
    /// 本メソッドはインターフェイスに定義されておらず、テストの準備のためだけに設けている。
    /// </summary>
    public void Add(Reticle reticle)
    {
        ArgumentNullException.ThrowIfNull(reticle);

        _reticles[reticle.Id] = reticle;
    }

    /// <summary>
    /// 識別子に対応するレチクルを取得する。
    /// 存在しない場合は null を返すという、インターフェイスの取り決めに従う。
    /// </summary>
    public Reticle? FindById(ReticleId id)
    {
        ArgumentNullException.ThrowIfNull(id);

        return _reticles.TryGetValue(id, out var reticle) ? reticle : null;
    }
}