using RecipeManager.Presentation.ViewModels;

namespace RecipeManager.Presentation.Views;
/// <summary>
/// 派生版作成画面に対する操作を定義するインターフェイス。
/// Presenter は本インターフェイスを介して画面を操作し、Form を直接参照しない。
/// 
/// 引数と戻り値には組み込み型と ViewModel を用い、Windows フォームの型を公開しない。
/// </summary>
public interface IRecipeDeriveView
{
    /// <summary>
    /// 画面で入力されている値。
    /// </summary>
    DeriveRecipeInputViewModel Input { get; }

    /// <summary>
    /// 作成した派生版の内容を表示する。
    /// </summary>
    /// <param name="recipe">表示する派生版の内容。</param>
    void ShowDerivedRecipe(DerivedRecipeViewModel recipe);

    /// <summary>
    /// 利用者が対処できる内容のメッセージを表示する。
    /// 入力の変更によって解消できる場合に用いる。
    /// </summary>
    /// <param name="message">表示するメッセージ。</param>
    void ShowWarning(string message);

    /// <summary>
    /// 利用者が対処できない障害のメッセージを表示する。
    /// </summary>
    /// <param name="message">表示するメッセージ。</param>
    void ShowError(string message);
}