using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Domain.Entities;

/// <summary>
/// レシピ。露光処理の実行に必要な条件一式。
/// 本集約のルートであり、外部からの操作はすべてこのクラスを経由する。
/// 同一性を持つエンティティであるため、値オブジェクトとは異なり
/// 等価性を判断する演算子を定義していない。
/// 2つのレシピが同じものかどうかは、Equals により識別子で判断する。
/// </summary>
public class Recipe : IEquatable<Recipe>
{
    /// <summary>
    /// レシピを識別する値。
    /// 同一性の判断に用いるため、生成後は変更できない。
    /// </summary>
    public RecipeId Id { get; }

    /// <summary>
    /// レシピのリビジョン。
    /// 露光条件が変更されるたびに進む。外部から直接変更することはできない。
    /// </summary>
    public RecipeRevision Revision { get; private set; }

    /// <summary>
    /// レシピの名称。
    /// 一覧から選択する際の手がかりとなる。生成後に変更できる。
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 露光するレイヤーの名称。
    /// どのレイヤーに対するレシピであるかはレシピの性格そのものであるため、
    /// 生成後は変更できない。レイヤーが変わる場合は別のレシピとして作成する。
    /// </summary>
    public LayerName LayerName { get; }

    /// <summary>
    /// 縮小倍率。
    /// 装置の光学系に依存する値であり、レシピの編集で変更する性質のものではないため、
    /// 生成後は変更できない。
    /// </summary>
    public Magnification Magnification { get; }

    /// <summary>
    /// 使用するレチクルの識別子。
    /// レチクルは別の集約であるため、実体ではなく識別子のみを保持する。
    /// レチクルの情報が必要な場合は、識別子をもとに別途取得する。
    /// </summary>
    public ReticleId ReticleId { get; private set; }

    /// <summary>露光量。フォーカス補正値と対で露光条件を構成する。</summary>
    public ExposureDose ExposureDose { get; private set; }

    /// <summary>フォーカス補正値。露光量と対で露光条件を構成する。</summary>
    public FocusOffset FocusOffset { get; private set; }

    /// <summary>ショットの配置。</summary>
    public ShotLayout ShotLayout { get; private set; }

    /// <summary>
    /// レシピを構成するすべての要素を指定して生成する。
    /// 本コンストラクタは成立した状態のレシピのみを生成し、
    /// 新規作成か復元かといった状況による規則の違いはファクトリが担う。
    /// </summary>
    public Recipe(
        RecipeId id,
        RecipeRevision revision,
        string name,
        LayerName layerName,
        Magnification magnification,
        ReticleId reticleId,
        ExposureDose exposureDose,
        FocusOffset focusOffset,
        ShotLayout shotLayout)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(revision);
        ArgumentNullException.ThrowIfNull(layerName);
        ArgumentNullException.ThrowIfNull(magnification);
        ArgumentNullException.ThrowIfNull(reticleId);
        ArgumentNullException.ThrowIfNull(exposureDose);
        ArgumentNullException.ThrowIfNull(focusOffset);
        ArgumentNullException.ThrowIfNull(shotLayout);

        // 名称を持たないレシピは、現場で選択できないため成立しない。
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("レシピの名称を指定してください。");
        }

        Id = id;
        Revision = revision;
        Name = name;
        LayerName = layerName;
        Magnification = magnification;
        ReticleId = reticleId;
        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
        ShotLayout = shotLayout;
    }

    /// <summary>
    /// 露光条件を変更する。
    /// 露光量とフォーカス補正値は一体で意味を持つ条件であるため、まとめて変更する。
    /// 片方のみを変更する手段を設けないことで、中途半端な状態が生じないようにしている。
    /// 変更のたびにリビジョンを進めることで、どの条件で露光したかを追跡できる状態を保つ。
    /// </summary>
    public void ChangeExposureCondition(ExposureDose exposureDose, FocusOffset focusOffset)
    {
        ArgumentNullException.ThrowIfNull(exposureDose);
        ArgumentNullException.ThrowIfNull(focusOffset);

        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
        Revision = Revision.Next();
    }

    /// <summary>
    /// ショットの配置を変更する。
    /// 配置全体を差し替える形とし、個々のショットは追跡しない。
    /// </summary>
    public void ChangeShotLayout(ShotLayout shotLayout)
    {
        ArgumentNullException.ThrowIfNull(shotLayout);

        ShotLayout = shotLayout;
        Revision = Revision.Next();
    }

    /// <summary>
    /// 使用するレチクルを変更する。
    /// 指定された識別子のレチクルが登録されているかは、本集約だけでは判断できない。
    /// その確認はドメインサービスの責務となる。
    /// </summary>
    public void ChangeReticle(ReticleId reticleId)
    {
        ArgumentNullException.ThrowIfNull(reticleId);

        ReticleId = reticleId;
        Revision = Revision.Next();
    }

    /// <summary>
    /// 名称を変更する。
    /// 名称の変更は露光条件の変更ではないため、リビジョンは進めない。
    /// 何を改訂とみなすかという業務上の判断が、ここに表れている。
    /// </summary>
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("レシピの名称を指定してください。");
        }

        Name = name;
    }

    /// <summary>
    /// 同一性は識別子によって決まる。
    /// 条件やリビジョンが異なっていても、識別子が同じであれば同じレシピとして扱う。
    /// 改訂を重ねたレシピと改訂前のレシピは、同じ一つのレシピである。
    /// </summary>
    public bool Equals(Recipe? other)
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
        return Equals(obj as Recipe);
    }

    /// <summary>
    /// 同一性が識別子で決まるため、ハッシュ値も識別子から算出する。
    /// 条件やリビジョンを含めると、変更のたびにハッシュ値が変わってしまう。
    /// </summary>
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public override string ToString()
    {
        return $"{Id} {Name} ({Revision})";
    }
}