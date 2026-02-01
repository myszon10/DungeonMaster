namespace GameBeta.Model.Generation;

public class InstructionBuilder : IMapBuilder
{
    private bool _isWelcomeMessage;
    private bool _isMovementMessage;
    private bool _isItemPickupMessage;
    private bool _isWeaponsMessage;
    private bool _isDecoratorsMessage;
    private bool _isPotionsMessage;
    private bool _isEnemiesMessage;
    private bool _isQuitMessage;
    private bool _isContinueMessage;
    
    public List<string> GetFinalMessages()
    {
        List<string> finalMessages = new List<string>();
        
        if(_isWelcomeMessage) 
            finalMessages.Add(_instructionMessages["Welcome"]);
        if(_isMovementMessage)
            finalMessages.Add(_instructionMessages["Movement"]);
        if(_isItemPickupMessage)
            finalMessages.Add(_instructionMessages["ItemPickup"]);
        if(_isQuitMessage)
            finalMessages.Add(_instructionMessages["Quit"]);
        if(_isWeaponsMessage)
            finalMessages.Add(_instructionMessages["Weapons"]);
        if(_isDecoratorsMessage)
            finalMessages.Add(_instructionMessages["Decorators"]);
        if(_isPotionsMessage)
            finalMessages.Add(_instructionMessages["Potions"]);
        if(_isEnemiesMessage)
            finalMessages.Add(_instructionMessages["Enemies"]);
        if(_isContinueMessage)
            finalMessages.Add(_instructionMessages["ContinueMessage"]);
        
        return finalMessages;
    }
    
    private readonly Dictionary<string, string> _instructionMessages = new Dictionary<string, string>
    {
        { "Welcome", "Welcome to Dungeon Master!" },
        { "Movement", "- Use WASD to move around." },
        {
            "ItemPickup", "- Press 'P' to pick up an item.\n- Press 'O' to drop an item." +
                          "\n- Press 'M' to drop all items.\n- Press 'R/L' to move item to right/left hand." +
                          "\n- Press 'I' to move items from hands to the inventory."
        },
        { 
            "Weapons", "\n========================================\n\n" +
                       "There are two types of weapons on the map.\nOne handed weapons:" +
                       " Dagger (Damage 8), Mace (Damage: 10)" +
                       "\nTwo handed weapons: Longsword (Damage: 12)" 
        },
        {
            "Decorators", "\n========================================\n\n" +
                          "Items may have effects placed on them:\n" +
                          "Lucky (L): +2 Luck\n" +
                          "Strong (P): +2 Power\n" +
                          "Wise (P): +2 Wisdom" 
        },
        { "Potions", "\n========================================\n\n" +
                     "There are four types of potions:\n" +
                     "Heath potion: +15 Health, lasts 10 rounds\n" +
                     "Wisdom potion: +3 Wisdom, lasts 5 rounds\n" +
                     "Rage potion: +3 Aggression, lasts forever\n" +
                     "Antidote potion: Removes all non eternal active potion effects" },
        { "Enemies", "\n========================================\n\n" +
                     "You may encounter two types of enemies on the map - Orks and Goblins. Be careful!" },
        { "Quit", "- Press 'Q' to quit the game." },
        { "ContinueMessage", "\n\nPress any key to continue..." }
    };

    public IMapBuilder BuildEmptyMap()
    {
        _isWelcomeMessage = true;
        _isMovementMessage = true;
        _isQuitMessage = true;
        _isContinueMessage = true;
        return this;
    }

    public IMapBuilder FillMapWithWalls() => this;
    public IMapBuilder AddCorridors() => this;
    public IMapBuilder AddRooms(int roomCount, int roomSize) => this;
    public IMapBuilder AddCentralRoom(int roomWidth, int roomHeight) => this;
    public IMapBuilder AddItems(int itemCount)
    {
        _isItemPickupMessage = true;
        return this;
    }
    public IMapBuilder AddWeapons(int weaponCount)
    {
        _isItemPickupMessage = true;
        _isWeaponsMessage = true;
        return this;
    }
    public IMapBuilder AddDecoratedWeapons(int weaponCount)
    {
        _isItemPickupMessage = true;
        _isWeaponsMessage = true;
        _isDecoratorsMessage = true;
        return this;
    }
    public IMapBuilder AddPotions(int potionCount)
    {
        _isItemPickupMessage = true;
        _isPotionsMessage = true;
        return this;
    }
    public IMapBuilder AddEnemies(int enemyCount)
    {
        _isEnemiesMessage = true;
        return this;
    }

    public IMapBuilder AddArtifacts(int count) => this;
}