using System.Globalization;
using RecipeManager.Application.Commands;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Presentation.Adapters;
/// <summary>
/// DeriveRecipeInputViewModel を DeriveRecipeCommand に変換する Adapter。
/// 
/// 文字列で入力された露光量とフォーカス補正値を、数値に変換する。
/// 本クラスは、数値として解釈できることのみを確認する。
/// 値の範囲や書式などの業務ルールは検証せず、ドメイン層に委譲する。
/// </summary>
public class DeriveRecipeInputViewModelAdapter : IAdapter<DeriveRecipeInputViewModel, DeriveRecipeCommand>
{
    /// <summary>
    /// 画面の入力値から Command を生成する。
    /// </summary>
    /// <param name="source">変換元の入力値。</param>
    /// <returns>ユースケースに渡す Command。</returns>
    /// <exception cref="FormatException">
    /// 露光量またはフォーカス補正値を、数値として解釈できない場合。
    /// </exception>
    public DeriveRecipeCommand Convert(DeriveRecipeInputViewModel source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var exposureDose = ParseNumber(source.ExposureDose, "露光量");
        var focusOffset = ParseNumber(source.FocusOffset, "フォーカス補正値");

        return new DeriveRecipeCommand(
            source.SourceRecipeId,
            source.NewRecipeId,
            source.NewName,
            exposureDose,
            focusOffset);
    }

    /// <summary>
    /// 文字列を数値に変換する。
    /// 数値として解釈できない場合は、利用者に向けたメッセージを持つ FormatException をスローする。
    /// 実行する環境の設定によって結果が変化しないよう、InvariantCulture を指定する。
    /// </summary>
    private static double ParseNumber(string text, string itemName)
    {
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            || double.IsNaN(value)
            || double.IsInfinity(value))
        {
            throw new FormatException($"{itemName}には数値を入力してください。");
        }

        return value;
    }
}