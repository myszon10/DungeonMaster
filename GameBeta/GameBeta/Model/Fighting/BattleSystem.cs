using GameBeta.Controller.Input_Handling;
using GameBeta.Model.Entities;
using GameBeta.Model.Fighting.Visitors;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;
using GameBeta.View.Rendering;

namespace GameBeta.Model.Fighting;

public class BattleSystem(Player player, IEnemy enemy)
{
    private readonly CombatManager _combatManager = new CombatManager();
    public CombatResult AttackEnemy(int attackType)
    {
        IAttackVisitor visitor = attackType switch
        {
            1 => new NormalAttackVisitor(player),
            2 => new HiddenAttackVisitor(player),
            _ => new MagicAttackVisitor(player)
        };

        return _combatManager.ResolveCombat(player, enemy, visitor);
    }
}