using GameBeta.Model.Entities;
using GameBeta.Model.Events;
using GameBeta.Model.Items;
using GameBeta.Model.Items.Potions;

namespace GameBeta.Model.PlayerCode;

public class Player((int, int) playerStartPosition, EventManager potionEventManager)
{
    public static readonly bool Godmode = true;
    public int playerId { get; set; }
    
    private int _x = playerStartPosition.Item1;
    private int _y = playerStartPosition.Item2;
    private readonly PlayerEquipment _equipment = new PlayerEquipment(potionEventManager);
    private IEnemy? _nearbyEnemy;
    private bool _isInCombat = false;
    private readonly Attributes _attributes = new Attributes(5, 5, 20, 3, 4, 4);
    
    public bool IsAlive() => GetEffectiveAttributes().Health > 0;
    public void Kill() => _attributes.DecreaseHealth(_attributes.Health);
    public void MoveTo(int x, int y) => (_x, _y) = (x, y);
    public int GetX() => _x;
    public int GetY() => _y;
    public PlayerEquipment GetEquipment() => _equipment;
    public (ItemBase?, ItemBase?) GetHands() => _equipment.GetHands();
    public bool AreHandsEmpty() => _equipment.AreHandsEmpty();
    public bool AreAvailablePotions() => _equipment.AreAvailablePotions();
    public int GetCoinCount() => _equipment.GetCoinCount();
    public int GetGoldCount() => _equipment.GetGoldCount();
    public int GetInventoryCount() => _equipment.GetInventoryCount();
    public int GetAvailablePotionCount() => _equipment.GetAvailablePotionCount();
    private Attributes GetBaseAttributes() => _attributes;
    public Attributes GetEffectiveAttributes() => GetBaseAttributes() + _equipment.GetEquipmentAttributes();
    public List<string> GetBuffs() => _equipment.GetBuffs();
    public void PickUpItem(IItem item) => item.AddToInventory(this);
    public void AddToInventory(ItemBase item) => _equipment.AddToInventory(item);
    public void AddPotionToInventory(PotionBase potion) => _equipment.AddPotionToInventory(potion);
    public IItem DropItem(int ind) => _equipment.RemoveFromInventory(ind); 
    public void EquipItem(char hand, int ind) => _equipment.EquipItem(hand, ind);
    public bool PotionAvailable(int potionId) => _equipment.PotionAvailable(potionId);
    public void UsePotion(int ind) => _equipment.UsePotion(ind);
    public void ClearHands() => _equipment.ClearHands();
    public void DecreaseHealth(int amount) => _attributes.DecreaseHealth(amount);
    public int GetHealth() => _attributes.Health;
    public void SetNearbyEnemy(IEnemy? enemy) => _nearbyEnemy = enemy;
    public IEnemy? GetNearbyEnemy() => _nearbyEnemy;
    public void SetInCombat(bool inCombat) => _isInCombat = inCombat;
    public bool IsInCombat() => _isInCombat;
    public void TickPotions() => potionEventManager.Notify();
}