using RecipeManager.Domain.Entities;
using RecipeManager.Domain.ValueObjects;

namespace RecipeManager.Domain.Repositories;
/// <summary>
/// レチクルの取得を担うリポジトリのインターフェイス。
/// レチクルはレシピとは別の集約であるため、リポジトリも別に定義している。
/// 演習アプリケーションではレチクルの登録や変更を扱わないため、
/// 取得の操作のみを定義している。
/// メソッドは、ユースケースが必要とする操作に限定する。
/// </summary>
public interface IReticleRepository
{
    /// <summary>
    /// 識別子に対応するレチクルを取得する。
    /// 存在しない場合は null を返す。
    /// </summary>
    Reticle? FindById(ReticleId id);
}