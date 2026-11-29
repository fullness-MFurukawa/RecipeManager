using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Exceptions;
using RecipeManager.Domain.Services;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Tests.Fakes;

namespace RecipeManager.Tests.Domain.Services;
/// <summary>
/// RecipeValidationService（レシピ整合性確認サービス）のテスト。
/// レシピが指定するレチクルの登録有無、およびレシピ ID の重複の有無によって、
/// 確認の結果が変わることを検証する。
/// レチクルとレシピの取得にはフェイク実装を用いており、
/// データベースやファイルを用意しなくても検証できることを示している。
/// インターフェイスをドメイン層に配置したことで、
/// インフラストラクチャ層が未実装の段階でも検証が成立している。
/// 
/// テストメソッド名は「対象_条件_期待する結果」の形式で英語で付け、
/// 検証する内容は [TestMethod] の DisplayName に日本語で記述する。
/// </summary>
[TestClass]
public class RecipeValidationServiceTests
{
    /// <summary>
    /// 検証対象のレシピを生成する。
    /// 指定された識別子のレシピとレチクルを用いる以外は、既定の条件とする。
    /// </summary>
    private static Recipe CreateRecipe(RecipeId recipeId, ReticleId reticleId)
    {
        return new Recipe(
            recipeId,
            RecipeRevision.Initial,
            "レイヤーA 標準条件",
            new LayerName("レイヤーA"),
            new Magnification(5),
            reticleId,
            new ExposureDose(20.0),
            new FocusOffset(0.0),
            new ShotLayout(new[] { new ShotPosition(0.0, 0.0) }));
    }

    /// <summary>
    /// 検証対象のレシピを生成する。
    /// レシピの識別子は「ABC-0001」とし、指定された識別子のレチクルを用いる。
    /// </summary>
    private static Recipe CreateRecipe(ReticleId reticleId)
    {
        return CreateRecipe(new RecipeId("ABC-0001"), reticleId);
    }

    // ---- 登録時の確認（ValidateForRegistration） ----

    /// <summary>
    /// 指定されたレチクルが登録されており、レシピ ID が重複していない場合、
    /// 確認が通ることを確認する。
    /// 確認が通ることは例外が送出されないことで示されるため、
    /// 呼び出した後に到達できたこと自体を検証結果とする。
    /// </summary>
    [TestMethod("登録時_レチクルが登録済みでレシピIDが重複していなければ確認を通過する")]
    public void ValidateForRegistration_RegisteredReticleAndUniqueId_Passes()
    {
        var reticleRepository = new FakeReticleRepository();
        reticleRepository.Add(new Reticle(new ReticleId("RT00001"), "レイヤーA用"));
        var recipeRepository = new FakeRecipeRepository();

        var service = new RecipeValidationService(reticleRepository, recipeRepository);
        var recipe = CreateRecipe(new ReticleId("RT00001"));

        service.ValidateForRegistration(recipe);

        Assert.IsTrue(true);
    }

    /// <summary>
    /// 指定されたレチクルが登録されていない場合、業務ルール違反として
    /// 例外が送出されることを確認する。
    /// </summary>
    [TestMethod("登録時_登録されていないレチクルでは確認を通過しない")]
    public void ValidateForRegistration_UnregisteredReticle_ThrowsDomainException()
    {
        var reticleRepository = new FakeReticleRepository();
        var recipeRepository = new FakeRecipeRepository();

        var service = new RecipeValidationService(reticleRepository, recipeRepository);
        var recipe = CreateRecipe(new ReticleId("RT00001"));

        Assert.ThrowsException<DomainException>(() => service.ValidateForRegistration(recipe));
    }

