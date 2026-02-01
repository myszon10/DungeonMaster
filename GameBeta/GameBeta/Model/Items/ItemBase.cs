using System.Text.Json.Serialization;
using GameBeta.Model.Fighting.Visitors;
using GameBeta.Model.Items.Decorators;
using GameBeta.Model.Items.Potions;
using GameBeta.Model.Items.Weapons;
using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Items;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Dagger), "Dagger")]
[JsonDerivedType(typeof(LongSword), "LongSword")]
[JsonDerivedType(typeof(Mace), "Mace")]
[JsonDerivedType(typeof(Bone), "Bone")]
[JsonDerivedType(typeof(Skull), "Skull")]
[JsonDerivedType(typeof(Vase), "Vase")]
[JsonDerivedType(typeof(HealthPotion), "HealthPotion")]
[JsonDerivedType(typeof(AntidotePotion), "AntidotePotion")]
[JsonDerivedType(typeof(RagePotion), "RagePotion")]
[JsonDerivedType(typeof(WisdomPotion), "WisdomPotion")]
[JsonDerivedType(typeof(Coin), "Coin")]
[JsonDerivedType(typeof(Gold), "Gold")]
[JsonDerivedType(typeof(LuckyItem), "LuckyItem")]
[JsonDerivedType(typeof(StrongItem), "StrongItem")]
[JsonDerivedType(typeof(WiseItem), "WiseItem")]
[JsonDerivedType(typeof(DeathArtifact), "DeathArtifact")]
[JsonDerivedType(typeof(FearArtifact),  "FearArtifact")]
public abstract class ItemBase : IItem
{
    private static int _idCounter = 0;

    [JsonInclude] [JsonPropertyName("id")] private int _id;

    protected ItemBase()
    {
        _id = _idCounter++;
    }
    public int GetId() => _id;

    public virtual (int damage, int defence) Accept(IAttackVisitor visitor)
        => visitor.Visit(this);

    public virtual bool IsTwoHanded() => false;
    public virtual Attributes GetAttributes() => new();
    public virtual void AddToInventory(Player player) => player.AddToInventory(this);
    public abstract string GetSymbol();
    public virtual string? GetBuffInfo() => null;
    public abstract string? GetShortName();
    public virtual IWeapon? GetBaseWeapon() => null;
    public virtual List<string> GetEffects() => new();
    public virtual void OnPicked(EnemyBehaviorManager manager) { }
    public virtual void OnDropped(EnemyBehaviorManager manager) { }
}