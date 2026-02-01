using GameBeta.Model.Entities.Behaviors;

namespace GameBeta.Model.Items;

public class DeathArtifact : ItemBase
{
    public override string GetSymbol() => "#P✦";
    public override string ToString() => "Death Artifact";
    public override string? GetShortName() => ToString();
    public override void OnPicked(EnemyBehaviorManager manager) => manager.ArtifactPicked(new AggressiveStrategy());
    public override void OnDropped(EnemyBehaviorManager manager) => manager.ArtifactDropped<AggressiveStrategy>();
}

public class FearArtifact : ItemBase
{
    public override string GetSymbol() => "#P✧";
    public override string ToString() => "Fear Artifact";
    public override string? GetShortName() => ToString();
    public override void OnPicked(EnemyBehaviorManager manager) => manager.ArtifactPicked(new FearfulStrategy());
    public override void OnDropped(EnemyBehaviorManager manager) => manager.ArtifactDropped<FearfulStrategy>();
}