    /// <summary>
    /// 別のレチクルが登録されていても、レシピが指定するものがなければ
    /// 確認を通過しないことを確認する。
    /// 識別子による照合が行われていることの確認となる。
    /// </summary>
    [TestMethod("登録時_別のレチクルが登録されていても確認を通過しない")]
    public void ValidateForRegistration_OnlyOtherReticleRegistered_ThrowsDomainException()
    {
        var reticleRepository = new FakeReticleRepository();
        reticleRepository.Add(new Reticle(new ReticleId("RT00002"), "レイヤーB用"));
        var recipeRepository = new FakeRecipeRepository();

        var service = new RecipeValidationService(reticleRepository, recipeRepository);
        var recipe = CreateRecipe(new ReticleId("RT00001"));

        Assert.ThrowsException<DomainException>(() => service.ValidateForRegistration(recipe));
    }

    /// <summary>
    /// 例外のメッセージに、登録されていなかったレチクルの識別子が含まれることを確認する。
    /// 利用者が原因を特定できる情報を含める必要があるため。
    /// </summary>
    [TestMethod("登録時_例外には対象のレチクル識別子が含まれる")]
    public void ValidateForRegistration_UnregisteredReticle_MessageContainsReticleId()
    {
        var reticleRepository = new FakeReticleRepository();
        var recipeRepository = new FakeRecipeRepository();

        var service = new RecipeValidationService(reticleRepository, recipeRepository);
        var recipe = CreateRecipe(new ReticleId("RT00001"));

        var exception = Assert.ThrowsException<DomainException>(
            () => service.ValidateForRegistration(recipe));

        StringAssert.Contains(exception.Message, "RT00001");
    }

    /// <summary>
    /// 同じレシピ ID のレシピが登録済みである場合、業務ルール違反として
    /// 例外が送出されることを確認する。
    /// レチクルは登録済みとし、違反の原因がレシピ ID の重複のみとなる状態で検証する。
    /// </summary>
    [TestMethod("登録時_同じレシピIDのレシピが登録済みであれば確認を通過しない")]
    public void ValidateForRegistration_DuplicatedRecipeId_ThrowsDomainException()
    {
        var reticleRepository = new FakeReticleRepository();
        reticleRepository.Add(new Reticle(new ReticleId("RT00001"), "レイヤーA用"));
        var recipeRepository = new FakeRecipeRepository();
        recipeRepository.Save(CreateRecipe(new ReticleId("RT00001")));

        var service = new RecipeValidationService(reticleRepository, recipeRepository);
        var recipe = CreateRecipe(new ReticleId("RT00001"));

        Assert.ThrowsException<DomainException>(() => service.ValidateForRegistration(recipe));
    }

    /// <summary>
    /// 例外のメッセージに、重複したレシピの識別子が含まれることを確認する。
    /// レチクルの未登録による例外と区別できることの確認にもなる。
    /// </summary>
    [TestMethod("登録時_例外には重複したレシピ識別子が含まれる")]
    public void ValidateForRegistration_DuplicatedRecipeId_MessageContainsRecipeId()
    {
        var reticleRepository = new FakeReticleRepository();
        reticleRepository.Add(new Reticle(new ReticleId("RT00001"), "レイヤーA用"));
        var recipeRepository = new FakeRecipeRepository();
        recipeRepository.Save(CreateRecipe(new ReticleId("RT00001")));

        var service = new RecipeValidationService(reticleRepository, recipeRepository);
        var recipe = CreateRecipe(new ReticleId("RT00001"));

        var exception = Assert.ThrowsException<DomainException>(
            () => service.ValidateForRegistration(recipe));

        StringAssert.Contains(exception.Message, "ABC-0001");
    }

    /// <summary>
    /// 別のレシピ ID のレシピが登録済みであっても、確認を通過することを確認する。
    /// 識別子による照合が行われていることの確認となる。
    /// </summary>
    [TestMethod("登録時_別のレシピIDのレシピが登録済みであっても確認を通過する")]
    public void ValidateForRegistration_OnlyOtherRecipeRegistered_Passes()
    {
        var reticleRepository = new FakeReticleRepository();
        reticleRepository.Add(new Reticle(new ReticleId("RT00001"), "レイヤーA用"));
        var recipeRepository = new FakeRecipeRepository();
        recipeRepository.Save(CreateRecipe(new RecipeId("ABC-0002"), new ReticleId("RT00001")));

        var service = new RecipeValidationService(reticleRepository, recipeRepository);
        var recipe = CreateRecipe(new ReticleId("RT00001"));

        service.ValidateForRegistration(recipe);

        Assert.IsTrue(true);
    }

