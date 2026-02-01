using GameBeta.Model.Items;
using GameBeta.Model.Items.Weapons;

namespace GameBeta.Model.Fighting.Visitors;

public interface IAttackVisitor
{
    public (int dealt, int defence) Visit(HeavyWeapon heavyWeapon);
    public (int dealt, int defence) Visit(LightWeapon lightWeapon);
    public (int dealt, int defence) Visit(MagicWeapon magicWeapon);
    public (int dealt, int defence) Visit(IItem item);
}