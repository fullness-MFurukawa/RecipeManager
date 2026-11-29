using RecipeManager.Application.Commands;
using RecipeManager.Application.Results;

namespace RecipeManager.Application.Usecases;
/// <summary>
/// ユースケース「レシピを選択して実行する」のインターフェイス。
/// オペレータが、登録されているレシピの一覧から 1 つを選択し、実行するまでの手順を表す。
/// 手順に対応する 2 つのメソッドを定義している。
/// 
/// プレゼンテーション層は本インターフェイスのみに依存し、実装クラスを参照しない。
/// 引数と戻り値には Command と Result を用い、ドメイン層の型を公開しない。
/// これにより、ドメインモデルの変更がプレゼンテーション層に波及することを防いでいる。
/// </summary>
public interface ISelectAndExecuteRecipeUsecase
{
    /// <summary>
    /// 登録されているレシピの一覧を取得する。
    /// 1 件も登録されていない場合は、空のリストを返す。
    /// </summary>
    IReadOnlyList<RecipeSummaryResult> GetRecipes();

    /// <summary>
    /// 選択されたレシピを取得し、実行対象として確定する。
    /// 装置への実行の指示は本研修では扱わず、実行対象となるレシピの内容を返す処理までを範囲とする。
    /// </summary>
    /// <param name="command">実行するレシピの指定。</param>
    /// <returns>実行対象として確定したレシピの内容。</returns>
    /// <exception cref="Exceptions.RecipeNotFoundException">指定されたレシピが存在しない場合。</exception>
    ExecuteRecipeResult Execute(ExecuteRecipeCommand command);
}