using System.Text.RegularExpressions;
using RecipeManager.Domain.Exceptions;

namespace RecipeManager.Domain.ValueObjects;
/// <summary>
/// レシピを識別する値。
/// 英大文字3文字とハイフン、数字4桁という書式を持つ。
/// 書式は本研修の演習用に定めた架空のものであり、実際の運用とは関係しない。
/// </summary>
public sealed class RecipeId : IEquatable<RecipeId>
{
    /// <summary>識別子の書式。</summary>
    private static readonly Regex Pattern = new(@"^[A-Z]{3}-\d{4}$", RegexOptions.Compiled);

    /// <summary>識別子の値。</summary>
    public string Value { get; }

    public RecipeId(string value)
    {
        // 識別子は必ず値を持つ。空の識別子は対象を特定できないため成立しない。
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("レシピ ID を指定してください。");
        }

        // 書式に従わない識別子は受け付けない。
        // 文字列をそのまま持ち回ると、どの時点でも書式が保証されない。
        // 生成時に一度だけ検証することで、以降は正しい形式であることを前提にできる。
        if (!Pattern.IsMatch(value))
        {
            throw new DomainException(
                $"レシピ ID の書式が正しくありません。指定された値：{value}");
        }

        Value = value;
    }

    /// <summary>
    /// 保持する値が一致すれば等価とする。
    /// 識別子は値オブジェクトであり、同じ値であれば同じ識別子として扱う。
    /// </summary>
    public bool Equals(RecipeId? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        // 識別子の一致は文化圏に依存しないため、序数による比較を用いる。
        return Value.Equals(other.Value, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as RecipeId);
    }

    /// <summary>
    /// 等価性が値で決まるため、ハッシュ値も値から算出する。
    /// 比較方法と揃えるため、序数による比較を用いる。
    /// </summary>
    public override int GetHashCode()
    {
        return StringComparer.Ordinal.GetHashCode(Value);
    }

    /// <summary>
    /// 値による比較を演算子でも行えるようにする。
    /// 静的メソッドの Equals を用いることで、null が渡された場合も安全に判定できる。
    /// </summary>
    public static bool operator ==(RecipeId? left, RecipeId? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(RecipeId? left, RecipeId? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return Value;
    }
}