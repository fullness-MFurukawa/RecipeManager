using RecipeManager.Application.Commands;
using RecipeManager.Application.Exceptions;
using RecipeManager.Application.Results;
using RecipeManager.Application.Usecases;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Repositories;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Application.Interactors;
/// <summary>
/// ユースケース「レシピを選択して実行する」の実装クラス。
/// ドメイン層の要素と Adapter を使用して、ユースケースの手順を進行する。
/// 
/// 本クラスは手順の順序のみを制御する。
/// 業務ルールは値オブジェクトと集約に、型の変換は Adapter に委譲している。
/// 依存する要素はすべてインターフェイスで受け取るため、
/// インフラストラクチャ層の実装クラスには依存しない。
/// </summary>
public class SelectAndExecuteRecipeInteractor : ISelectAndExecuteRecipeUsecase
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IAdapter<ExecuteRecipeCommand, RecipeId> _commandAdapter;
    private readonly IAdapter<Recipe, RecipeSummaryResult> _summaryResultAdapter;
    private readonly IAdapter<Recipe, ExecuteRecipeResult> _executeResultAdapter;

    /// <summary>
    /// 依存する要素をコンストラクタインジェクションで受け取る。
    /// </summary>
    /// <param name="recipeRepository">レシピのリポジトリ。</param>
    /// <param name="commandAdapter">Command をレシピ ID に変換する Adapter。</param>
    /// <param name="summaryResultAdapter">レシピを一覧用の Result に変換する Adapter。</param>
    /// <param name="executeResultAdapter">レシピを実行用の Result に変換する Adapter。</param>
    public SelectAndExecuteRecipeInteractor(
        IRecipeRepository recipeRepository,
        IAdapter<ExecuteRecipeCommand, RecipeId> commandAdapter,
        IAdapter<Recipe, RecipeSummaryResult> summaryResultAdapter,
        IAdapter<Recipe, ExecuteRecipeResult> executeResultAdapter)
    {
        ArgumentNullException.ThrowIfNull(recipeRepository);
        ArgumentNullException.ThrowIfNull(commandAdapter);
        ArgumentNullException.ThrowIfNull(summaryResultAdapter);
        ArgumentNullException.ThrowIfNull(executeResultAdapter);

        _recipeRepository = recipeRepository;
        _commandAdapter = commandAdapter;
        _summaryResultAdapter = summaryResultAdapter;
        _executeResultAdapter = executeResultAdapter;
    }

    /// <summary>
    /// 登録されているレシピの一覧を取得する。
    /// 1 件も登録されていない場合は、空のリストを返す。
    /// </summary>
    public IReadOnlyList<RecipeSummaryResult> GetRecipes()
    {
        // 1. すべてのレシピを取得する。
        var recipes = _recipeRepository.FindAll();

        // 2. 各レシピを Result に変換する。変換の処理は Adapter に委譲する。
        var results = new List<RecipeSummaryResult>();
        foreach (var recipe in recipes)
        {
            results.Add(_summaryResultAdapter.Convert(recipe));
        }

        return results;
    }

    /// <summary>
    /// 選択されたレシピを取得し、実行対象として確定する。
    /// </summary>
    /// <param name="command">実行するレシピの指定。</param>
    /// <returns>実行対象として確定したレシピの内容。</returns>
    /// <exception cref="RecipeNotFoundException">指定されたレシピが存在しない場合。</exception>
    public ExecuteRecipeResult Execute(ExecuteRecipeCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        // 1. Command を値オブジェクトに変換する。
        //    レシピ ID の書式が正しくない場合は、RecipeId のコンストラクタが DomainException をスローする。
        //    DomainException は捕捉せず、プレゼンテーション層に伝播させる。
        var recipeId = _commandAdapter.Convert(command);

        // 2. 対象のレシピを取得する。
        var recipe = _recipeRepository.FindById(recipeId);

        // 3. レシピが存在しない場合は、手順を継続できないため、
        //    アプリケーション層の例外をスローする。
        if (recipe is null)
        {
            throw new RecipeNotFoundException(command.RecipeId);
        }

        // 4. レシピを Result に変換して返す。
        return _executeResultAdapter.Convert(recipe);
    }
}