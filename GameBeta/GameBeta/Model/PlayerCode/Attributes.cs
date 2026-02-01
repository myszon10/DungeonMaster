namespace GameBeta.Model.PlayerCode;

public class Attributes(int power = 0, int agility = 0, int health = 0, int luck = 0, int aggression = 0, int wisdom = 0)
{
    public int Power = power;
    public int Agility = agility;
    public int Health = health;
    public int Luck = luck;
    public int Aggression = aggression;
    public int Wisdom = wisdom;
    
    public static Attributes operator +(Attributes a, Attributes b)
    {
        return new Attributes(
            a.Power + b.Power,
            a.Agility + b.Agility,
            a.Health + b.Health,
            a.Luck + b.Luck,
            a.Aggression + b.Aggression,
            a.Wisdom + b.Wisdom);
    }
    public void DecreaseHealth(int damage)
    {
        Health -= damage;
        if (Health < 0)
            Health = 0;
    }
    public static Attributes Copy(Attributes a)
    {
        return new Attributes(
            a.Power,
            a.Agility,
            a.Health,
            a.Luck,
            a.Aggression,
            a.Wisdom);
    }
}