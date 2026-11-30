using System.Globalization;
using RecipeManager.Application.Results;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Presentation.Adapters;
/// <summary>
/// DeriveRecipeResult を DerivedRecipeViewModel に変換する Adapter。
/// 作成した派生版の表示の内容を生成する。
/// 
/// 本クラスは、単位の付加や桁数の指定など、表示の形式への変換のみを行う。
/// </summary>
public class DerivedRecipeViewModelAdapter : IAdapter<DeriveRecipeResult, DerivedRecipeViewModel>
{
    /// <summary>
    /// Result の各項目を、表示する形式の文字列に変換する。
    /// </summary>
    /// <param name="source">変換元の Result。</param>
    /// <returns>作成した派生版の表示の内容。</returns>
    public DerivedRecipeViewModel Convert(DeriveRecipeResult source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new DerivedRecipeViewModel(
            source.RecipeId,
            source.Name,
            $"v{source.Revision}",
            source.ExposureDose.ToString("0.0", CultureInfo.InvariantCulture) + " mJ/cm²",
            source.FocusOffset.ToString("0.00", CultureInfo.InvariantCulture) + " μm");
    }
}