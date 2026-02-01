using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Items.Potions;

public class AntidotePotion : PotionBase
{
    public AntidotePotion()
    {
        _isAntidote = true;
    }
    public override string ToString() => "Antidote Potion";
    public override string GetSymbol() => "#ga";
    public override Attributes GetPotionAttributes() => new Attributes();
}

public class HealthPotion : PotionBase, IPotion
{
    public HealthPotion()
    {
        potionDurability = 10;
        potionLifetime = 0;
    }
    public override string ToString() => "Health Potion";
    public override string GetSymbol() => "#gh";
    public override Attributes GetPotionAttributes() => new Attributes(0, 0, 15, 0, 0, 0);
}

public class RagePotion : PotionBase, IPotion
{
    public RagePotion()
    {
        potionDurability = ETERNAL;
        potionLifetime = 0;
    }
    public override string ToString() => "Rage Potion";
    public override string GetSymbol() => "#gr";
    public override Attributes GetPotionAttributes() => new Attributes(0, 0, 0, 0, 3, 0);
}

public class WisdomPotion : PotionBase, IPotion
{
    public WisdomPotion()
    {
        potionDurability = 5;
        potionLifetime = 0;
    }
    public override string ToString() => "Wisdom Potion";
    public override string GetSymbol() => "#gw";    
    public override Attributes GetPotionAttributes() => new Attributes(0, 0, 0, 0, 0, 3);
}