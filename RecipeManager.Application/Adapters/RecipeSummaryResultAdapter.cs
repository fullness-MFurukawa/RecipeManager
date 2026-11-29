using RecipeManager.Application.Results;
using RecipeManager.Domain.Entities;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Application.Adapters;
/// <summary>
/// Recipe を RecipeSummaryResult に変換する Adapter。
/// レシピの一覧の 1 件分の内容を生成する。
/// 
/// 値オブジェクトが保持する値を取り出し、組み込み型の項目に設定する。
/// </summary>
public class RecipeSummaryResultAdapter : IAdapter<Recipe, RecipeSummaryResult>
{
    /// <summary>
    /// レシピから、一覧の表示に必要な項目のみを取り出して Result を生成する。
    /// </summary>
    /// <param name="source">変換元のレシピ。</param>
    /// <returns>一覧の 1 件分の内容。</returns>
    public RecipeSummaryResult Convert(Recipe source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new RecipeSummaryResult(
            source.Id.Value,
            source.Name,
            source.Revision.Value);
    }
}