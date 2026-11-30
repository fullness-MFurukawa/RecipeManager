using RecipeManager.Application.Commands;
using RecipeManager.Application.Results;
using RecipeManager.Application.Usecases;

namespace RecipeManager.Tests.Fakes;
/// <summary>
/// ISelectAndExecuteRecipeUsecase の仮実装（フェイク）。
/// テストで指定された戻り値を返し、または指定された例外をスローする。
/// 
/// アプリケーション層より先の実装を用いずに、Presenter の動作を確認するために用いる。
/// </summary>
public class FakeSelectAndExecuteRecipeUsecase : ISelectAndExecuteRecipeUsecase
{
    /// <summary>GetRecipes が返すレシピの一覧。テストで追加する。</summary>
    public List<RecipeSummaryResult> RecipesToReturn { get; } = new List<RecipeSummaryResult>();

    /// <summary>Execute が返す Result。テストで設定する。</summary>
    public ExecuteRecipeResult? ResultToReturn { get; set; }

    /// <summary>
    /// スローする例外。設定されている場合、各メソッドはこの例外をスローする。
    /// </summary>
    public Exception? ExceptionToThrow { get; set; }

    /// <summary>Execute に渡された Command。呼び出されていない場合は null。</summary>
    public ExecuteRecipeCommand? LastCommand { get; private set; }

    public IReadOnlyList<RecipeSummaryResult> GetRecipes()
    {
        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return RecipesToReturn;
    }

    public ExecuteRecipeResult Execute(ExecuteRecipeCommand command)
    {
        LastCommand = command;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        if (ResultToReturn is null)
        {
            throw new InvalidOperationException("ResultToReturn が設定されていません。");
        }

        return ResultToReturn;
    }
}
