using External.RecipeDataAccess;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Factories;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Infrastructure.Adapters;
/// <summary>
/// RecipeEntity を Recipe に変換する Adapter。
/// 保存データから集約を復元するために用いる。
/// 
/// 本クラスは、データエンティティの各項目から値オブジェクトを生成する。
/// 業務ルールの検証は値オブジェクトのコンストラクタが行い、
/// 集約の組み立てはドメイン層のファクトリに委譲する。
/// </summary>
public class RecipeRestoreAdapter : IAdapter<RecipeEntity, Recipe>
{
    private readonly IRecipeFactory _recipeFactory;

    /// <summary>
    /// 集約の組み立てを委譲するファクトリを受け取る。
    /// </summary>
    /// <param name="recipeFactory">レシピのファクトリ。</param>
    public RecipeRestoreAdapter(IRecipeFactory recipeFactory)
    {
        ArgumentNullException.ThrowIfNull(recipeFactory);

        _recipeFactory = recipeFactory;
    }

    /// <summary>
    /// データエンティティから集約を復元する。
    /// </summary>
    /// <param name="source">変換元のデータエンティティ。</param>
    /// <returns>復元したレシピ。</returns>
    /// <exception cref="RecipeManager.Domain.Exceptions.DomainException">
    /// 保存データが業務ルールに違反する場合。値オブジェクトのコンストラクタがスローする。
    /// </exception>
    public Recipe Convert(RecipeEntity source)
    {
        ArgumentNullException.ThrowIfNull(source);

        // ショットの座標を、保存されていた順序のまま値オブジェクトに変換する。
        var positions = new List<ShotPosition>();
        foreach (var shot in source.Shots)
        {
            positions.Add(new ShotPosition(shot.X, shot.Y));
        }

        // 各項目から値オブジェクトを生成し、ファクトリの Restore で集約を組み立てる。
        // リビジョンには、保存されていた値を指定する。
        return _recipeFactory.Restore(
            new RecipeId(source.RecipeId),
            new RecipeRevision(source.Revision),
            source.Name,
            new LayerName(source.LayerName),
            new Magnification(source.MagnificationDenominator),
            new ReticleId(source.ReticleId),
            new ExposureDose(source.ExposureDose),
            new FocusOffset(source.FocusOffset),
            new ShotLayout(positions));
    }
}