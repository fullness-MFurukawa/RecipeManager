using Microsoft.Extensions.DependencyInjection;
using RecipeManager.Application.Results;
using RecipeManager.Presentation.Adapters;
using RecipeManager.Presentation.Forms;
using RecipeManager.Presentation.Presenters;
using RecipeManager.Presentation.ViewModels;
using RecipeManager.Shared.Adapters;
using RecipeManager.Application.Commands;

namespace RecipeManager.Presentation.Extensions;
/// <summary>
/// プレゼンテーション層のクラスを DI コンテナに登録する拡張メソッドを定義する。
/// </summary>
public static class PresentationServiceExtensions
{
    /// <summary>
    /// プレゼンテーション層のクラスを登録する。
    /// </summary>
    /// <param name="services">登録の一覧。</param>
    /// <returns>登録を追加した、登録の一覧。</returns>
    public static IServiceCollection AddPresentationServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // ---- 画面の生成 ----
        // 状態を保持しないため、生存期間は Singleton とする。
        services.AddSingleton<IFormFactory, FormFactory>();

        // ---- Adapter ----
        // 状態を保持しないため、生存期間は Singleton とする。
        services.AddSingleton<IAdapter<RecipeSummaryResult, RecipeSummaryViewModel>, RecipeSummaryViewModelAdapter>();
        services.AddSingleton<IAdapter<ExecuteRecipeResult, ExecutedRecipeViewModel>, ExecutedRecipeViewModelAdapter>();
        services.AddSingleton<IAdapter<DeriveRecipeInputViewModel, DeriveRecipeCommand>, DeriveRecipeInputViewModelAdapter>();
        services.AddSingleton<IAdapter<DeriveRecipeResult, DerivedRecipeViewModel>, DerivedRecipeViewModelAdapter>();

        // ---- Presenter ----
        // 画面ごとに 1 つの Presenter を対応させるため、生存期間は Transient とする。
        services.AddTransient<RecipeSelectPresenter>();
        services.AddTransient<RecipeDerivePresenter>();

        // ---- Form ----
        // 画面を開くたびに新しい Form を生成するため、生存期間は Transient とする。
        services.AddTransient<MainForm>();
        services.AddTransient<RecipeSelectForm>();
        services.AddTransient<RecipeDeriveForm>();

        return services;
    }
}
