using RecipeManager.Application.Results;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Presentation.Adapters;
/// <summary>
/// RecipeSummaryResult を RecipeSummaryViewModel に変換する Adapter。
/// レシピの一覧の 1 件分の表示の内容を生成する。
/// 
/// 本クラスは、表示の形式への変換のみを行う。
/// </summary>
public class RecipeSummaryViewModelAdapter : IAdapter<RecipeSummaryResult, RecipeSummaryViewModel>
{
    /// <summary>
    /// Result の各項目を、表示する形式の文字列に変換する。
    /// </summary>
    /// <param name="source">変換元の Result。</param>
    /// <returns>一覧の 1 件分の表示の内容。</returns>
    public RecipeSummaryViewModel Convert(RecipeSummaryResult source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new RecipeSummaryViewModel(
            source.RecipeId,
            source.Name,
            $"v{source.Revision}");
    }
}