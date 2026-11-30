using RecipeManager.Application.Adapters;
using RecipeManager.Application.Commands;
using RecipeManager.Application.Exceptions;
using RecipeManager.Application.Results;
using RecipeManager.Application.Usecases;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Factories;
using RecipeManager.Domain.Repositories;
using RecipeManager.Domain.Services;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Application.Interactors;
/// <summary>
/// ユースケース「レシピを編集して派生版を作成する」の実装クラス。
/// ドメイン層の要素と Adapter を使用して、ユースケースの手順を進行する。
/// 
/// 本クラスは手順の順序のみを制御する。
/// 業務ルールは値オブジェクト、集約、ドメインサービスに、
/// 集約の生成はファクトリに、型の変換は Adapter に委譲している。
/// リポジトリ、ファクトリ、Adapter はインターフェイスで受け取るため、
/// インフラストラクチャ層の実装クラスには依存しない。
/// </summary>
public class DeriveRecipeInteractor : IDeriveRecipeUsecase
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IRecipeFactory _recipeFactory;
    private readonly RecipeValidationService _validationService;
    private readonly IAdapter<DeriveRecipeCommand, DeriveRecipeParameter> _commandAdapter;
    private readonly IAdapter<Recipe, DeriveRecipeResult> _resultAdapter;

    /// <summary>
    /// 依存する要素をコンストラクタインジェクションで受け取る。
    /// </summary>
    /// <param name="recipeRepository">レシピのリポジトリ。</param>
    /// <param name="recipeFactory">レシピのファクトリ。</param>
    /// <param name="validationService">レシピの整合性を確認するドメインサービス。</param>
    /// <param name="commandAdapter">Command を値オブジェクトに変換する Adapter。</param>
    /// <param name="resultAdapter">レシピを Result に変換する Adapter。</param>
    public DeriveRecipeInteractor(
        IRecipeRepository recipeRepository,
        IRecipeFactory recipeFactory,
        RecipeValidationService validationService,
        IAdapter<DeriveRecipeCommand, DeriveRecipeParameter> commandAdapter,
        IAdapter<Recipe, DeriveRecipeResult> resultAdapter)
    {
        ArgumentNullException.ThrowIfNull(recipeRepository);
        ArgumentNullException.ThrowIfNull(recipeFactory);
        ArgumentNullException.ThrowIfNull(validationService);
        ArgumentNullException.ThrowIfNull(commandAdapter);
        ArgumentNullException.ThrowIfNull(resultAdapter);

        _recipeRepository = recipeRepository;
        _recipeFactory = recipeFactory;
        _validationService = validationService;
        _commandAdapter = commandAdapter;
        _resultAdapter = resultAdapter;
    }



    /// <summary>
    /// 派生元のレシピから派生版を作成し、保存する。
    /// </summary>
    /// <param name="command">派生元のレシピと、派生版に設定する内容の指定。</param>
    /// <returns>作成した派生版の内容。</returns>
    /// <exception cref="RecipeNotFoundException">派生元のレシピが存在しない場合。</exception>
    public DeriveRecipeResult Derive(DeriveRecipeCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        // 1. Command を値オブジェクトに変換する。
        //    値が業務ルールに違反する場合は、値オブジェクトのコンストラクタが
        //    DomainException をスローする。DomainException は捕捉せず、
        //    プレゼンテーション層に伝播させる。
        var parameter = _commandAdapter.Convert(command);

        // 2. 派生元のレシピを取得する。
        //    存在しない場合は、手順を継続できないため、
        //    アプリケーション層の例外をスローする。
        var source = _recipeRepository.FindById(parameter.SourceRecipeId);
        if (source is null)
        {
            throw new RecipeNotFoundException(command.SourceRecipeId);
        }

        // 3. 派生元から派生版を生成する。
        //    派生元の内容を引き継ぐ規則は、ファクトリが保持している。
        var derived = _recipeFactory.Derive(source, parameter.NewRecipeId, parameter.NewName);

        // 4. 派生版の露光条件を変更する。
        //    リビジョンを進める規則は、集約が保持している。
        derived.ChangeExposureCondition(parameter.ExposureDose, parameter.FocusOffset);

        // 5. 登録時の業務ルールを検証する。
        //    レシピ ID が重複している場合、または指定されたレチクルが登録されていない場合は、
        //    ドメインサービスが DomainException をスローする。
        _validationService.ValidateForRegistration(derived);

        // 6. 派生版を保存する。
        //    5 の検証で例外がスローされた場合、この処理は行われない。
        _recipeRepository.Save(derived);

        // 7. 派生版を Result に変換して返す。
        return _resultAdapter.Convert(derived);
    }
}
