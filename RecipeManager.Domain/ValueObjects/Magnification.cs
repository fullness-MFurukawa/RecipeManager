using RecipeManager.Domain.Exceptions;

namespace RecipeManager.Domain.ValueObjects;
/// <summary>
/// 縮小倍率。
/// レチクル上のパターンをウェハ上に転写する際の縮小の度合い。
/// 1/4 や 1/5 のように分母で表現されるため、本型では分母の値を保持する。
/// 比率そのものを数値で保持すると、0.2 と 5.0 のどちらを指すかが曖昧になるため、
/// 分母を保持することで解釈を一意に定めている。
/// 値域は本研修の演習用に定めた架空の値であり、実際の装置仕様とは関係しない。
/// </summary>
public sealed class Magnification : IEquatable<Magnification>
{
    /// <summary>分母の下限値。</summary>
    public const int Minimum = 1;

    /// <summary>分母の上限値。</summary>
    public const int Maximum = 10;

    /// <summary>縮小倍率の分母。1/5 であれば 5 を保持する。</summary>
    public int Denominator { get; }

    public Magnification(int denominator)
    {
        // 値域を満たさない場合は生成を許可しない。
        // 分母であるため 0 以下は成立せず、装置が取りうる範囲にも上限がある。
        // 値域は業務上の取り決めであるため、DomainException とする。
        if (denominator < Minimum || denominator > Maximum)
        {
            throw new DomainException(
                $"縮小倍率の分母は {Minimum} 以上 {Maximum} 以下で指定してください。" +
                $"指定された値：{denominator}");
        }

        Denominator = denominator;
    }

    /// <summary>
    /// 縮小倍率を比率として返す。
    /// 計算に用いる場合のために用意しているが、保持する値はあくまで分母である。
    /// </summary>
    public double Ratio
    {
        get
        {
            return 1.0 / Denominator;
        }
    }

    /// <summary>
    /// 保持する分母が一致すれば等価とする。
    /// 値オブジェクトは同一性を持たないため、値のみで等価性を判定する。
    /// </summary>
    public bool Equals(Magnification? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Denominator.Equals(other.Denominator);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Magnification);
    }

    /// <summary>等価性が分母で決まるため、ハッシュ値も分母から算出する。</summary>
    public override int GetHashCode()
    {
        return Denominator.GetHashCode();
    }

    /// <summary>
    /// 値による比較を演算子でも行えるようにする。
    /// 静的メソッドの Equals を用いることで、null が渡された場合も安全に判定できる。
    /// </summary>
    public static bool operator ==(Magnification? left, Magnification? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(Magnification? left, Magnification? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return $"1/{Denominator}";
    }
}