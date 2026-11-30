using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Application.Adapters;
/// <summary>
/// DeriveRecipeCommand を変換した後の値を保持する型。
/// Command の各項目を値オブジェクトに変換した結果を、Interactor に渡すために用いる。
/// 
/// 本クラスが保持する値オブジェクトは、生成の時点で業務ルールを満たしている。
/// ドメイン層の型を保持するため、アプリケーション層の内部でのみ用い、
/// プレゼンテーション層には公開しない。
/// </summary>
public sealed class DeriveRecipeParameter
{
    /// <summary>派生元のレシピのレシピ ID。</summary>
    public RecipeId SourceRecipeId { get; }

    /// <summary>派生版に付与するレシピ ID。</summary>
    public RecipeId NewRecipeId { get; }

    /// <summary>派生版に付与する名称。</summary>
    public string NewName { get; }

    /// <summary>派生版に設定する露光量。</summary>
    public ExposureDose ExposureDose { get; }

    /// <summary>派生版に設定するフォーカス補正値。</summary>
    public FocusOffset FocusOffset { get; }

    public DeriveRecipeParameter(
        RecipeId sourceRecipeId,
        RecipeId newRecipeId,
        string newName,
        ExposureDose exposureDose,
        FocusOffset focusOffset)
    {
        ArgumentNullException.ThrowIfNull(sourceRecipeId);
        ArgumentNullException.ThrowIfNull(newRecipeId);
        ArgumentNullException.ThrowIfNull(newName);
        ArgumentNullException.ThrowIfNull(exposureDose);
        ArgumentNullException.ThrowIfNull(focusOffset);

        SourceRecipeId = sourceRecipeId;
        NewRecipeId = newRecipeId;
        NewName = newName;
        ExposureDose = exposureDose;
        FocusOffset = focusOffset;
    }
}