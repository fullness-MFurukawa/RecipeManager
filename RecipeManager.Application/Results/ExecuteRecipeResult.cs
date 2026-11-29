namespace RecipeManager.Application.Results;
/// <summary>
/// 実行対象として確定したレシピの内容を表す出力。
/// ユースケース「レシピを選択して実行する」で、確定したレシピの内容を表示するために用いる。
/// 
/// プロパティには組み込み型を用い、ドメイン層の型を公開しない。
/// 集約を返さないため、プレゼンテーション層からレシピの状態を変更することはできない。
/// </summary>
public sealed class ExecuteRecipeResult
{
    /// <summary>レシピ ID。</summary>
    public string RecipeId { get; }

    /// <summary>レシピの名称。</summary>
    public string Name { get; }

    /// <summary>レシピリビジョン。1 から始まる連番。</summary>
    public int Revision { get; }

    /// <summary>レイヤー名。</summary>
    public string LayerName { get; }

    /// <summary>縮小倍率の分母。1/5 であれば 5。</summary>
    public int MagnificationDenominator { get; }

    /// <summary>レチクル ID。</summary>
    public string ReticleId { get; }

    /// <summary>露光量。</summary>
    public double ExposureDose { get; }

    /// <summary>フォーカス補正値。</summary>
    public double FocusOffset { get; }

    /// <summary>ショット数。</summary>
    public int ShotCount { get; }

    public ExecuteRecipeResult(
        string recipeId,
        string name,
        int revision,
        string layerName,
        int magnificationDenominator,
        string reticleId,
        double exposureDose,
        double focusOffset,
        int shotCount)
    {
        // null はプログラムの誤りであるため、ArgumentNullException で通知する。
        ArgumentNullException.ThrowIfNull(recipeId);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(layerName);
        ArgumentNullException.ThrowIfNull(reticleId);

        RecipeId = recipeId;
        Name = name;
        Revision = revision;
        LayerName = layerName;
        MagnificationDenominator = magnificationDenominator;
        ReticleId = reticleId;
        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
        ShotCount = shotCount;
    }
}
