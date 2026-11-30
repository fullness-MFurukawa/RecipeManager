using RecipeManager.Presentation.Presenters;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Presentation.Views;

namespace RecipeManager.Presentation.Forms;
/// <summary>
/// レシピ選択画面。
/// IRecipeSelectView を実装し、Presenter から依頼された内容を表示する。
/// 
/// 本クラスは、コントロールへの値の設定と、Presenter のメソッドの呼び出しのみを行う。
/// 判定、表示の形式への変換、ユースケースの呼び出し、例外の捕捉は行わない。
/// </summary>
public partial class RecipeSelectForm : Form, IRecipeSelectView
{
    private readonly RecipeSelectPresenter _presenter;

    /// <summary>
    /// Presenter をコンストラクタインジェクションで受け取り、
    /// 自身を操作の対象の画面として Presenter に設定する。
    /// </summary>
    /// <param name="presenter">レシピ選択画面の Presenter。</param>
    public RecipeSelectForm(RecipeSelectPresenter presenter)
    {
        ArgumentNullException.ThrowIfNull(presenter);

        InitializeComponent();

        _presenter = presenter;
        _presenter.SetView(this);
    }

    // ---- IRecipeSelectView の実装 ----

    /// <summary>
    /// 一覧で選択されている行のレシピ ID を返す。
    /// 選択されていない場合は null を返す。
    /// </summary>
    public string? SelectedRecipeId
    {
        get
        {
            if (recipeGridView.SelectedRows.Count == 0)
            {
                return null;
            }

            return recipeGridView.SelectedRows[0].Cells[0].Value as string;
        }
    }

    /// <summary>
    /// レシピの一覧を表示する。
    /// 表示の後は、行が選択されていない状態とする。
    /// </summary>
    public void ShowRecipes(IReadOnlyList<RecipeSummaryViewModel> recipes)
    {
        recipeGridView.Rows.Clear();
        foreach (var recipe in recipes)
        {
            recipeGridView.Rows.Add(recipe.RecipeId, recipe.Name, recipe.Revision);
        }

        recipeGridView.ClearSelection();
    }

    /// <summary>
    /// 実行対象として確定したレシピの内容を表示する。
    /// ViewModel の値は表示する形式に変換済みであるため、変更せずに設定する。
    /// </summary>
    public void ShowExecutedRecipe(ExecutedRecipeViewModel recipe)
    {
        detailGridView.Rows.Clear();
        detailGridView.Rows.Add("レシピ ID", recipe.RecipeId);
        detailGridView.Rows.Add("名称", recipe.Name);
        detailGridView.Rows.Add("リビジョン", recipe.Revision);
        detailGridView.Rows.Add("レイヤー名", recipe.LayerName);
        detailGridView.Rows.Add("縮小倍率", recipe.Magnification);
        detailGridView.Rows.Add("レチクル ID", recipe.ReticleId);
        detailGridView.Rows.Add("露光量", recipe.ExposureDose);
        detailGridView.Rows.Add("フォーカス補正値", recipe.FocusOffset);
        detailGridView.Rows.Add("ショット数", recipe.ShotCount);
        detailGridView.ClearSelection();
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

    // ---- 操作の委譲 ----

    /// <summary>
    /// 画面の表示時に、レシピの一覧の表示を Presenter に委譲する。
    /// </summary>
    private void RecipeSelectForm_Load(object? sender, EventArgs e)
    {
        _presenter.LoadRecipes();
    }

    /// <summary>
    /// 「実行」ボタンの操作を Presenter に委譲する。
    /// </summary>
    private void ExecuteButton_Click(object? sender, EventArgs e)
    {
        _presenter.Execute();
    }
}
