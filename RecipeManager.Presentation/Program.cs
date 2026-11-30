using Microsoft.Extensions.DependencyInjection;
using RecipeManager.Application.Extensions;
using RecipeManager.Infrastructure.Extensions;
using RecipeManager.Presentation.Extensions;
using RecipeManager.Presentation.Forms;

namespace RecipeManager.Presentation
{
    /// <summary>
    /// アプリケーションの起動の処理。
    /// 本クラスが Composition Root であり、オブジェクトの組み立てを行う。
    /// 
    /// 各層の登録を呼び出し、DI コンテナを構築して、起動時の画面を表示する。
    /// 登録の内容は、各層の Extension クラスで定義している。
    /// </summary>
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // 1. 登録の一覧を生成し、各層の登録を呼び出す。
            //    レチクルの情報を記録したファイルのパスは、実行ファイルのフォルダを基準に決定する。
            var reticleFilePath = Path.Combine(AppContext.BaseDirectory, "Data", "reticles.json");

            var services = new ServiceCollection();
            services.AddApplicationServices();
            services.AddInfrastructureServices(reticleFilePath);
            services.AddPresentationServices();

            // 2. 登録の内容を検証し、DI コンテナを構築する。
            //    ValidateOnBuild の指定により、登録に不足がある場合は、この時点で例外がスローされる。
            //    using の指定により、アプリケーションの終了時に DI コンテナを破棄する。
            var options = new ServiceProviderOptions { ValidateOnBuild = true };
            using var serviceProvider = services.BuildServiceProvider(options);

            // 3. 起動時の画面を、DI コンテナから取得する。
            //    DI コンテナから直接取得するオブジェクトは、起動時の画面のみとする。
            var mainForm = serviceProvider.GetRequiredService<MainForm>();

            // 4. 起動時の画面を表示する。
            System.Windows.Forms.Application.Run(mainForm);
        }
    }
}