using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.Repositories;

namespace RecipeManager.Domain.Services;
/// <summary>
/// レシピの整合性を検証する。
/// 本クラスが担うのは、レシピ単体では判定できない次の 2 つの業務ルールである。
/// ・レシピが指定するレチクルが登録されていること
/// ・レシピ ID が既存のレシピと重複していないこと
/// 前者はレチクルの情報を、後者は登録済みのレシピの情報を必要とするため、
/// 集約の外に配置している。
/// 露光量が値域を満たすことのような、レシピ自身で判定できる内容は
/// 値オブジェクトや集約ルートの責務であり、本クラスでは扱わない。
/// 単一の集約では判定できない業務ルールのみを担うクラスであり、
/// 業務ルール全般を配置するクラスではない。
/// </summary>
public class RecipeValidationService
{
    /// <summary>レチクルの取得手段。具体的な取得方法には依存しない。</summary>
    private readonly IReticleRepository _reticleRepository;

    /// <summary>レシピの取得手段。具体的な取得方法には依存しない。</summary>
    private readonly IRecipeRepository _recipeRepository;

    /// <summary>
    /// レチクルとレシピの取得手段を受け取る。
    /// インターフェイスのみに依存することで、
    /// データベースかファイルかといった永続化の手段に依存せずに動作できる。
    /// </summary>
    public RecipeValidationService(
        IReticleRepository reticleRepository,
        IRecipeRepository recipeRepository)
    {
        ArgumentNullException.ThrowIfNull(reticleRepository);
        ArgumentNullException.ThrowIfNull(recipeRepository);

        _reticleRepository = reticleRepository;
        _recipeRepository = recipeRepository;
    }

    /// <summary>
    /// レシピ ID が既存のレシピと重複していないことを確認する。
    /// 同じレシピ ID のレシピが登録済みである場合は、業務ルール違反とする。
    /// </summary>
    private void EnsureRecipeIdIsNotDuplicated(Recipe recipe)
    {
        var registered = _recipeRepository.FindById(recipe.Id);

        // 同じレシピ ID のレシピが見つかった場合は重複である。
        if (registered is not null)
        {
            throw new DomainException(
                $"同じレシピ ID のレシピが既に登録されています。レシピ ID：{recipe.Id}");
        }
    }

    /// <summary>
    /// レシピが指定するレチクルが登録されていることを確認する。
    /// 登録されていない場合は、業務ルール違反とする。
    /// </summary>
    private void EnsureReticleIsRegistered(Recipe recipe)
    {
        var reticle = _reticleRepository.FindById(recipe.ReticleId);

        // レチクルが見つからない場合は、未登録のレチクルが指定されている。
        if (reticle is null)
        {
            throw new DomainException(
                $"指定されたレチクルが登録されていません。レチクル ID：{recipe.ReticleId}");
        }
    }

    /// <summary>
    /// 新たに登録するレシピを検証する。
    /// 新規作成したレシピ、および派生版として作成したレシピの登録前に呼び出す。
    /// レシピ ID の重複と、レチクルの登録の両方を確認する。
    /// 違反がある場合は業務ルール違反として例外を送出する。
    /// 真偽値を返す形にすると呼び出し側が確認を忘れても気づけないため、
    /// 違反を例外として表している。
    /// </summary>
    /// <remarks>
    /// 検証対象のレシピは引数で受け取り、比較対象はリポジトリから取得する。
    /// レシピは呼び出し側が既に保持しているのに対し、
    /// 登録済みのレシピとレチクルは検証のために追加で必要となる情報であるという違いによる。
    /// </remarks>
    public void ValidateForRegistration(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        EnsureRecipeIdIsNotDuplicated(recipe);
        EnsureReticleIsRegistered(recipe);
    }

    /// <summary>
    /// 登録済みのレシピを更新する際に検証する。
    /// 更新対象のレシピは既に登録されているため、レシピ ID の重複は確認しない。
    /// 確認すると、更新対象のレシピ自身が見つかり、常に違反となってしまう。
    /// レチクルは変更されている可能性があるため、登録されていることを確認する。
    /// </summary>
    public void ValidateForUpdate(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        EnsureReticleIsRegistered(recipe);
    }
}
