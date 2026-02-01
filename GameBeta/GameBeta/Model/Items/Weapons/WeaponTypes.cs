using GameBeta.Model.Fighting.Visitors;

namespace GameBeta.Model.Items.Weapons;

public abstract class HeavyWeapon : ItemBase, IWeapon
{
    public override (int damage, int defence) Accept(IAttackVisitor visitor)
        => visitor.Visit(this);
    public abstract int GetDamage();
}

public abstract class LightWeapon : ItemBase, IWeapon
{
    public override (int damage, int defence) Accept(IAttackVisitor visitor)
        => visitor.Visit(this);
    public abstract int GetDamage();
}

public abstract class MagicWeapon : ItemBase, IWeapon
{
    public override (int damage, int defence) Accept(IAttackVisitor visitor)
        => visitor.Visit(this);
    public abstract int GetDamage();
}