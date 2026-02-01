using GameBeta.Model.Events;
using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Items.Potions;

public abstract class PotionBase : ItemBase, IPotion, IObserver
{
    public static int ETERNAL = -1;
    protected int potionDurability;
    protected int potionLifetime;
    protected bool _isAntidote = false;

    public int GetPotionDuration()
        => potionDurability == ETERNAL ? ETERNAL : potionDurability - potionLifetime;

    public void Update() => potionLifetime++;
    public bool IsAntidote() => _isAntidote;
    private string GetPotionDurationString()
        => GetPotionDuration() == ETERNAL ? "(Eternal)" : $"(Turns left: {GetPotionDuration()})";

    public string GetNameWithDuration() => $"{this} {GetPotionDurationString()}";
    public abstract Attributes GetPotionAttributes();

    public override void AddToInventory(Player player) => player.AddPotionToInventory(this);
    public override string? GetBuffInfo() => GetNameWithDuration();
    public override string? GetShortName() => this.ToString();
}