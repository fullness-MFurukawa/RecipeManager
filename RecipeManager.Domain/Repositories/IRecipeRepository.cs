using RecipeManager.Domain.Entities;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Domain.Repositories;
/// <summary>
/// レシピの保存と取得を担うリポジトリのインターフェイス。
/// ドメイン層に定義することで、ドメイン層は永続化の手段に依存しない。
/// 実装はインフラストラクチャ層に配置する。
/// 引数と戻り値にはドメイン層の型のみを用い、
/// データベースやファイルに関する型は用いない。
/// リポジトリは集約ルートであるレシピを単位として定義している。
/// </summary>
public interface IRecipeRepository
{
    /// <summary>
    /// 識別子に対応するレシピを取得する。
    /// 存在しない場合は null を返す。
    /// </summary>
    Recipe? FindById(RecipeId id);

    /// <summary>
    /// 登録されているすべてのレシピを取得する。
    /// 1 件も登録されていない場合は、空のリストを返す。
    /// </summary>
    IReadOnlyList<Recipe> FindAll();

    /// <summary>
    /// レシピを保存する。
    /// 同じ識別子のレシピが既に保存されている場合は、新しい内容で置き換える。
    /// 新規の登録と更新を区別しない。
    /// </summary>
    void Save(Recipe recipe);
}