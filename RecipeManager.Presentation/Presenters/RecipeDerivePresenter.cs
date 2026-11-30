using RecipeManager.Application.Commands;
using RecipeManager.Application.Exceptions;
using RecipeManager.Application.Results;
using RecipeManager.Application.Usecases;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Presentation.Views;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Presentation.Presenters;
/// <summary>
/// 派生版作成画面の Presenter。
/// 利用者の操作に対して、ユースケース「レシピを編集して派生版を作成する」を呼び出し、
/// 結果の表示を IRecipeDeriveView に依頼する。
/// 
/// 本クラスは Windows フォームの型に依存しない。
/// 画面に対する操作は IRecipeDeriveView を介して行うため、画面を起動せずにテストできる。
/// 業務ルールと手順の進行は実装せず、入力値と表示の形式の変換は Adapter に委譲している。
/// </summary>
public class RecipeDerivePresenter
{
    /// <summary>
    /// 利用者が対処できない障害が発生した場合に表示する、定型のメッセージ。
    /// 例外のメッセージは技術的な情報を含むため、画面には表示しない。
    /// </summary>
    private const string UnexpectedErrorMessage =
        "システムで障害が発生しました。管理者に連絡してください。";

    private readonly IDeriveRecipeUsecase _usecase;
    private readonly IAdapter<DeriveRecipeInputViewModel, DeriveRecipeCommand> _inputAdapter;
    private readonly IAdapter<DeriveRecipeResult, DerivedRecipeViewModel> _derivedAdapter;

    /// <summary>操作の対象とする画面。Form の生成時に SetView で設定される。</summary>
    private IRecipeDeriveView? _view;

    /// <summary>
    /// 依存する要素をコンストラクタインジェクションで受け取る。
    /// </summary>
    /// <param name="usecase">ユースケース「レシピを編集して派生版を作成する」。</param>
    /// <param name="inputAdapter">画面の入力値を Command に変換する Adapter。</param>
    /// <param name="derivedAdapter">Result を ViewModel に変換する Adapter。</param>
    public RecipeDerivePresenter(
        IDeriveRecipeUsecase usecase,
        IAdapter<DeriveRecipeInputViewModel, DeriveRecipeCommand> inputAdapter,
        IAdapter<DeriveRecipeResult, DerivedRecipeViewModel> derivedAdapter)
    {
        ArgumentNullException.ThrowIfNull(usecase);
        ArgumentNullException.ThrowIfNull(inputAdapter);
        ArgumentNullException.ThrowIfNull(derivedAdapter);

        _usecase = usecase;
        _inputAdapter = inputAdapter;
        _derivedAdapter = derivedAdapter;
    }

    /// <summary>
    /// 操作の対象とする画面を設定する。
    /// Form が、コンストラクタの中で自身を指定して呼び出す。
    /// </summary>
    /// <param name="view">操作の対象とする画面。</param>
    public void SetView(IRecipeDeriveView view)
    {
        ArgumentNullException.ThrowIfNull(view);

        _view = view;
    }

    /// <summary>
    /// 設定されている画面を取得する。
    /// 設定されていない場合はプログラムの誤りであるため、InvalidOperationException をスローする。
    /// </summary>
    private IRecipeDeriveView GetView()
    {
        if (_view is null)
        {
            throw new InvalidOperationException("画面が設定されていません。SetView を呼び出してください。");
        }

        return _view;
    }


    /// <summary>
    /// 画面の入力値から派生版を作成し、内容の表示を依頼する。
    /// 「作成」ボタンの操作時に、Form から呼び出される。
    /// </summary>
    public void Derive()
    {
        var view = GetView();

        try
        {
            // 1. 画面の入力値を取得する。
            var input = view.Input;

            // 2. 入力値を Command に変換する。
            //    数値として解釈できない場合は、Adapter が FormatException をスローする。
            var command = _inputAdapter.Convert(input);

            // 3. ユースケースを呼び出し、派生版を作成する。
            var result = _usecase.Derive(command);

            // 4. Result を ViewModel に変換する。
            var viewModel = _derivedAdapter.Convert(result);

            // 5. 作成した派生版の内容の表示を依頼する。
            view.ShowDerivedRecipe(viewModel);
        }
        catch (FormatException exception)
        {
            // 数値として解釈できない入力は、例外のメッセージを表示する。
            view.ShowWarning(exception.Message);
        }
        catch (DomainException exception)
        {
            // 業務ルールの違反は、例外のメッセージを表示する。
            view.ShowWarning(exception.Message);
        }
        catch (RecipeNotFoundException exception)
        {
            // 派生元のレシピが存在しない場合は、例外のメッセージを表示する。
            view.ShowWarning(exception.Message);
        }
        catch (Exception)
        {
            // 利用者が対処できない障害として、定型のメッセージを表示する。
            view.ShowError(UnexpectedErrorMessage);
        }
    }
}