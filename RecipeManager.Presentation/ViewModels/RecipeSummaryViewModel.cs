namespace RecipeManager.Presentation.ViewModels;
/// <summary>
/// レシピの一覧の 1 件分の表示の内容を表す ViewModel。
/// 
/// 画面に表示する形式の文字列を保持する。
/// 表示の形式への変換は Adapter が行い、Form は本クラスの値をコントロールに設定する。
/// </summary>
public sealed class RecipeSummaryViewModel
{
    /// <summary>レシピ ID。</summary>
    public string RecipeId { get; }

    /// <summary>名称。</summary>
    public string Name { get; }

    /// <summary>リビジョン。「v3」の形式。</summary>
    public string Revision { get; }

    public RecipeSummaryViewModel(string recipeId, string name, string revision)
    {
        ArgumentNullException.ThrowIfNull(recipeId);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(revision);

        RecipeId = recipeId;
        Name = name;
        Revision = revision;
    }
}