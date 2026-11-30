using RecipeManager.Presentation.ViewModels;
using RecipeManager.Presentation.Views;

namespace RecipeManager.Tests.Fakes;
/// <summary>
/// IRecipeDeriveView の仮実装（フェイク）。
/// 
/// 画面を表示せず、Presenter から依頼された内容をプロパティに記録する。
/// テストは、記録された内容を確認することで、Presenter の動作を検証する。
/// </summary>
public class FakeRecipeDeriveView : IRecipeDeriveView
{
    /// <summary>
    /// 画面で入力されている値。テストが設定する。
    /// 初期値は、何も入力されていない状態を表す。
    /// </summary>
    public DeriveRecipeInputViewModel Input { get; set; } =
        new DeriveRecipeInputViewModel("", "", "", "", "");

    /// <summary>ShowDerivedRecipe で渡された内容。呼び出されていない場合は null。</summary>
    public DerivedRecipeViewModel? ShownDerivedRecipe { get; private set; }

    /// <summary>ShowWarning で渡されたメッセージ。呼び出されていない場合は null。</summary>
    public string? WarningMessage { get; private set; }

    /// <summary>ShowError で渡されたメッセージ。呼び出されていない場合は null。</summary>
    public string? ErrorMessage { get; private set; }

    public void ShowDerivedRecipe(DerivedRecipeViewModel recipe)
    {
        ShownDerivedRecipe = recipe;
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