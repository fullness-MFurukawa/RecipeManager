using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Repositories;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Tests.Fakes;

/// <summary>
/// テスト用の IRecipeRepository 実装。
/// レシピをメモリ上に保持し、データベースやファイルを用いずに動作する。
/// インターフェイスがドメイン層に定義されているため、
/// インフラストラクチャ層の実装がなくてもドメイン層の検証が行える。
/// 呼び出された回数や引数を記録するモックとは異なり、
/// 本クラスは実際に動作する簡易な実装である。
/// FakeReticleRepository と異なり、テストの準備のための専用メソッドは設けていない。
/// インターフェイスに定義された Save により、前提となるレシピを登録できるためである。
/// </summary>
public class FakeRecipeRepository : IRecipeRepository
{
    /// <summary>
    /// 保持しているレシピ。
    /// 識別子をキーとするため、RecipeId が値として比較できることに依存している。
    /// </summary>
    private readonly Dictionary<RecipeId, Recipe> _recipes = new();

    /// <summary>
    /// 識別子に対応するレシピを取得する。
    /// 存在しない場合は null を返すという、インターフェイスの取り決めに従う。
    /// </summary>
    public Recipe? FindById(RecipeId id)
    {
        ArgumentNullException.ThrowIfNull(id);

        return _recipes.TryGetValue(id, out var recipe) ? recipe : null;
    }

    /// <summary>
    /// 保持しているすべてのレシピを取得する。
    /// 内部のコレクションをそのまま返さず、複製したリストを返す。
    /// 呼び出し側の操作によって、保持している内容が変更されることを防ぐためである。
    /// </summary>
    public IReadOnlyList<Recipe> FindAll()
    {
        return new List<Recipe>(_recipes.Values);
    }

    /// <summary>
    /// レシピを保存する。
    /// 同じ識別子のレシピが既に保持されている場合は、新しい内容で置き換える。
    /// 新規の登録と更新を区別しないという、リポジトリの保存の取り決めに従う。
    /// </summary>
    public void Save(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        _recipes[recipe.Id] = recipe;
    }
}
