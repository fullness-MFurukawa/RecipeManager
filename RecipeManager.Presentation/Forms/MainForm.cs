namespace RecipeManager.Presentation.Forms;
/// <summary>
/// メニュー画面。
/// アプリケーションの起動時に表示され、ボタンの操作に応じて各画面を表示する。
/// 
/// 本クラスは、画面を開く処理のみを行い、ユースケースを呼び出さないため、Presenter を持たない。
/// 表示する画面は、IFormFactory を介して取得する。
/// </summary>
public partial class MainForm : Form
{
    private readonly IFormFactory _formFactory;

    /// <summary>
    /// 画面を生成する IFormFactory を、コンストラクタインジェクションで受け取る。
    /// </summary>
    /// <param name="formFactory">画面を生成する IFormFactory。</param>
    public MainForm(IFormFactory formFactory)
    {
        ArgumentNullException.ThrowIfNull(formFactory);

        InitializeComponent();

        _formFactory = formFactory;
    }

    // ---- 画面の表示 ----

    /// <summary>
    /// [レシピの選択と実行] ボタンの操作時に、レシピ選択画面を表示する。
    /// </summary>
    private void SelectRecipeButton_Click(object? sender, EventArgs e)
    {
        // 画面を開くたびに、新しい Form を取得する。
        // using の指定により、画面が閉じられた時点で Form を破棄する。
        using var form = _formFactory.Create<RecipeSelectForm>();
        form.ShowDialog(this);
    }

    /// <summary>
    /// [派生版の作成] ボタンの操作時に、派生版作成画面を表示する。
    /// </summary>
    private void DeriveRecipeButton_Click(object? sender, EventArgs e)
    {
        // 画面を開くたびに、新しい Form を取得する。
        // using の指定により、画面が閉じられた時点で Form を破棄する。
        using var form = _formFactory.Create<RecipeDeriveForm>();
        form.ShowDialog(this);
    }
}