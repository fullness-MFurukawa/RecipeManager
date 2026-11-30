using External.RecipeDataAccess;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Repositories;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Infrastructure.Exceptions;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Infrastructure.Repositories;
/// <summary>
/// データアクセスライブラリを使用する、レシピのリポジトリの実装クラス。
/// ドメイン層で定義された IRecipeRepository を実装する。
/// 
/// 本クラスは、ライブラリの呼び出しと、例外の変換のみを行う。
/// データエンティティとドメインモデルの変換は Adapter に委譲し、業務ルールは実装しない。
/// データエンティティとライブラリの例外は、本クラスの外に公開しない。
/// </summary>
public class RecipeDbRepository : IRecipeRepository
{
    private readonly RecipeDataAccessor _dataAccessor;
    private readonly IAdapter<RecipeEntity, Recipe> _restoreAdapter;
    private readonly IAdapter<Recipe, RecipeEntity> _entityAdapter;

    /// <summary>
    /// 依存する要素をコンストラクタインジェクションで受け取る。
    /// </summary>
    /// <param name="dataAccessor">レシピの保存データにアクセスするライブラリのクラス。</param>
    /// <param name="restoreAdapter">データエンティティをレシピに復元する Adapter。</param>
    /// <param name="entityAdapter">レシピをデータエンティティに変換する Adapter。</param>
    public RecipeDbRepository(
        RecipeDataAccessor dataAccessor,
        IAdapter<RecipeEntity, Recipe> restoreAdapter,
        IAdapter<Recipe, RecipeEntity> entityAdapter)
    {
        ArgumentNullException.ThrowIfNull(dataAccessor);
        ArgumentNullException.ThrowIfNull(restoreAdapter);
        ArgumentNullException.ThrowIfNull(entityAdapter);

        _dataAccessor = dataAccessor;
        _restoreAdapter = restoreAdapter;
        _entityAdapter = entityAdapter;
    }

    /// <summary>
    /// レシピ ID を指定して、レシピを取得する。
    /// 該当するレシピが存在しない場合は null を返す。
    /// </summary>
    /// <exception cref="InternalException">ライブラリの処理が失敗した場合。</exception>
    public Recipe? FindById(RecipeId id)
    {
        ArgumentNullException.ThrowIfNull(id);

        // 1. 識別子の値を指定して、データエンティティを取得する。
        //    ライブラリの例外は、インフラストラクチャ層の例外に変換する。
        RecipeEntity? entity;
        try
        {
            entity = _dataAccessor.Select(id.Value);
        }
        catch (DataAccessException exception)
        {
            throw new InternalException($"レシピの取得に失敗しました。レシピ ID：{id}", exception);
        }

        // 2. 取得できない場合は null を返す。
        //    例外として扱うかは、呼び出し側が決定する。
        if (entity is null)
        {
            return null;
        }

        // 3. データエンティティをレシピに復元して返す。
        //    保存データが業務ルールに違反する場合は、Adapter が DomainException をスローする。
        return _restoreAdapter.Convert(entity);
    }

    /// <summary>
    /// すべてのレシピを取得する。
    /// 1 件も存在しない場合は、空のリストを返す。
    /// </summary>
    /// <exception cref="InternalException">ライブラリの処理が失敗した場合。</exception>
    public IReadOnlyList<Recipe> FindAll()
    {
        // 1. すべてのデータエンティティを取得する。
        List<RecipeEntity> entities;
        try
        {
            entities = _dataAccessor.SelectAll();
        }
        catch (DataAccessException exception)
        {
            throw new InternalException("レシピの一覧の取得に失敗しました。", exception);
        }

        // 2. 各データエンティティをレシピに復元して返す。
        var recipes = new List<Recipe>();
        foreach (var entity in entities)
        {
            recipes.Add(_restoreAdapter.Convert(entity));
        }

        return recipes;
    }

    /// <summary>
    /// レシピを保存する。
    /// 同じレシピ ID のレシピが保存されている場合は、内容を置き換える。
    /// </summary>
    /// <exception cref="InternalException">ライブラリの処理が失敗した場合。</exception>
    public void Save(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        // 1. レシピをデータエンティティに変換する。
        var entity = _entityAdapter.Convert(recipe);

        // 2. データエンティティを保存する。
        //    ライブラリの例外は、インフラストラクチャ層の例外に変換する。
        try
        {
            _dataAccessor.InsertOrUpdate(entity);
        }
        catch (DataAccessException exception)
        {
            throw new InternalException($"レシピの保存に失敗しました。レシピ ID：{recipe.Id}", exception);
        }
    }
}