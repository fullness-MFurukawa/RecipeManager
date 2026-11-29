using RecipeManager.Application.Results;
using RecipeManager.Domain.Entities;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Application.Adapters;
/// <summary>
/// Recipe を ExecuteRecipeResult に変換する Adapter。
/// 実行対象として確定したレシピの内容を生成する。
/// 
/// 値オブジェクトが保持する値を取り出し、組み込み型の項目に設定する。
/// </summary>
public class ExecuteRecipeResultAdapter : IAdapter<Recipe, ExecuteRecipeResult>
{
    /// <summary>
    /// レシピのすべての項目を取り出して Result を生成する。
    /// 縮小倍率は分母の値を、ショットレイアウトはショット数を設定する。
    /// </summary>
    /// <param name="source">変換元のレシピ。</param>
    /// <returns>実行対象として確定したレシピの内容。</returns>
    public ExecuteRecipeResult Convert(Recipe source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new ExecuteRecipeResult(
            source.Id.Value,
            source.Name,
            source.Revision.Value,
            source.LayerName.Value,
            source.Magnification.Denominator,
            source.ReticleId.Value,
            source.ExposureDose.Value,
            source.FocusOffset.Value,
            source.ShotLayout.Count);
    }
}
