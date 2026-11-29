namespace RecipeManager.Application.Results;
/// <summary>
/// レシピの一覧の 1 件分を表す出力。
/// ユースケース「レシピを選択して実行する」で、レシピの一覧を表示するために用いる。
/// 
/// 一覧の表示に必要な項目のみを定義し、プロパティには組み込み型を用いる。
/// 集約を返さないため、プレゼンテーション層からレシピの状態を変更することはできない。
/// </summary>
public sealed class RecipeSummaryResult
{
    /// <summary>レシピ ID。</summary>
    public string RecipeId { get; }

    /// <summary>レシピの名称。</summary>
    public string Name { get; }

    /// <summary>レシピリビジョン。1 から始まる連番。</summary>
    public int Revision { get; }

    public RecipeSummaryResult(string recipeId, string name, int revision)
    {
        // null はプログラムの誤りであるため、ArgumentNullException で通知する。
        ArgumentNullException.ThrowIfNull(recipeId);
        ArgumentNullException.ThrowIfNull(name);

        RecipeId = recipeId;
        Name = name;
        Revision = revision;
    }
}