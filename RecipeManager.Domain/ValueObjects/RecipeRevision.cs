using RecipeManager.Domain.Exceptions;

namespace RecipeManager.Domain.ValueObjects;

/// <summary>
/// レシピのリビジョン。レシピの改訂を識別する。
/// 他の値オブジェクトと異なり IComparable を実装している。
/// リビジョンは改訂の順序を表すため、等価であるかどうかだけでなく、
/// どちらが新しいかという大小関係にも業務上の意味があるためである。
/// 露光量やフォーカス補正値のように値域を持つだけの値オブジェクトには、この実装は不要となる。
/// </summary>
public sealed class RecipeRevision : IEquatable<RecipeRevision>, IComparable<RecipeRevision>
{
    /// <summary>最初のリビジョン。新規作成時および派生時の初期値として用いる。</summary>
    public static RecipeRevision Initial
    {
        get
        {
            return new RecipeRevision(1);
        }
    }

    /// <summary>リビジョンの値。1から始まる連番。</summary>
    public int Value { get; }

    public RecipeRevision(int value)
    {
        // リビジョンは1から始まる連番である。0以下のリビジョンは存在しない。
        if (value < 1)
        {
            throw new DomainException(
                $"レシピリビジョンは 1 以上で指定してください。指定された値：{value}");
        }

        Value = value;
    }

    /// <summary>
    /// 次のリビジョンを返す。
    /// 自身は変更せず、新しい値オブジェクトを生成して返す。
    /// 値オブジェクトは生成後に変化しないため、更新ではなく差し替えとなる。
    /// </summary>
    public RecipeRevision Next()
    {
        return new RecipeRevision(Value + 1);
    }

    /// <summary>
    /// リビジョンの新旧を比較する。
    /// 自身が相手より新しい場合は正の値、古い場合は負の値、同じ場合は 0 を返す。
    /// 派生元より新しいリビジョンであることの確認など、順序を判断する場面で用いる。
    /// </summary>
    public int CompareTo(RecipeRevision? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Value.CompareTo(other.Value);
    }

    /// <summary>
    /// 保持する値が一致すれば等価とする。
    /// 値オブジェクトは同一性を持たないため、値のみで等価性を判定する。
    /// </summary>
    public bool Equals(RecipeRevision? other)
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
        return Equals(obj as RecipeRevision);
    }

    /// <summary>等価性が値で決まるため、ハッシュ値も値から算出する。</summary>
    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    /// <summary>
    /// 値による比較を演算子でも行えるようにする。
    /// 静的メソッドの Equals を用いることで、null が渡された場合も安全に判定できる。
    /// なお、大小関係については CompareTo を直接用いることとし、
    /// 比較演算子は定義していない。
    /// </summary>
    public static bool operator ==(RecipeRevision? left, RecipeRevision? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(RecipeRevision? left, RecipeRevision? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return $"v{Value}";
    }
}