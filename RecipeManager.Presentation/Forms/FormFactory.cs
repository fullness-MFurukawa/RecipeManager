using Microsoft.Extensions.DependencyInjection;

namespace RecipeManager.Presentation.Forms;
/// <summary>
/// IFormFactory の実装クラス。
/// DI コンテナから Form を取得して返す。
/// 
/// Form は Transient で登録されているため、取得のたびに新しい Form が生成される。
/// Form が依存する Presenter などの要素は、DI コンテナが生成して渡す。
/// 
/// 本クラスは、DI コンテナ（IServiceProvider）を受け取る。
/// DI コンテナを受け取るクラスは本クラスに限定し、役割を Form の生成に限定する。
/// </summary>
public class FormFactory : IFormFactory
{
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// DI コンテナをコンストラクタインジェクションで受け取る。
    /// </summary>
    /// <param name="serviceProvider">DI コンテナ。</param>
    public FormFactory(IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);

        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// 指定された型の Form を、DI コンテナから取得して返す。
    /// </summary>
    public TForm Create<TForm>() where TForm : Form
    {
        return _serviceProvider.GetRequiredService<TForm>();
    }
}