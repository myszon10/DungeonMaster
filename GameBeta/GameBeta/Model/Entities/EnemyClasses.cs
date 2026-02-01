using System.Text.Json.Serialization;
using GameBeta.Model.Entities.Behaviors;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.Model.Entities;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Goblin), "Goblin")]
[JsonDerivedType(typeof(Ork), "Ork")]
public abstract class EnemyBase : IEnemy
{
    private static int _idCounter = 0;
    public int GetId() => Id;

    [JsonInclude] public int Id { get; set; }
    [JsonInclude] public int X { get; set; }
    [JsonInclude] public int Y { get; set; }
    [JsonInclude] public int Health { get; set; }
    [JsonInclude] public int MaxHealth { get; set; }
    [JsonInclude] public int DamageValue { get; set; }
    [JsonInclude] public int DefenceValue { get; set; }
    private readonly EnemyBehavior _behavior;
    public abstract int VisionRange { get; }
    protected EnemyBase() { }

    protected EnemyBase(int x, int y, int maxHp, int damage, int defence)
    {
        X = x;
        Y = y;
        Id = _idCounter++;
        MaxHealth = maxHp;
        Health = maxHp;
        DamageValue = damage;
        DefenceValue = defence;
        _behavior = new EnemyBehavior(new CalmStrategy());
    }
    
    public void SetBehaviorStrategy(IBehaviorStrategy strategy) => _behavior.SetStrategy(strategy);
    public Direction? ComputeMove(Map map, IEnumerable<Player> players) 
        => _behavior.ComputeMove(this, map, players);

    public bool ShouldAttack() => _behavior.ShouldAttack(this);

    public virtual int GetX() => X;
    public virtual int GetY() => Y;
    public virtual int GetHealth() => Health;
    public virtual int GetMaxHealth() => MaxHealth;
    public virtual int GetDamage() => DamageValue;
    public virtual int GetDefence() => DefenceValue;
    public virtual void DecreaseHealth(int dmg)
        => Health = Math.Max(0, Health - dmg);
    public void SetPosition(int x, int y) { X = x; Y = y; }

    public abstract string GetSymbol();
    public abstract string GetFileName();
}

public class Goblin : EnemyBase
{
    public Goblin() : base() { }

    public Goblin(int x, int y)
        : base(x, y, maxHp: 20, damage: 3, defence: 1)
    { }

    public override int VisionRange => 4;
    public override string ToString() => "Goblin";
    public override string GetSymbol() => "#cG";
    public override string GetFileName() => "Goblin.txt";
}

public class Ork : EnemyBase
{
    public Ork() : base() { }

    public Ork(int x, int y)
        : base(x, y, maxHp: 30, damage: 5, defence: 2)
    { }
    
    public override int VisionRange => 3;
    public override string ToString() => "Ork";
    public override string GetSymbol() => "#cO";
    public override string GetFileName() => "Ork.txt";
}