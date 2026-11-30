using System.Globalization;
using RecipeManager.Application.Results;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Presentation.Adapters;
/// <summary>
/// ExecuteRecipeResult を ExecutedRecipeViewModel に変換する Adapter。
/// 実行対象として確定したレシピの表示の内容を生成する。
/// 
/// 本クラスは、単位の付加や桁数の指定など、表示の形式への変換のみを行う。
/// </summary>
public class ExecutedRecipeViewModelAdapter : IAdapter<ExecuteRecipeResult, ExecutedRecipeViewModel>
{
    /// <summary>
    /// Result の各項目を、表示する形式の文字列に変換する。
    /// 数値の変換では、実行する環境の設定によって結果が変化しないよう、
    /// InvariantCulture を指定する。
    /// </summary>
    /// <param name="source">変換元の Result。</param>
    /// <returns>実行対象として確定したレシピの表示の内容。</returns>
    public ExecutedRecipeViewModel Convert(ExecuteRecipeResult source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new ExecutedRecipeViewModel(
            source.RecipeId,
            source.Name,
            $"v{source.Revision}",
            source.LayerName,
            $"1/{source.MagnificationDenominator}",
            source.ReticleId,
            source.ExposureDose.ToString("0.0", CultureInfo.InvariantCulture) + " mJ/cm²",
            source.FocusOffset.ToString("0.00", CultureInfo.InvariantCulture) + " μm",
            $"{source.ShotCount} ショット");
    }
}