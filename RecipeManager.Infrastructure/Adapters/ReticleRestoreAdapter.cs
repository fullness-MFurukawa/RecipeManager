using RecipeManager.Domain.Entities;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Infrastructure.Repositories;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Infrastructure.Adapters;
/// <summary>
/// ReticleData を Reticle に変換する Adapter。
/// ファイルから読み取った値から、レチクルを復元するために用いる。
/// 
/// 本クラスは値の変換のみを行い、業務ルールの検証は実装しない。
/// レチクル ID の書式は ReticleId のコンストラクタが、
/// 名称が空でないことは Reticle のコンストラクタが検証する。
/// </summary>
public class ReticleRestoreAdapter : IAdapter<ReticleData, Reticle>
{
    /// <summary>
    /// ファイルの 1 件分の項目から、レチクルを復元する。
    /// Reticle はファクトリを定義していないため、コンストラクタを用いて生成する。
    /// </summary>
    /// <param name="source">変換元の項目。</param>
    /// <returns>復元したレチクル。</returns>
    /// <exception cref="RecipeManager.Domain.Exceptions.DomainException">
    /// ファイルの値が業務ルールに違反する場合。
    /// </exception>
    public Reticle Convert(ReticleData source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new Reticle(new ReticleId(source.ReticleId), source.Name);
    }
}