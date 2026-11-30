namespace RecipeManager.Application.Commands;
/// <summary>
/// ユースケース「レシピを編集して派生版を作成する」の入力。
/// 派生元のレシピと、派生版に設定する内容を指定する。
/// 
/// プロパティには組み込み型を用い、ドメイン層の型を公開しない。
/// 値オブジェクトへの変換は Adapter が行い、業務ルールの検証は値オブジェクトが行う。
/// そのため、本クラスには業務ルールの検証を実装しない。
/// </summary>
public sealed class DeriveRecipeCommand
{
    /// <summary>派生元のレシピのレシピ ID。</summary>
    public string SourceRecipeId { get; }

    /// <summary>派生版に付与するレシピ ID。</summary>
    public string NewRecipeId { get; }

    /// <summary>派生版に付与する名称。</summary>
    public string NewName { get; }

    /// <summary>派生版に設定する露光量。</summary>
    public double ExposureDose { get; }

    /// <summary>派生版に設定するフォーカス補正値。</summary>
    public double FocusOffset { get; }

    public DeriveRecipeCommand(
    string sourceRecipeId,
    string newRecipeId,
    string newName,
    double exposureDose,
    double focusOffset)
    {
        // null はプログラムの誤りであり、業務ルールの違反ではないため、
        // DomainException ではなく ArgumentNullException で通知する。
        ArgumentNullException.ThrowIfNull(sourceRecipeId);
        ArgumentNullException.ThrowIfNull(newRecipeId);
        ArgumentNullException.ThrowIfNull(newName);

        SourceRecipeId = sourceRecipeId;
        NewRecipeId = newRecipeId;
        NewName = newName;
        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
    }
}