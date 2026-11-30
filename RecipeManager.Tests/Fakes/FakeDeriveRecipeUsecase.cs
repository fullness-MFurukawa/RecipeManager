using RecipeManager.Application.Commands;
using RecipeManager.Application.Results;
using RecipeManager.Application.Usecases;

namespace RecipeManager.Tests.Fakes;
/// <summary>
/// IDeriveRecipeUsecase の仮実装（フェイク）。
/// 
/// 派生版の作成は行わず、テストが設定した Result を返すか、テストが設定した例外をスローする。
/// 受け取った Command を記録するため、Presenter が渡した値をテストで確認できる。
/// </summary>
public class FakeDeriveRecipeUsecase : IDeriveRecipeUsecase
{
    /// <summary>Derive の戻り値。テストが設定する。</summary>
    public DeriveRecipeResult? ResultToReturn { get; set; }

    /// <summary>Derive でスローする例外。null の場合はスローしない。</summary>
    public Exception? ExceptionToThrow { get; set; }

    /// <summary>最後に受け取った Command。呼び出されていない場合は null。</summary>
    public DeriveRecipeCommand? LastCommand { get; private set; }

    public DeriveRecipeResult Derive(DeriveRecipeCommand command)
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
