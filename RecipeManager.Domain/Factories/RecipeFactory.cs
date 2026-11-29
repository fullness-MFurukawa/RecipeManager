using RecipeManager.Domain.Entities;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Domain.Factories;
/// <summary>
/// レシピの生成を担う。IRecipeFactory の実装。
/// 生成には新規作成・派生・復元という3つの状況があり、それぞれ適用される規則が異なる。
/// 新規作成と派生ではリビジョンが初版から始まるのに対し、
/// 復元では保存されていたリビジョンをそのまま用いる。
/// 呼び出し側は状況に応じたメソッドを選択すればよく、どの規則を適用するかを意識する必要がない。
/// 生成の規則を本クラスに集約することで、規則が呼び出し側に分散することを防いでいる。
/// コンストラクタを直接呼び出すと、どの状況の生成であるかが表れず、
/// リビジョンの扱いを呼び出し側が判断することになる。
/// 
/// 生成の規則は業務ルールであるため、実装クラスもドメイン層に配置している。
/// </summary>
public class RecipeFactory : IRecipeFactory
{
    /// <summary>
    /// 新しいレシピを作成する。
    /// リビジョンを引数に取らないことで、新規作成されたレシピが必ず初版から始まることを保証する。
    /// </summary>
    public Recipe Create(
        RecipeId id,
        string name,
        LayerName layerName,
        Magnification magnification,
        ReticleId reticleId,
        ExposureDose exposureDose,
        FocusOffset focusOffset,
        ShotLayout shotLayout)
    {
        return new Recipe(
            id,
            RecipeRevision.Initial,
            name,
            layerName,
            magnification,
            reticleId,
            exposureDose,
            focusOffset,
            shotLayout);
    }

    /// <summary>
    /// 既存のレシピから派生版を作成する。
    /// 派生版は元のレシピの条件を引き継ぐが、別の識別子を持つ独立したレシピであり、
    /// リビジョンは初版から始まる。元のレシピの改訂ではないため、元のレシピは変更しない。
    /// レイヤー名と縮小倍率も引き継ぐ。これらはレシピの性格を定めるものであり、
    /// 異なるレイヤーや倍率のレシピが必要な場合は、派生ではなく新規作成となる。
    /// </summary>
    /// <param name="source">条件の引き継ぎ元となるレシピ。本メソッドでは変更しない。</param>
    /// <param name="newId">派生版に与える識別子。元のレシピとは異なるものを指定する。</param>
    /// <param name="newName">派生版に与える名称。</param>
    public Recipe Derive(Recipe source, RecipeId newId, string newName)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new Recipe(
            newId,
            RecipeRevision.Initial,
            newName,
            source.LayerName,
            source.Magnification,
            source.ReticleId,
            source.ExposureDose,
            source.FocusOffset,
            source.ShotLayout);
    }

    /// <summary>
    /// 保存済みのデータからレシピを復元する。
    /// リビジョンを引数に取る点が Create との違いとなる。
    /// 復元は既に成立していたレシピを組み立て直す操作であるため、
    /// 新規作成時の規則を適用すると、保存されていたリビジョンが失われてしまう。
    /// なお、復元においても不変条件の検証は行われる。
    /// 保存済みのデータが常に正しいとは限らないためである。
    /// </summary>
    public Recipe Restore(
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
        return new Recipe(
            id,
            revision,
            name,
            layerName,
            magnification,
            reticleId,
            exposureDose,
            focusOffset,
            shotLayout);
    }
}
