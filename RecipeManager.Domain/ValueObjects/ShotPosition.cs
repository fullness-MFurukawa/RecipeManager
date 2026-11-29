using RecipeManager.Domain.Exceptions;

namespace RecipeManager.Domain.ValueObjects;
/// <summary>
/// ショット座標。
/// ウェハ上のショットの位置を表す。
/// 単位は mm。
/// 値域は本研修の演習用に定めた架空の値であり、実際の装置仕様とは関係しない。
/// </summary>
public sealed class ShotPosition : IEquatable<ShotPosition>
{
    /// <summary>座標の絶対値の上限。X・Y に共通で適用される。</summary>
    public const double Limit = 150.0;

    /// <summary>ウェハ中心を原点とした X 方向の位置。単位は mm。</summary>
    public double X { get; }

    /// <summary>ウェハ中心を原点とした Y 方向の位置。単位は mm。</summary>
    public double Y { get; }

    public ShotPosition(double x, double y)
    {
        // NaN と無限大を除外する。
        // NaN は比較の結果が常に false となるため、下の値域の検査では検出できない。
        // いずれも業務ルール以前の誤りであるため、ArgumentException とする。
        if (double.IsNaN(x) || double.IsInfinity(x))
        {
            throw new ArgumentException("X 座標に数値以外は指定できません。", nameof(x));
        }

        if (double.IsNaN(y) || double.IsInfinity(y))
        {
            throw new ArgumentException("Y 座標に数値以外は指定できません。", nameof(y));
        }

        // ウェハの範囲を超える座標は指定できない。
        // X と Y を個別に検証するのではなく、座標として一体で判定する。
        // 値域は業務上の取り決めであるため、DomainException とする。
        if (Math.Abs(x) > Limit || Math.Abs(y) > Limit)
        {
            throw new DomainException(
                $"ショット座標は X・Y ともに ±{Limit} の範囲で指定してください。" +
                $"指定された値：({x}, {y})");
        }

        X = x;
        Y = y;
    }

    /// <summary>
    /// X と Y の両方が一致すれば等価とする。
    /// 座標は2つの値が対で1つの意味を持つため、いずれか一方のみの一致では等価とならない。
    /// </summary>
    public bool Equals(ShotPosition? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return X.Equals(other.X) && Y.Equals(other.Y);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as ShotPosition);
    }

    /// <summary>
    /// 等価性が X と Y の両方で決まるため、ハッシュ値も両方から算出する。
    /// 等価な座標が同じハッシュ値を持つよう、Equals と同じ要素を用いる。
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    /// <summary>
    /// 値による比較を演算子でも行えるようにする。
    /// 静的メソッドの Equals を用いることで、null が渡された場合も安全に判定できる。
    /// </summary>
    public static bool operator ==(ShotPosition? left, ShotPosition? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(ShotPosition? left, ShotPosition? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return $"({X}, {Y}) mm";
    }
}