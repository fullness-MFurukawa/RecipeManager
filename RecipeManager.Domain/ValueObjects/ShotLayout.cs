using System.Collections.ObjectModel;
using RecipeManager.Domain.Exceptions;

namespace RecipeManager.Domain.ValueObjects;
/// <summary>
/// ショットレイアウト。
/// ウェハ上のショットの配置を表す。
/// 配置可能なショット数の上限は、本研修の演習用に定めた架空の値であり、
/// 実際の装置仕様とは関係しない。
/// </summary>
public sealed class ShotLayout : IEquatable<ShotLayout>
{
    /// <summary>配置可能なショットの最大数。</summary>
    public const int MaximumCount = 100;

    /// <summary>
    /// 保持するショットの座標。
    /// 生成時に受け取った内容をそのまま保持し、以降は変更しない。
    /// </summary>
    private readonly List<ShotPosition> _positions;

    public ShotLayout(IEnumerable<ShotPosition> positions)
    {
        ArgumentNullException.ThrowIfNull(positions);

        var items = positions.ToList();

        // ショットが1つもないレイアウトは、露光するものがないため成立しない。
        if (items.Count == 0)
        {
            throw new DomainException("ショットレイアウトには少なくとも1つのショットが必要です。");
        }

        // 配置可能な上限を超えるレイアウトは受け付けない。
        if (items.Count > MaximumCount)
        {
            throw new DomainException(
                $"ショットは最大 {MaximumCount} 個までです。指定された個数：{items.Count}");
        }

        // 同一座標に重ねて露光することはできないため、重複を許可しない。
        // 重複の判定は ShotPosition が値として比較できることに依存している。
        if (items.Distinct().Count() != items.Count)
        {
            throw new DomainException("ショット座標が重複しています。");
        }

        _positions = items;
    }

    /// <summary>
    /// 配置されているショットの座標。
    /// 読み取り専用のコレクションとして返すことで、生成後に内容が変わらないことを保証する。
    /// </summary>
    public IReadOnlyList<ShotPosition> Positions
    {
        get
        {
            return new ReadOnlyCollection<ShotPosition>(_positions);
        }
    }

    /// <summary>配置されているショットの数。</summary>
    public int Count
    {
        get
        {
            return _positions.Count;
        }
    }

    /// <summary>
    /// 保持する座標がすべて一致すれば等価とする。
    /// 値オブジェクトは同一性を持たないため、保持する内容のみで等価性を判定する。
    /// </summary>
    public bool Equals(ShotLayout? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        // 露光の順序に意味があるため、順序も含めて一致を判定する。
        return _positions.SequenceEqual(other._positions);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as ShotLayout);
    }

    /// <summary>
    /// 等価性が保持する座標で決まるため、ハッシュ値もすべての座標から算出する。
    /// 等価なレイアウトが同じハッシュ値を持つよう、Equals と同じ要素を同じ順序で用いる。
    /// </summary>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var position in _positions)
        {
            hash.Add(position);
        }

        return hash.ToHashCode();
    }

    /// <summary>
    /// 値による比較を演算子でも行えるようにする。
    /// 静的メソッドの Equals を用いることで、null が渡された場合も安全に判定できる。
    /// </summary>
    public static bool operator ==(ShotLayout? left, ShotLayout? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(ShotLayout? left, ShotLayout? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return $"{Count} ショット";
    }
}