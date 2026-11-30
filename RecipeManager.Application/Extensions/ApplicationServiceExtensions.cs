using Microsoft.Extensions.DependencyInjection;
using RecipeManager.Application.Adapters;
using RecipeManager.Application.Commands;
using RecipeManager.Application.Interactors;
using RecipeManager.Application.Results;
using RecipeManager.Application.Usecases;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Factories;
using RecipeManager.Domain.Services;
using RecipeManager.Domain.ValueObjects;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Application.Extensions;
/// <summary>
/// アプリケーション層のクラスを DI コンテナに登録する拡張メソッドを定義する。
/// 
/// ドメイン層は DI コンテナを参照しないため、
/// ドメイン層のクラスも、それらを使用する本クラスで登録する。
/// </summary>
public static class ApplicationServiceExtensions
{
    /// <summary>
    /// ドメイン層とアプリケーション層のクラスを登録する。
    /// 登録するクラスは状態を保持しないため、生存期間は Singleton とする。
    /// </summary>
    /// <param name="services">登録の一覧。</param>
    /// <returns>登録を追加した、登録の一覧。</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // ---- ドメイン層 ----
        services.AddSingleton<IRecipeFactory, RecipeFactory>();
        services.AddSingleton<RecipeValidationService>();

        // ---- Adapter ----
        // IAdapter は、型引数の組み合わせごとに、対応する実装クラスを登録する。
        services.AddSingleton<IAdapter<ExecuteRecipeCommand, RecipeId>, ExecuteRecipeCommandAdapter>();
        services.AddSingleton<IAdapter<Recipe, RecipeSummaryResult>, RecipeSummaryResultAdapter>();
        services.AddSingleton<IAdapter<Recipe, ExecuteRecipeResult>, ExecuteRecipeResultAdapter>();
        services.AddSingleton<IAdapter<DeriveRecipeCommand, DeriveRecipeParameter>, DeriveRecipeCommandAdapter>();
        services.AddSingleton<IAdapter<Recipe, DeriveRecipeResult>, DeriveRecipeResultAdapter>();
        
        // ---- ユースケース ----
        services.AddSingleton<ISelectAndExecuteRecipeUsecase, SelectAndExecuteRecipeInteractor>();
        services.AddSingleton<IDeriveRecipeUsecase, DeriveRecipeInteractor>();
        
        return services;
    }
}
