namespace GameBeta.Model.Items.Weapons;

public class Dagger : LightWeapon
{
    private const int Damage = 8;
    public override bool IsTwoHanded() => false;
    public override string GetSymbol() => "D";
    public override string? GetShortName() => "Dagger";
    public override int GetDamage() => Damage;
    public override string ToString() => $"Dagger (Dmg: {Damage})";
}

public class LongSword : HeavyWeapon
{
    private const int Damage = 12;
    public override bool IsTwoHanded() => true;
    public override string GetSymbol() => "L";
    public override string? GetShortName() => "LongSword";
    public override int GetDamage() => Damage;
    public override string ToString() => $"LongSword (Dmg: {Damage})";
}

public class Mace : MagicWeapon
{
    private const int Damage = 10;
    public override bool IsTwoHanded() => false;
    public override string GetSymbol() => "M";
    public override string? GetShortName() => "Mace";
    public override int GetDamage() => Damage;
    public override string ToString() => $"Mace (Dmg: {Damage})";
}