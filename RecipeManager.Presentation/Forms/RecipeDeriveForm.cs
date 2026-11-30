using RecipeManager.Presentation.Presenters;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Presentation.Views;

namespace RecipeManager.Presentation.Forms;
/// <summary>
/// 派生版作成画面。
/// IRecipeDeriveView を実装し、Presenter から依頼された内容を表示する。
/// 
/// 本クラスは、コントロールの値の取得と設定、および Presenter のメソッドの呼び出しのみを行う。
/// 入力値の数値への変換、表示の形式への変換、ユースケースの呼び出し、例外の捕捉は行わない。
/// </summary>
public partial class RecipeDeriveForm : Form, IRecipeDeriveView
{
    private readonly RecipeDerivePresenter _presenter;

    /// <summary>
    /// Presenter をコンストラクタインジェクションで受け取り、
    /// 自身を操作の対象の画面として Presenter に設定する。
    /// </summary>
    /// <param name="presenter">派生版作成画面の Presenter。</param>
    public RecipeDeriveForm(RecipeDerivePresenter presenter)
    {
        ArgumentNullException.ThrowIfNull(presenter);

        InitializeComponent();

        _presenter = presenter;
        _presenter.SetView(this);
    }


    // ---- IRecipeDeriveView の実装 ----

    /// <summary>
    /// 画面で入力されている値を返す。
    /// テキストボックスの値は、変更せずに ViewModel に設定する。
    /// </summary>
    public DeriveRecipeInputViewModel Input
    {
        get
        {
            return new DeriveRecipeInputViewModel(
                sourceRecipeIdTextBox.Text,
                newRecipeIdTextBox.Text,
                newNameTextBox.Text,
                exposureDoseTextBox.Text,
                focusOffsetTextBox.Text);
        }
    }


    /// <summary>
    /// 作成した派生版の内容を表示する。
    /// ViewModel の値は表示する形式に変換済みであるため、変更せずに設定する。
    /// </summary>
    public void ShowDerivedRecipe(DerivedRecipeViewModel recipe)
    {
        resultGridView.Rows.Clear();
        resultGridView.Rows.Add("レシピ ID", recipe.RecipeId);
        resultGridView.Rows.Add("名称", recipe.Name);
        resultGridView.Rows.Add("リビジョン", recipe.Revision);
        resultGridView.Rows.Add("露光量", recipe.ExposureDose);
        resultGridView.Rows.Add("フォーカス補正値", recipe.FocusOffset);
        resultGridView.ClearSelection();
    }


    // ---- 操作の委譲 ----

    /// <summary>
    /// 「作成」ボタンの操作を Presenter に委譲する。
    /// </summary>
    private void DeriveButton_Click(object? sender, EventArgs e)
    {
        _presenter.Derive();
    }



    /// <summary>
    /// 利用者が対処できる内容のメッセージを表示する。
    /// </summary>
    public void ShowWarning(string message)
    {
        MessageBox.Show(this, message, "確認", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>
    /// 利用者が対処できない障害のメッセージを表示する。
    /// </summary>
    public void ShowError(string message)
    {
        MessageBox.Show(this, message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}