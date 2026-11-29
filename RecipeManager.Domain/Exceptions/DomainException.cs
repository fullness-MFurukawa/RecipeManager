namespace RecipeManager.Domain.Exceptions;
/// <summary>
/// 業務ルールに違反した場合に送出される例外。
/// 値域を超えた露光量の指定や、登録されていないレチクルの参照などがこれに当たる。
/// 利用者の入力に起因するものであり、画面に内容を表示して修正を促すことができる。
/// 一方、NaN が渡されるなど呼び出し側の誤りによるものは、
/// 本例外ではなく ArgumentException として扱う。
/// </summary>
public class DomainException : Exception
{
    /// <summary>違反の内容を示すメッセージを指定して生成する。</summary>
    public DomainException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// 原因となった例外を伴う場合に用いる。
    /// 他の例外を、業務ルールの違反として通知する場合に使用する。
    /// </summary>
    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}