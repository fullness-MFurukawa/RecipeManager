namespace RecipeManager.Presentation.ViewModels;
/// <summary>
/// 実行対象として確定したレシピの表示の内容を表す ViewModel。
/// 
/// 画面に表示する形式の文字列を保持する。
/// 表示の形式への変換は Adapter が行い、Form は本クラスの値をコントロールに設定する。
/// </summary>
public sealed class ExecutedRecipeViewModel
{
    /// <summary>レシピ ID。</summary>
    public string RecipeId { get; }

    /// <summary>名称。</summary>
    public string Name { get; }

    /// <summary>リビジョン。「v3」の形式。</summary>
    public string Revision { get; }

    /// <summary>レイヤー名。</summary>
    public string LayerName { get; }

    /// <summary>縮小倍率。「1/5」の形式。</summary>
    public string Magnification { get; }

    /// <summary>レチクル ID。</summary>
    public string ReticleId { get; }

    /// <summary>露光量。「20.0 mJ/cm²」の形式。</summary>
    public string ExposureDose { get; }

    /// <summary>フォーカス補正値。「0.50 μm」の形式。</summary>
    public string FocusOffset { get; }

    /// <summary>ショット数。「2 ショット」の形式。</summary>
    public string ShotCount { get; }

    public ExecutedRecipeViewModel(
        string recipeId,
        string name,
        string revision,
        string layerName,
        string magnification,
        string reticleId,
        string exposureDose,
        string focusOffset,
        string shotCount)
    {
        ArgumentNullException.ThrowIfNull(recipeId);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(revision);
        ArgumentNullException.ThrowIfNull(layerName);
        ArgumentNullException.ThrowIfNull(magnification);
        ArgumentNullException.ThrowIfNull(reticleId);
        ArgumentNullException.ThrowIfNull(exposureDose);
        ArgumentNullException.ThrowIfNull(focusOffset);
        ArgumentNullException.ThrowIfNull(shotCount);

        RecipeId = recipeId;
        Name = name;
        Revision = revision;
        LayerName = layerName;
        Magnification = magnification;
        ReticleId = reticleId;
        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
        ShotCount = shotCount;
    }
}
