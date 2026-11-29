using RecipeManager.Domain.Exceptions;

namespace RecipeManager.Domain.ValueObjects;

/// <summary>
/// レイヤー名。レシピがどのレイヤーの露光に用いられるかを表す。
/// 呼称および書式は未確定であるため、本型では空でないことと長さのみを検証する。
/// 書式が判明した場合は、本クラスに検証を追加することで対応できる。
/// 長さの上限は本研修の演習用に定めた架空の値であり、実際の運用とは関係しない。
/// </summary>
public sealed class LayerName : IEquatable<LayerName>
{
    /// <summary>名称の長さの上限。</summary>
    public const int MaximumLength = 32;

    /// <summary>レイヤー名の値。</summary>
    public string Value { get; }

    public LayerName(string value)
    {
        // レイヤーを特定できない名称は成立しない。null および空白のみの文字列を除外する。
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("レイヤー名を指定してください。");
        }

        // 長さの上限を超える名称は受け付けない。
        // 長さの制限は業務上の取り決めであるため、DomainException とする。
        if (value.Length > MaximumLength)
        {
            throw new DomainException(
                $"レイヤー名は {MaximumLength} 文字以内で指定してください。指定された長さ：{value.Length}");
        }

        Value = value;
    }

    /// <summary>
    /// 保持する値が一致すれば等価とする。
    /// 値オブジェクトは同一性を持たないため、値のみで等価性を判定する。
    /// </summary>
    public bool Equals(LayerName? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        // レイヤー名の一致は文化圏に依存しないため、序数による比較を用いる。
        return Value.Equals(other.Value, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as LayerName);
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
    public static bool operator ==(LayerName? left, LayerName? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(LayerName? left, LayerName? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return Value;
    }
}