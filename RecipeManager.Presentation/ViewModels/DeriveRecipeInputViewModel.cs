namespace RecipeManager.Presentation.ViewModels;
/// <summary>
/// 派生版作成画面の入力値を保持する ViewModel。
/// 
/// 画面で入力された値を、文字列のまま保持する。
/// 数値への変換は Adapter が行い、業務ルールの検証はドメイン層が行う。
/// </summary>
public sealed class DeriveRecipeInputViewModel
{
    /// <summary>派生元のレシピ ID。</summary>
    public string SourceRecipeId { get; }

    /// <summary>新しいレシピ ID。</summary>
    public string NewRecipeId { get; }

    /// <summary>新しい名称。</summary>
    public string NewName { get; }

    /// <summary>露光量。画面で入力された文字列。</summary>
    public string ExposureDose { get; }

    /// <summary>フォーカス補正値。画面で入力された文字列。</summary>
    public string FocusOffset { get; }

    public DeriveRecipeInputViewModel(
        string sourceRecipeId,
        string newRecipeId,
        string newName,
        string exposureDose,
        string focusOffset)
    {
        ArgumentNullException.ThrowIfNull(sourceRecipeId);
        ArgumentNullException.ThrowIfNull(newRecipeId);
        ArgumentNullException.ThrowIfNull(newName);
        ArgumentNullException.ThrowIfNull(exposureDose);
        ArgumentNullException.ThrowIfNull(focusOffset);

        SourceRecipeId = sourceRecipeId;
        NewRecipeId = newRecipeId;
        NewName = newName;
        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
    }
}