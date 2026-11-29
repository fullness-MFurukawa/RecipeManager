namespace RecipeManager.Application.Exceptions;
/// <summary>
/// 指定されたレシピが存在しないことを表す例外。
/// ユースケースの手順を継続できない状況を、プレゼンテーション層に通知する。
/// 
/// 業務ルールの違反ではないため、DomainException とは別の型として定義している。
/// プレゼンテーション層は、例外の型によって利用者への通知の内容を切り替える。
/// </summary>
public class RecipeNotFoundException : Exception
{
    /// <summary>
    /// 存在しなかったレシピのレシピ ID。
    /// 原因を特定できるよう、指定された値を保持する。
    /// </summary>
    public string RecipeId { get; }

    public RecipeNotFoundException(string recipeId)
        : base($"指定されたレシピが存在しません。レシピ ID：{recipeId}")
    {
        RecipeId = recipeId;
    }
}