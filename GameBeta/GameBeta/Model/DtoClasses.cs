using System.Text.Json;
using System.Text.Json.Serialization;
using GameBeta.Model.Entities;
using GameBeta.Model.Items;

namespace GameBeta.Model;

public class UpdateDto
{
    [JsonPropertyName("updates")]
    public required List<ClientEvent> updates { get; set; }
}

public class PlayerActionDto
{
    [JsonPropertyName("playerId")]
    public required int playerId { get; set; }
    
    [JsonPropertyName("actionType")]
    public required string actionType { get; set; } 
    // "move", "pickUp", "drop", "dropApp", "drink", "equip", "unequip"
    
    [JsonPropertyName("parameters")]
    public required JsonElement parameters { get; set; }
}

public class SnapshotDto
{
    [JsonPropertyName("map")]
    public required List<TileDto> map { get; set; }
    
    [JsonPropertyName("players")]
    public required List<PlayerDto> players { get; set; }
    
    [JsonPropertyName("enemies")]
    public required List<EnemySnapshotDto> enemies { get; set; }
    
    [JsonPropertyName("items")]
    public required List<ItemSnapshotDto> items { get; set; }
}

public class TileDto
{
    [JsonPropertyName("x")]
    public required int x { get; set; }
    
    [JsonPropertyName("y")]
    public required int y { get; set; }
    
    [JsonPropertyName("isWall")]
    public required bool isWall { get; set; }
}

public class ItemSnapshotDto
{
    [JsonPropertyName("x")]
    public required int x { get; set; }
    
    [JsonPropertyName("y")]
    public required int y { get; set; }
    
    [JsonPropertyName("item")]
    public required ItemBase item { get; set; }
}

public class PlayerDto
{
    [JsonPropertyName("id")]
    public required int id { get; set; }
    
    [JsonPropertyName("posX")]
    public required int x { get; set; }
    
    [JsonPropertyName("posY")]
    public required int y { get; set; }
}

public class EnemySnapshotDto
{
    [JsonPropertyName("id")]
    public required int id { get; set; }
    
    [JsonPropertyName("x")]
    public required int x { get; set; }
    
    [JsonPropertyName("y")]
    public required int y { get; set; }
    
    [JsonPropertyName("enemy")]
    public required EnemyBase enemy { get; set; }
}

[method: JsonConstructor]
public class PlayerAssignedDto(int playerId)
{
    [JsonPropertyName("playerId")]
    public int playerId { get; set; } = playerId;
}