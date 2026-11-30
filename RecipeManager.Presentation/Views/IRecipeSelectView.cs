using RecipeManager.Presentation.ViewModels;

namespace RecipeManager.Presentation.Views;
/// <summary>
/// レシピ選択画面に対する操作を定義するインターフェイス。
/// Presenter は本インターフェイスを介して画面を操作し、Form を直接参照しない。
/// 
/// 引数と戻り値には組み込み型と ViewModel を用い、Windows フォームの型を公開しない。
/// これにより、画面を起動せずに Presenter をテストできる。
/// </summary>
public interface IRecipeSelectView
{
    /// <summary>
    /// 一覧で選択されているレシピのレシピ ID。
    /// 選択されていない場合は null。
    /// </summary>
    string? SelectedRecipeId { get; }

    /// <summary>
    /// レシピの一覧を表示する。
    /// </summary>
    /// <param name="recipes">表示するレシピの一覧。</param>
    void ShowRecipes(IReadOnlyList<RecipeSummaryViewModel> recipes);

    /// <summary>
    /// 実行対象として確定したレシピの内容を表示する。
    /// </summary>
    /// <param name="recipe">表示するレシピの内容。</param>
    void ShowExecutedRecipe(ExecutedRecipeViewModel recipe);

    /// <summary>
    /// 利用者が対処できる内容のメッセージを表示する。
    /// 入力や選択の変更によって解消できる場合に用いる。
    /// </summary>
    /// <param name="message">表示するメッセージ。</param>
    void ShowWarning(string message);

    /// <summary>
    /// 利用者が対処できない障害のメッセージを表示する。
    /// </summary>
    /// <param name="message">表示するメッセージ。</param>
    void ShowError(string message);
}