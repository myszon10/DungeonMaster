using System.Text.Json.Serialization;
using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.Items.Decorators;

[method: JsonConstructor]
public class LuckyItem(ItemBase item) : ItemDecorator(item)
{
    private readonly Attributes _luckyAttributes = new(0, 0, 0, 2, 0, 0);
    protected override string effectName => "Lucky";
    public override Attributes GetAttributes() => Item.GetAttributes() + _luckyAttributes;
    public override string? GetBuffInfo() => $"Lucky {Item.GetShortName()} + 10 L";
    public override string? GetShortName() => GetBuffInfo();
    public override string ToString() => $"{Item} (L)";
}

[method: JsonConstructor]
public class StrongItem(ItemBase item) : ItemDecorator(item)
{
    private readonly Attributes _strongAttributes = new(2,0,0,0,0,0);
    protected override string effectName => "Strong";
    public override Attributes GetAttributes() => Item.GetAttributes() + _strongAttributes;
    public override string? GetBuffInfo() => $"Strong {Item.GetShortName()} + 10 P";
    public override string? GetShortName() => GetBuffInfo();
    public override string ToString() => $"{Item} (P)";
}

[method: JsonConstructor]
public class WiseItem(ItemBase item) : ItemDecorator(item)
{
    private readonly Attributes _wiseAttributes = new(0, 0, 0, 0, 0, 2);
    protected override string effectName => "Wise";
    public override Attributes GetAttributes() => Item.GetAttributes() + _wiseAttributes;
    public override string? GetBuffInfo() => $"Wise {Item.GetShortName()} + 10 W";
    public override string? GetShortName() => GetBuffInfo();
    public override string ToString() => $"{Item} (W)";
}