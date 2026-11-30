namespace RecipeManager.Presentation.ViewModels;
/// <summary>
/// 作成した派生版の表示の内容を表す ViewModel。
/// 
/// 画面に表示する形式の文字列を保持する。
/// 表示の形式への変換は Adapter が行い、Form は本クラスの値をコントロールに設定する。
/// </summary>
public sealed class DerivedRecipeViewModel
{
    /// <summary>レシピ ID。</summary>
    public string RecipeId { get; }

    /// <summary>名称。</summary>
    public string Name { get; }

    /// <summary>リビジョン。「v2」の形式。</summary>
    public string Revision { get; }

    /// <summary>露光量。「25.0 mJ/cm²」の形式。</summary>
    public string ExposureDose { get; }

    /// <summary>フォーカス補正値。「0.50 μm」の形式。</summary>
    public string FocusOffset { get; }

    public DerivedRecipeViewModel(
        string recipeId,
        string name,
        string revision,
        string exposureDose,
        string focusOffset)
    {
        ArgumentNullException.ThrowIfNull(recipeId);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(revision);
        ArgumentNullException.ThrowIfNull(exposureDose);
        ArgumentNullException.ThrowIfNull(focusOffset);

        RecipeId = recipeId;
        Name = name;
        Revision = revision;
        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
    }
}