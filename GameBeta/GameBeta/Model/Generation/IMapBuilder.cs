namespace GameBeta.Model.Generation;

public interface IMapBuilder
{
    public IMapBuilder BuildEmptyMap();
    public IMapBuilder FillMapWithWalls();
    public IMapBuilder AddCorridors();
    public IMapBuilder AddRooms(int roomCount, int roomSize);
    public IMapBuilder AddCentralRoom(int roomWidth, int roomHeight);
    public IMapBuilder AddItems(int itemCount);
    public IMapBuilder AddArtifacts(int count);
    public IMapBuilder AddWeapons(int weaponCount);
    public IMapBuilder AddDecoratedWeapons(int weaponCount);
    public IMapBuilder AddPotions(int potionCount);
    public IMapBuilder AddEnemies(int enemyCount);
}