using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Domain.Entities;
/// <summary>
/// レチクル。
/// 回路パターンが描かれた原版。
/// レシピとは独立して登録・管理されるため、別の集約のルートとして設計している。
/// レシピからは識別子のみで参照され、実体が共有されることはない。
/// 同一性を持つエンティティであるため、値オブジェクトとは異なり
/// 等価性を判断する演算子を定義していない。
/// 2つのレチクルが同じものかどうかは、Equals により識別子で判断する。
/// </summary>
public class Reticle : IEquatable<Reticle>
{
    /// <summary>
    /// レチクルを識別する値。
    /// 同一性の判断に用いるため、生成後は変更できない。
    /// </summary>
    public ReticleId Id { get; }

    /// <summary>
    /// レチクルの名称。
    /// 識別子と異なり、生成後に変更できる。
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 識別子と名称を指定して生成する。
    /// 名称は生成時から必須であり、名称を持たない状態のレチクルは存在しない。
    /// </summary>
    public Reticle(ReticleId id, string name)
    {
        ArgumentNullException.ThrowIfNull(id);

        // 名称を持たないレチクルは、現場で識別できないため成立しない。
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("レチクルの名称を指定してください。");
        }

        Id = id;
        Name = name;
    }

    /// <summary>
    /// 名称を変更する。
    /// 名称が変わっても同じレチクルであり続けるため、新しい実体を作るのではなく
    /// 自身の状態を変更する。この点が値オブジェクトとの違いとなる。
    /// </summary>
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("レチクルの名称を指定してください。");
        }

        Name = name;
    }

    /// <summary>
    /// 同一性は識別子によって決まる。
    /// 名称が異なっていても、識別子が同じであれば同じレチクルとして扱う。
    /// 値がすべて一致したときに等価となる値オブジェクトとは、ここが根本的に異なる。
    /// </summary>
    public bool Equals(Reticle? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Id.Equals(other.Id);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Reticle);
    }

    /// <summary>
    /// 同一性が識別子で決まるため、ハッシュ値も識別子から算出する。
    /// 名称を含めると、名称の変更によってハッシュ値が変わってしまう。
    /// </summary>
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public override string ToString()
    {
        return $"{Id} {Name}";
    }
}
