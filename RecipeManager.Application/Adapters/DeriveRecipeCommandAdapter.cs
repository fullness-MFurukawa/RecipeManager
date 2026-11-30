using RecipeManager.Application.Commands;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Application.Adapters;
/// <summary>
/// DeriveRecipeCommand を DeriveRecipeParameter に変換する Adapter。
/// 
/// 本クラスは値の変換のみを行い、業務ルールの検証は実装しない。
/// レシピ ID の書式、露光量とフォーカス補正値の範囲は、
/// 各値オブジェクトのコンストラクタが検証する。
/// </summary>
public class DeriveRecipeCommandAdapter : IAdapter<DeriveRecipeCommand, DeriveRecipeParameter>
{
    /// <summary>
    /// Command の各項目から値オブジェクトを生成する。
    /// </summary>
    /// <param name="source">変換元の Command。</param>
    /// <returns>変換後の値オブジェクトを保持する型。</returns>
    /// <exception cref="RecipeManager.Domain.Exceptions.DomainException">
    /// Command の値が業務ルールに違反する場合。値オブジェクトのコンストラクタがスローする。
    /// </exception>
    public DeriveRecipeParameter Convert(DeriveRecipeCommand source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new DeriveRecipeParameter(
            new RecipeId(source.SourceRecipeId),
            new RecipeId(source.NewRecipeId),
            source.NewName,
            new ExposureDose(source.ExposureDose),
            new FocusOffset(source.FocusOffset));
    }

}
