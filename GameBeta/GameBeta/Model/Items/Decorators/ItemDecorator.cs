using System.Text.Json.Serialization;
using GameBeta.Model.Fighting.Visitors;
using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Items.Decorators;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(LuckyItem),  "LuckyItem")]
[JsonDerivedType(typeof(StrongItem), "StrongItem")]
[JsonDerivedType(typeof(WiseItem),   "WiseItem")]
public abstract class ItemDecorator : ItemBase
{
    [JsonPropertyName("item")]
    public ItemBase Item { get; init; }

    protected abstract string effectName { get; }

    [JsonConstructor]
    protected ItemDecorator(ItemBase item)
    {
        Item = item;
    }

    public override List<string> GetEffects()
    {
        var effects = Item.GetEffects();
        effects.Add(effectName);
        return effects;
    }

    public override (int damage, int defence) Accept(IAttackVisitor visitor)
        => Item.Accept(visitor);

    public override bool IsTwoHanded() => Item.IsTwoHanded();
    public override Attributes GetAttributes() => Item.GetAttributes();
    public override void AddToInventory(Player p) => p.AddToInventory(this);
    public override string GetSymbol() => Item.GetSymbol();
    public override string? GetBuffInfo() => Item.GetBuffInfo();
    public override string? GetShortName() => Item.GetShortName();
    public override IWeapon? GetBaseWeapon() => Item.GetBaseWeapon();
}