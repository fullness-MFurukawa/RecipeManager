using RecipeManager.Domain.Exceptions;

namespace RecipeManager.Domain.ValueObjects;

/// <summary>
/// 露光量。
/// 単位は mJ/cm²。
/// 値域は本研修の演習用に定めた架空の値であり、実際の装置仕様とは関係しない。
/// </summary>
public sealed class ExposureDose : IEquatable<ExposureDose>
{
    /// <summary>設定可能な下限値。</summary>
    public const double Minimum = 1.0;

    /// <summary>設定可能な上限値。</summary>
    public const double Maximum = 100.0;

    /// <summary>露光量の値。単位は mJ/cm²。</summary>
    public double Value { get; }

    public ExposureDose(double value)
    {
        // NaN と無限大を除外する。
        // NaN は比較の結果が常に false となるため、下の値域の検査では検出できない。
        // いずれも業務ルール以前の誤りであるため、ArgumentException とする。
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new ArgumentException("露光量に数値以外は指定できません。", nameof(value));
        }

        // 値域を満たさない場合は生成を許可しない。
        // この判定をコンストラクタに置くことで、不正な露光量が存在しないことを保証する。
        // 値域は業務上の取り決めであるため、DomainException とする。
        if (value < Minimum || value > Maximum)
        {
            throw new DomainException(
                $"露光量は {Minimum} 以上 {Maximum} 以下で指定してください。指定された値：{value}");
        }

        Value = value;
    }

    /// <summary>
    /// 保持する値が一致すれば等価とする。
    /// 値オブジェクトは同一性を持たないため、値のみで等価性を判定する。
    /// </summary>
    public bool Equals(ExposureDose? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Value.Equals(other.Value);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as ExposureDose);
    }

    /// <summary>等価性が値で決まるため、ハッシュ値も値から算出する。</summary>
    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    /// <summary>
    /// 値による比較を演算子でも行えるようにする。
    /// 静的メソッドの Equals を用いることで、null が渡された場合も安全に判定できる。
    /// </summary>
    public static bool operator ==(ExposureDose? left, ExposureDose? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(ExposureDose? left, ExposureDose? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return $"{Value} mJ/cm²";
    }
}