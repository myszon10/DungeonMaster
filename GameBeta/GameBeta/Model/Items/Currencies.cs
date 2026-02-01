using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Items;

public class Coin : ItemBase
{
    public override void AddToInventory(Player player) => player.GetEquipment().IncreaseCoinCount();
    public override string GetSymbol() => "#Y$";
    public override string ToString() => "Coin";
    public override string? GetShortName() => this.ToString();
}

public class Gold : ItemBase
{
    public override void AddToInventory(Player player) => player.GetEquipment().IncreaseGoldCount();
    public override string GetSymbol() => "#Y\u20ac";
    public override string ToString() => "Gold";
    public override string? GetShortName() => this.ToString();
}