namespace RecipeManager.Shared.Adapters;
/// <summary>
/// 異なる層の型を変換する Adapter の共通インターフェイス。
/// 各層の Adapter は、変換元と変換後の型を指定して本インターフェイスを実装する。
/// 
/// 特定の層の型に依存しないため、すべての層から参照できる Shared プロジェクトに配置している。
/// 実装クラスは、変換の対象となる型が属する層に配置する。
/// </summary>
/// <typeparam name="TSource">変換元の型。</typeparam>
/// <typeparam name="TTarget">変換後の型。</typeparam>
public interface IAdapter<TSource, TTarget>
{
    /// <summary>
    /// 変換元の値を、変換後の型に変換する。
    /// </summary>
    /// <param name="source">変換元の値。</param>
    /// <returns>変換後の値。</returns>
    TTarget Convert(TSource source);
}
