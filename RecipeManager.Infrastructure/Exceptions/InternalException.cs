namespace RecipeManager.Infrastructure.Exceptions;
/// <summary>
/// 保存または取得の処理が、技術的な理由で失敗したことを表す例外。
/// データアクセスライブラリの例外や、ファイルの入出力の例外を変換して通知する。
/// 
/// ライブラリが定義する例外の型を、インフラストラクチャ層の外に公開しないために用いる。
/// 業務ルールの違反ではないため、DomainException とは別の型として定義している。
/// </summary>
public class InternalException : Exception
{
    /// <summary>
    /// 失敗した処理の内容を指定して生成する。
    /// 元の例外が存在しない場合に用いる。
    /// </summary>
    /// <param name="message">失敗した処理の内容。</param>
    public InternalException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// 失敗した処理の内容と、元の例外を指定して生成する。
    /// 元の例外は InnerException として保持し、原因の調査に用いる。
    /// </summary>
    /// <param name="message">失敗した処理の内容。</param>
    /// <param name="innerException">変換元の例外。</param>
    public InternalException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}