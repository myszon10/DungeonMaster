namespace GameBeta.Model.Items;

public class Bone : ItemBase
{
    public override string GetSymbol() => "b";
    public override string ToString() => "Bone";
    public override string? GetShortName() => ToString();
}

public class Skull : ItemBase
{
    public override string GetSymbol() => "s";
    public override string ToString() => "Skull";
    public override string? GetShortName() => ToString();
}

public class Vase : ItemBase
{
    public override string GetSymbol() => "v";
    public override string ToString() => "Vase";
    public override string? GetShortName() => ToString();
}