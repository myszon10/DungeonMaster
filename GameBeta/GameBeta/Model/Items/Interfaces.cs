using GameBeta.Model.Fighting.Visitors;
using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Items;

public interface IItem
{
    (int damage, int defence) Accept(IAttackVisitor visitor);
    public bool IsTwoHanded();
    public Attributes GetAttributes();
    public string? ToString();
    public void AddToInventory(Player player);
    public string GetSymbol();
    public string? GetBuffInfo();
    public string? GetShortName();
    public IWeapon? GetBaseWeapon();
    public List<string> GetEffects();
    int GetId();
}

public interface IPotion : IItem
{
    public Attributes GetPotionAttributes();
    public int GetPotionDuration();
    public string GetNameWithDuration();
}

public interface IWeapon : IItem
{
    public int GetDamage();
}