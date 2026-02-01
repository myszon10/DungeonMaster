using GameBeta.Model.Entities;
using GameBeta.Model.Fighting.Visitors;
using GameBeta.Model.Items;
using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Fighting;

public class CombatManager
{
    public (int totalDamage, int damageReceived) FindFightStats(Player player, IEnemy enemy, IAttackVisitor visitor)
    {
        int totalDamage = 0;
        int totalDefence = 0;
        (ItemBase? item1, ItemBase? item2) = player.GetHands();
        List<ItemBase> itemsInHands = new List<ItemBase>();
        
        // Finding the items in hands
        if (item1 != null && item1.IsTwoHanded())
            itemsInHands.Add(item1);
        else
        {
            if (item1 != null)
                itemsInHands.Add(item1);
            if (item2 != null)
                itemsInHands.Add(item2);
        }
        
        // Finding the total damage and defence
        foreach (var item in itemsInHands)
        {
            var stats = item.Accept(visitor);
            totalDamage += stats.damage;
            totalDefence += stats.defence;
        }
    
        totalDamage -= enemy.GetDefence();
        totalDamage = Math.Max(totalDamage, 0);
        int rawReceived = enemy.GetDamage() - totalDefence;
        int damageReceived = Math.Max(rawReceived, 0);
        
        return (totalDamage, damageReceived);
    }
    
    public CombatResult ResolveCombat(Player player, IEnemy enemy, IAttackVisitor visitor)
    {
        (int damageToEnemy, int damageToPlayer) = FindFightStats(player, enemy, visitor);
        bool enemyDied = enemy.GetHealth() - damageToEnemy <= 0;
        CombatResult result = new CombatResult
        {
            damageToEnemy = damageToEnemy,
            damageToPlayer = enemyDied == false ? damageToPlayer : 0,
            enemyDied = enemyDied,
            playerDied = player.GetEffectiveAttributes().Health - damageToPlayer <= 0,
        };
        return result;
    }
}

public class CombatResult
{
    public int damageToEnemy { get; set; }
    public int damageToPlayer { get; set; }
    public bool enemyDied { get; set; }
    public bool playerDied { get; set; }
}