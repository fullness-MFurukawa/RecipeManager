namespace RecipeManager.Application.Results;
/// <summary>
/// ユースケース「レシピを編集して派生版を作成する」の出力。
/// 作成した派生版の内容を表す。
/// 
/// プロパティには組み込み型を用い、ドメイン層の型を公開しない。
/// 集約を返さないため、プレゼンテーション層からレシピの状態を変更することはできない。
/// </summary>
public sealed class DeriveRecipeResult
{
    /// <summary>派生版のレシピ ID。</summary>
    public string RecipeId { get; }

    /// <summary>派生版の名称。</summary>
    public string Name { get; }

    /// <summary>派生版のレシピリビジョン。</summary>
    public int Revision { get; }

    /// <summary>派生版の露光量。</summary>
    public double ExposureDose { get; }

    /// <summary>派生版のフォーカス補正値。</summary>
    public double FocusOffset { get; }

    public DeriveRecipeResult(
        string recipeId,
        string name,
        int revision,
        double exposureDose,
        double focusOffset)
    {
        // null はプログラムの誤りであるため、ArgumentNullException で通知する。
        ArgumentNullException.ThrowIfNull(recipeId);
        ArgumentNullException.ThrowIfNull(name);

        RecipeId = recipeId;
        Name = name;
        Revision = revision;
        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
    }
}