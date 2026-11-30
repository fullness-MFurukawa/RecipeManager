using RecipeManager.Presentation.ViewModels;
using RecipeManager.Presentation.Views;

namespace RecipeManager.Tests.Fakes;
/// <summary>
/// IRecipeSelectView の仮実装（フェイク）。
/// 画面を表示せず、Presenter から依頼された表示の内容とメッセージを記録する。
/// 
/// テストでは、入力値を SelectedRecipeId に設定し、
/// 記録された内容を検証することで、画面を起動せずに Presenter の動作を確認する。
/// </summary>
public class FakeRecipeSelectView : IRecipeSelectView
{
    /// <summary>一覧で選択されているレシピ ID。テストで設定する。</summary>
    public string? SelectedRecipeId { get; set; }

    /// <summary>表示を依頼されたレシピの一覧。依頼されていない場合は null。</summary>
    public IReadOnlyList<RecipeSummaryViewModel>? ShownRecipes { get; private set; }

    /// <summary>表示を依頼された、実行対象のレシピの内容。依頼されていない場合は null。</summary>
    public ExecutedRecipeViewModel? ShownExecutedRecipe { get; private set; }

    /// <summary>ShowWarning で依頼されたメッセージ。依頼されていない場合は null。</summary>
    public string? WarningMessage { get; private set; }

    /// <summary>ShowError で依頼されたメッセージ。依頼されていない場合は null。</summary>
    public string? ErrorMessage { get; private set; }

    public void ShowRecipes(IReadOnlyList<RecipeSummaryViewModel> recipes)
    {
        ShownRecipes = recipes;
    }

    public void ShowExecutedRecipe(ExecutedRecipeViewModel recipe)
    {
        ShownExecutedRecipe = recipe;
    }

    public void ShowWarning(string message)
    {
        WarningMessage = message;
    }

    public void ShowError(string message)
    {
        ErrorMessage = message;
    }
}