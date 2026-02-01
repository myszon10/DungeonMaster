using GameBeta.Model.Items;
using GameBeta.Model.Items.Weapons;
using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Fighting.Visitors;

public class MagicAttackVisitor(Player player) : IAttackVisitor
{
    public (int dealt, int defence) Visit(HeavyWeapon heavyWeapon)
    {
        Attributes attr = player.GetEffectiveAttributes();
        int damage = 1;
        int defence = attr.Luck;
        
        return (damage, defence);
    }

    public (int dealt, int defence) Visit(LightWeapon lightWeapon)
    {
        Attributes attr = player.GetEffectiveAttributes();
        int damage = 1;
        int defence = attr.Luck;
        
        return (damage, defence);
    }

    public (int dealt, int defence) Visit(MagicWeapon magicWeapon)
    {
        Attributes attr = player.GetEffectiveAttributes();
        int damage = magicWeapon.GetDamage();
        int defence = attr.Wisdom * 2;
        
        return (damage, defence);
    }
    
    public (int dealt, int defence) Visit(IItem item)
    {
        Attributes attr = player.GetEffectiveAttributes();
        int damage = 0;
        int defence = attr.Luck;
        
        return (damage, defence);
    }
}