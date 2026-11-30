using RecipeManager.Application.Commands;
using RecipeManager.Application.Results;

namespace RecipeManager.Application.Usecases;
/// <summary>
/// ユースケース「レシピを編集して派生版を作成する」のインターフェイス。
/// 既存のレシピを派生元として、露光条件を変更した派生版を作成する手順を表す。
/// 
/// プレゼンテーション層は本インターフェイスのみに依存し、実装クラスを参照しない。
/// 引数と戻り値には Command と Result を用い、ドメイン層の型を公開しない。
/// </summary>
public interface IDeriveRecipeUsecase
{
    /// <summary>
    /// 派生元のレシピから派生版を作成し、保存する。
    /// 派生元のレシピが存在しない場合は、アプリケーション層の例外をスローする。
    /// 派生版の内容が業務ルールに違反する場合は、DomainException をスローする。
    /// </summary>
    /// <param name="command">派生元のレシピと、派生版に設定する内容の指定。</param>
    /// <returns>作成した派生版の内容。</returns>
    DeriveRecipeResult Derive(DeriveRecipeCommand command);
}