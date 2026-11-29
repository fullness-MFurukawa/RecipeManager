using RecipeManager.Application.Commands;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Application.Adapters;
/// <summary>
/// ExecuteRecipeCommand を RecipeId に変換する Adapter。
/// 
/// 本クラスは値の変換のみを行い、業務ルールの検証は実装しない。
/// レシピ ID の書式の検証は、RecipeId のコンストラクタが行う。
/// </summary>
public class ExecuteRecipeCommandAdapter : IAdapter<ExecuteRecipeCommand, RecipeId>
{
    /// <summary>
    /// Command が保持するレシピ ID から、値オブジェクトを生成する。
    /// </summary>
    /// <param name="source">変換元の Command。</param>
    /// <returns>レシピ ID を表す値オブジェクト。</returns>
    /// <exception cref="RecipeManager.Domain.Exceptions.DomainException">
    /// レシピ ID の書式が正しくない場合。RecipeId のコンストラクタがスローする。
    /// </exception>
    public RecipeId Convert(ExecuteRecipeCommand source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new RecipeId(source.RecipeId);
    }
}