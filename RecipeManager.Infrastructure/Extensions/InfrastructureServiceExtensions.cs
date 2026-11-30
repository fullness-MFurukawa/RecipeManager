using External.RecipeDataAccess;
using Microsoft.Extensions.DependencyInjection;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Repositories;
using RecipeManager.Infrastructure.Adapters;
using RecipeManager.Infrastructure.Repositories;
using RecipeManager.Shared.Adapters;

namespace RecipeManager.Infrastructure.Extensions;
/// <summary>
/// インフラストラクチャ層のクラスを DI コンテナに登録する拡張メソッドを定義する。
/// 
/// リポジトリは、ドメイン層のインターフェイスをサービスの型として登録する。
/// 使用する実装クラスを切り替える場合は、本クラスの登録を変更する。
/// </summary>
public static class InfrastructureServiceExtensions
{
    /// <summary>
    /// インフラストラクチャ層のクラスを登録する。
    /// </summary>
    /// <param name="services">登録の一覧。</param>
    /// <param name="reticleFilePath">レチクルの情報を記録したファイルのパス。</param>
    /// <returns>登録を追加した、登録の一覧。</returns>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        string reticleFilePath)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(reticleFilePath);

        // ---- データアクセスライブラリ ----
        // RecipeDataAccessor はコンストラクタが複数あるため、
        // 引数のないコンストラクタを使用することを、生成の処理で明示する。
        // 保存したレシピをアプリケーションの全体で共有するため、生存期間は Singleton とする。
        services.AddSingleton<RecipeDataAccessor>(provider => new RecipeDataAccessor());

        // ---- Adapter ----
        services.AddSingleton<IAdapter<RecipeEntity, Recipe>, RecipeRestoreAdapter>();
        services.AddSingleton<IAdapter<Recipe, RecipeEntity>, RecipeEntityAdapter>();
        services.AddSingleton<IAdapter<ReticleData, Reticle>, ReticleRestoreAdapter>();

        // ---- リポジトリ ----
        services.AddSingleton<IRecipeRepository, RecipeDbRepository>();

        // ReticleFileRepository は、DI コンテナが決定できない引数（ファイルのパス）を持つため、
        // 生成の処理を指定して登録する。
        // パスは引数で受け取った値を渡し、Adapter は DI コンテナから取得して渡す。
        services.AddSingleton<IReticleRepository>(provider =>
            new ReticleFileRepository(
                reticleFilePath,
                provider.GetRequiredService<IAdapter<ReticleData, Reticle>>()));

        return services;
    }
}