    // ---- 更新時の確認（ValidateForUpdate） ----

    /// <summary>
    /// 更新時は、更新対象のレシピ自身が登録済みであっても確認を通過することを確認する。
    /// 更新時にレシピ ID の重複を確認しないことの確認となる。
    /// </summary>
    [TestMethod("更新時_更新対象のレシピ自身が登録済みであっても確認を通過する")]
    public void ValidateForUpdate_RecipeItselfRegistered_Passes()
    {
        var reticleRepository = new FakeReticleRepository();
        reticleRepository.Add(new Reticle(new ReticleId("RT00001"), "レイヤーA用"));
        var recipeRepository = new FakeRecipeRepository();
        var recipe = CreateRecipe(new ReticleId("RT00001"));
        recipeRepository.Save(recipe);

        var service = new RecipeValidationService(reticleRepository, recipeRepository);

        service.ValidateForUpdate(recipe);

        Assert.IsTrue(true);
    }

    /// <summary>
    /// レチクルを変更した後も、変更後の識別子で確認が行われることを確認する。
    /// 集約の状態変化が、サービスの判断に反映されていることの確認となる。
    /// </summary>
    [TestMethod("更新時_レチクルを変更すると変更後の識別子で確認される")]
    public void ValidateForUpdate_ReticleChangedToUnregistered_ThrowsDomainException()
    {
        var reticleRepository = new FakeReticleRepository();
        reticleRepository.Add(new Reticle(new ReticleId("RT00001"), "レイヤーA用"));
        var recipeRepository = new FakeRecipeRepository();
        var recipe = CreateRecipe(new ReticleId("RT00001"));
        recipeRepository.Save(recipe);

        var service = new RecipeValidationService(reticleRepository, recipeRepository);

        // 登録されていない識別子に変更すると、確認を通過しなくなる。
        recipe.ChangeReticle(new ReticleId("RT00002"));

        Assert.ThrowsException<DomainException>(() => service.ValidateForUpdate(recipe));
    }

    // ---- 引数の検査 ----

    /// <summary>レチクルの取得手段を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("レチクルのリポジトリがnullでは生成できない")]
    public void Constructor_NullReticleRepository_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new RecipeValidationService(null!, new FakeRecipeRepository()));
    }

    /// <summary>レシピの取得手段を指定しない場合は生成できないことを確認する。</summary>
    [TestMethod("レシピのリポジトリがnullでは生成できない")]
    public void Constructor_NullRecipeRepository_ThrowsArgumentNullException()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => new RecipeValidationService(new FakeReticleRepository(), null!));
    }

    /// <summary>検証対象のレシピを指定しない場合は、登録時の確認ができないことを確認する。</summary>
    [TestMethod("登録時_レシピがnullでは確認できない")]
    public void ValidateForRegistration_NullRecipe_ThrowsArgumentNullException()
    {
        var service = new RecipeValidationService(
            new FakeReticleRepository(), new FakeRecipeRepository());

        Assert.ThrowsException<ArgumentNullException>(
            () => service.ValidateForRegistration(null!));
    }

    /// <summary>検証対象のレシピを指定しない場合は、更新時の確認ができないことを確認する。</summary>
    [TestMethod("更新時_レシピがnullでは確認できない")]
    public void ValidateForUpdate_NullRecipe_ThrowsArgumentNullException()
    {
        var service = new RecipeValidationService(
            new FakeReticleRepository(), new FakeRecipeRepository());

        Assert.ThrowsException<ArgumentNullException>(
            () => service.ValidateForUpdate(null!));
    }
}