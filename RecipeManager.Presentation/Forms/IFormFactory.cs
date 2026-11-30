namespace RecipeManager.Presentation.Forms;
/// <summary>
/// 画面（Form）を生成するインターフェイス。
/// 画面を開く側のクラスは、本インターフェイスを介して Form を取得し、
/// DI コンテナを直接参照しない。
/// </summary>
public interface IFormFactory
{
    /// <summary>
    /// 指定された型の Form を生成する。
    /// 呼び出しのたびに、新しい Form を返す。
    /// </summary>
    /// <typeparam name="TForm">生成する Form の型。</typeparam>
    /// <returns>生成した Form。</returns>
    TForm Create<TForm>() where TForm : Form;
}