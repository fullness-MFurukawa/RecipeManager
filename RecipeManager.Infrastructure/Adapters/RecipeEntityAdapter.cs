using External.RecipeDataAccess;
using RecipeManager.Domain.Entities;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Infrastructure.Adapters;
/// <summary>
/// Recipe を RecipeEntity に変換する Adapter。
/// 集約を保存するために用いる。
/// 
/// 値オブジェクトが保持する値を取り出し、データエンティティの組み込み型の項目に設定する。
/// </summary>
public class RecipeEntityAdapter : IAdapter<Recipe, RecipeEntity>
{
    /// <summary>
    /// 集約からデータエンティティを生成する。
    /// </summary>
    /// <param name="source">変換元のレシピ。</param>
    /// <returns>保存するデータエンティティ。</returns>
    public RecipeEntity Convert(Recipe source)
    {
        ArgumentNullException.ThrowIfNull(source);

        // ショットの座標を、露光の順序のままデータエンティティに変換する。
        var shots = new List<ShotEntity>();
        foreach (var position in source.ShotLayout.Positions)
        {
            shots.Add(new ShotEntity { X = position.X, Y = position.Y });
        }

        return new RecipeEntity
        {
            RecipeId = source.Id.Value,
            Revision = source.Revision.Value,
            Name = source.Name,
            LayerName = source.LayerName.Value,
            MagnificationDenominator = source.Magnification.Denominator,
            ReticleId = source.ReticleId.Value,
            ExposureDose = source.ExposureDose.Value,
            FocusOffset = source.FocusOffset.Value,
            Shots = shots
        };
    }
}