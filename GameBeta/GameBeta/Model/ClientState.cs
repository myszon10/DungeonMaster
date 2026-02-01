using GameBeta.Model.Entities;

namespace GameBeta.Model;

public class ClientState
{
    public int playerId { get; set; }
    public bool isAlive { get; set; } = true;

    public bool menuInputSelection { get; set; } // wybieranie opcji z listy dostępnych
    public List<int> selectionOptions { get; set; } = new();

    public (string? question, int count) itemPickupSelection { get; set; } = (null, 0);
    public bool isInBattle { get; set; } = false;
    public bool multipleItemPickupSelection { get; set; }
    public bool multipleItemDropSelection { get; set; }
    public bool multipleItemEquipSelection { get; set; }
    public bool multiplePotionUseSelection { get; set; }
    public char equipHand { get; set; }
    public Direction? lastMove { get; set; } 

    public char lastInvalidKey { get; set; }
    public bool sentDeathNotification { get; set; } = false;
}