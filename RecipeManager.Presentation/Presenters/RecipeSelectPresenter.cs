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
/// レシピ選択画面の Presenter。
/// 利用者の操作に対して、ユースケース「レシピを選択して実行する」を呼び出し、
/// 結果の表示を IRecipeSelectView に依頼する。
/// 
/// 本クラスは Windows フォームの型に依存しない。
/// 画面に対する操作は IRecipeSelectView を介して行うため、画面を起動せずにテストできる。
/// 業務ルールと手順の進行は実装せず、表示の形式への変換は Adapter に委譲している。
/// </summary>
public class RecipeSelectPresenter
{
    /// <summary>レシピが選択されていない場合に表示するメッセージ。</summary>
    private const string NotSelectedMessage = "レシピを選択してください。";

    /// <summary>
    /// 利用者が対処できない障害が発生した場合に表示する、定型のメッセージ。
    /// 例外のメッセージは技術的な情報を含むため、画面には表示しない。
    /// </summary>
    private const string UnexpectedErrorMessage =
        "システムで障害が発生しました。管理者に連絡してください。";

    private readonly ISelectAndExecuteRecipeUsecase _usecase;
    private readonly IAdapter<RecipeSummaryResult, RecipeSummaryViewModel> _summaryAdapter;
    private readonly IAdapter<ExecuteRecipeResult, ExecutedRecipeViewModel> _executedAdapter;

    /// <summary>操作の対象とする画面。Form の生成時に SetView で設定される。</summary>
    private IRecipeSelectView? _view;

    /// <summary>
    /// 依存する要素をコンストラクタインジェクションで受け取る。
    /// </summary>
    /// <param name="usecase">ユースケース「レシピを選択して実行する」。</param>
    /// <param name="summaryAdapter">一覧用の Result を ViewModel に変換する Adapter。</param>
    /// <param name="executedAdapter">実行用の Result を ViewModel に変換する Adapter。</param>
    public RecipeSelectPresenter(
        ISelectAndExecuteRecipeUsecase usecase,
        IAdapter<RecipeSummaryResult, RecipeSummaryViewModel> summaryAdapter,
        IAdapter<ExecuteRecipeResult, ExecutedRecipeViewModel> executedAdapter)
    {
        ArgumentNullException.ThrowIfNull(usecase);
        ArgumentNullException.ThrowIfNull(summaryAdapter);
        ArgumentNullException.ThrowIfNull(executedAdapter);

        _usecase = usecase;
        _summaryAdapter = summaryAdapter;
        _executedAdapter = executedAdapter;
    }

    /// <summary>
    /// 操作の対象とする画面を設定する。
    /// Form が、コンストラクタの中で自身を指定して呼び出す。
    /// </summary>
    /// <param name="view">操作の対象とする画面。</param>
    public void SetView(IRecipeSelectView view)
    {
        ArgumentNullException.ThrowIfNull(view);

        _view = view;
    }

    /// <summary>
    /// レシピの一覧を取得し、表示を依頼する。
    /// 画面の表示時に、Form から呼び出される。
    /// </summary>
    public void LoadRecipes()
    {
        var view = GetView();

        try
        {
            // 1. ユースケースを呼び出し、レシピの一覧を取得する。
            var results = _usecase.GetRecipes();

            // 2. 各 Result を ViewModel に変換する。
            var viewModels = new List<RecipeSummaryViewModel>();
            foreach (var result in results)
            {
                viewModels.Add(_summaryAdapter.Convert(result));
            }

            // 3. 一覧の表示を依頼する。
            view.ShowRecipes(viewModels);
        }
        catch (DomainException exception)
        {
            // 業務ルールの違反は、例外のメッセージを表示する。
            view.ShowWarning(exception.Message);
        }
        catch (Exception)
        {
            // 上記以外の例外は、利用者が対処できない障害として、定型のメッセージを表示する。
            view.ShowError(UnexpectedErrorMessage);
        }
    }

    /// <summary>
    /// 選択されたレシピを実行対象として確定し、内容の表示を依頼する。
    /// 「実行」ボタンの操作時に、Form から呼び出される。
    /// </summary>
    public void Execute()
    {
        var view = GetView();

        // 1. 選択されているレシピ ID を取得する。
        //    選択されていない場合は、ユースケースを呼び出さずに通知する。
        var selectedRecipeId = view.SelectedRecipeId;
        if (selectedRecipeId is null)
        {
            view.ShowWarning(NotSelectedMessage);
            return;
        }

        try
        {
            // 2. Command を生成する。
            //    入力値はレシピ ID のみであり、変換を必要としないため、Adapter は用いない。
            var command = new ExecuteRecipeCommand(selectedRecipeId);

            // 3. ユースケースを呼び出し、レシピを実行対象として確定する。
            var result = _usecase.Execute(command);

            // 4. Result を ViewModel に変換する。
            var viewModel = _executedAdapter.Convert(result);

            // 5. 実行対象として確定したレシピの内容の表示を依頼する。
            view.ShowExecutedRecipe(viewModel);
        }
        catch (DomainException exception)
        {
            // 業務ルールの違反は、例外のメッセージを表示する。
            view.ShowWarning(exception.Message);
        }
        catch (RecipeNotFoundException exception)
        {
            // 対象のレシピが存在しない場合は、例外のメッセージを表示する。
            view.ShowWarning(exception.Message);
        }
        catch (Exception)
        {
            // 上記以外の例外は、利用者が対処できない障害として、定型のメッセージを表示する。
            view.ShowError(UnexpectedErrorMessage);
        }
    }

    /// <summary>
    /// 設定されている画面を取得する。
    /// 設定されていない場合はプログラムの誤りであるため、InvalidOperationException をスローする。
    /// </summary>
    private IRecipeSelectView GetView()
    {
        if (_view is null)
        {
            throw new InvalidOperationException("画面が設定されていません。SetView を呼び出してください。");
        }

        return _view;
    }
}