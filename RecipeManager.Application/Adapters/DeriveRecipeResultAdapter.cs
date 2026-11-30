using RecipeManager.Application.Results;
using RecipeManager.Domain.Entities;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Application.Adapters;
/// <summary>
/// Recipe を DeriveRecipeResult に変換する Adapter。
/// 作成した派生版の内容を生成する。
/// 
/// 値オブジェクトが保持する値を取り出し、組み込み型の項目に設定する。
/// </summary>
public class DeriveRecipeResultAdapter : IAdapter<Recipe, DeriveRecipeResult>
{
    /// <summary>
    /// レシピから、派生版の内容の表示に必要な項目を取り出して Result を生成する。
    /// </summary>
    /// <param name="source">変換元のレシピ。</param>
    /// <returns>作成した派生版の内容。</returns>
    public DeriveRecipeResult Convert(Recipe source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new DeriveRecipeResult(
            source.Id.Value,
            source.Name,
            source.Revision.Value,
            source.ExposureDose.Value,
            source.FocusOffset.Value);
    }
}