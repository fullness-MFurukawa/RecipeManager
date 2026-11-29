namespace RecipeManager.Application.Commands;
/// <summary>
/// ユースケース「レシピを選択して実行する」の入力。
/// 実行するレシピを指定する。
/// 
/// プロパティには組み込み型を用い、ドメイン層の型を公開しない。
/// 値オブジェクトへの変換は Adapter が行い、レシピ ID の書式の検証は RecipeId が行う。
/// そのため、本クラスには業務ルールの検証を実装しない。
/// </summary>
public sealed class ExecuteRecipeCommand
{
    /// <summary>
    /// 実行するレシピのレシピ ID。
    /// 生成後に変更できないよう、読み取り専用とする。
    /// </summary>
    public string RecipeId { get; }

    public ExecuteRecipeCommand(string recipeId)
    {
        // null はプログラムの誤りであり、業務ルールの違反ではないため、
        // DomainException ではなく ArgumentNullException で通知する。
        ArgumentNullException.ThrowIfNull(recipeId);

        RecipeId = recipeId;
    }
}