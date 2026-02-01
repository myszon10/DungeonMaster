using GameBeta.Model.Entities;
using GameBeta.Model.Entities.Behaviors;

namespace GameBeta;

public class EnemyBehaviorManager
{
    private readonly Stack<IBehaviorStrategy> _strategyStack = new();
    private readonly IEnumerable<IEnemy> _enemies;

    public EnemyBehaviorManager(IEnumerable<IEnemy> enemies)
    {
        _enemies = enemies;
        _strategyStack.Push(new CalmStrategy());
    }

    public void ArtifactPicked(IBehaviorStrategy artifactStrategy)
    {
        _strategyStack.Push(artifactStrategy);
        ApplyCurrentStrategyToAll();
    }

    public void ArtifactDropped<T>() where T : IBehaviorStrategy
    {
        var temp = new Stack<IBehaviorStrategy>();
        bool removed = false;
        
        // Removing first occurence of T
        while (_strategyStack.Count > 0)
        {
            var top = _strategyStack.Pop();
            if (!removed && top is T)
            {
                removed = true;
                break;
            }
            temp.Push(top);
        }
        
        while (temp.Count > 0)
            _strategyStack.Push(temp.Pop());
        
        if (_strategyStack.Count == 0)
            _strategyStack.Push(new CalmStrategy());

        ApplyCurrentStrategyToAll();
    }

    private void ApplyCurrentStrategyToAll()
    {
        var current = _strategyStack.Peek();
        foreach (var enemy in _enemies)
            enemy.SetBehaviorStrategy(current);
    }
}