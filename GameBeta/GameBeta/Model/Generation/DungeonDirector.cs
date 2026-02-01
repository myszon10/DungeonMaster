namespace GameBeta.Model.Generation;

public class DungeonDirector()
{
    public void BuildFullMap(IMapBuilder mapBuilder)
    {
        mapBuilder
            .BuildEmptyMap()
            .FillMapWithWalls()
            .AddCorridors()
            .AddRooms(5, 5)
            .AddCentralRoom(8, 10)
            .AddItems(10)
            .AddArtifacts(3)
            .AddWeapons(15) 
            .AddDecoratedWeapons(8)  
            .AddPotions(10) 
            .AddEnemies(10); 
    }
    
    public void BuildLabyrinth(IMapBuilder mapBuilder)
    {
        mapBuilder
            .BuildEmptyMap()
            .FillMapWithWalls()
            .AddCorridors()
            .AddRooms(10, 2);
    }
}