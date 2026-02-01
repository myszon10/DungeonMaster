using GameBeta.Model.Events;
using GameBeta.Model.Items;
using GameBeta.Model.Items.Potions;

namespace GameBeta.Model.PlayerCode;

public class PlayerEquipment(EventManager eventManager)
{
    private ItemBase? _leftHand;
    private ItemBase? _rightHand;
    private readonly List<ItemBase> _inventory = [];
    private readonly List<PotionBase> _activePotions = [];
    private readonly List<PotionBase> _availablePotions = [];

    private int _coinCount;
    private int _goldCount;

    public (ItemBase?, ItemBase?) GetHands() => (_leftHand, _rightHand);
    public int GetCoinCount() => _coinCount;
    public void IncreaseCoinCount() => _coinCount++;
    public int GetGoldCount() => _goldCount;
    public void IncreaseGoldCount() => _goldCount++;
    public int GetInventoryCount() => _inventory.Count;
    public int GetAvailablePotionCount() => _availablePotions.Count;
    public List<ItemBase> GetInventory() => _inventory;
    public List<PotionBase> GetAvailablePotions() => _availablePotions;
    public bool AreHandsEmpty() => _leftHand == null && _rightHand == null;
    public bool AreAvailablePotions() => _availablePotions.Count > 0;
    public void AddToInventory(ItemBase item) => _inventory.Add(item);
    public void AddPotionToInventory(PotionBase potion)
    {
        _inventory.Add(potion);
        _availablePotions.Add(potion);
    }
    public IItem RemoveFromInventory(int ind) 
    {
        IItem item = _inventory[ind];
        _inventory.RemoveAt(ind);
        return item;
    }
    public void UsePotion(int ind)
    {
        PotionBase potion = _availablePotions[ind];
        if (potion.IsAntidote())
        {
            _inventory.Remove(potion);
            _availablePotions.Remove(potion);
            
            for (int i = _activePotions.Count - 1; i >= 0; i--)
            {
                if (_activePotions[i].GetPotionDuration() != PotionBase.ETERNAL)
                {
                    eventManager.Unsubscribe(_activePotions[i]);
                    _activePotions.RemoveAt(i);
                }
            }

            return;
        }
        _inventory.Remove(potion);
        eventManager.Subscribe(potion);
        _availablePotions.Remove(potion);
        _activePotions.Add(potion);
    }

    public void DisablePotion(PotionBase potion)
    {
        eventManager.Unsubscribe(potion);
        _activePotions.Remove(potion);
    }

    public void EquipItem(char hand, int ind)
    {
        ItemBase item = _inventory[ind];
        _inventory.RemoveAt(ind);
        if (item.IsTwoHanded())
        {
            EquipTwoHanded(item);
            return;
        }
        if (hand == 'R')
        {
            if (_rightHand != null)
            {
                if (_rightHand.IsTwoHanded()) _leftHand = null;
                AddToInventory(_rightHand);
            }
            _rightHand = item;
        }
        else
        {
            if (_leftHand != null)
            {
                if (_leftHand.IsTwoHanded()) _rightHand = null;
                AddToInventory(_leftHand);
            }
            _leftHand = item;
        }
    }
    private void EquipTwoHanded(ItemBase item)
    {
        if(_leftHand == null && _rightHand == null)
        {
            _leftHand = item;
            _rightHand = item;
        }
        else
        {
            if(_leftHand != null) AddToInventory(_leftHand);
            if(_rightHand != null) AddToInventory(_rightHand);
            _leftHand = item;
            _rightHand = item;
        }
    }
    
    public void ClearHands()
    {
        if (_leftHand != null && _leftHand.IsTwoHanded())
        {
            AddToInventory(_leftHand);
            _leftHand = null;
            _rightHand = null;
        }

        if (_leftHand != null)
        {
            AddToInventory(_leftHand);
            _leftHand = null;
        }

        if (_rightHand != null)
        {
            AddToInventory(_rightHand);
            _rightHand = null;
        }
    }
    public Attributes GetEquipmentAttributes()
    {
        Attributes attr = new Attributes();
        if(_leftHand != null && _leftHand.IsTwoHanded())
            attr += _leftHand.GetAttributes();
        else
        {
            if (_leftHand != null) attr += _leftHand.GetAttributes();
            if (_rightHand != null) attr += _rightHand.GetAttributes();
        }

        for (int i = _activePotions.Count - 1; i >= 0; i--)
        {
            if(_activePotions[i].GetPotionDuration() == 0)
                DisablePotion(_activePotions[i]);
            else 
                attr = attr + _activePotions[i].GetPotionAttributes();
        }

        return attr;
    }

    public List<string> GetBuffs()
    {
        List<string> output = new List<string>();
        
        // two-handed decorated weapon
        if (_leftHand != null && _leftHand.IsTwoHanded() && _leftHand.GetBuffInfo() != null)
            output.Add(_leftHand.GetBuffInfo()!);
        else
        {
            if(_leftHand != null && _leftHand.GetBuffInfo() != null)
                output.Add(_leftHand.GetBuffInfo()!);
            if(_rightHand != null && _rightHand.GetBuffInfo() != null)
                output.Add(_rightHand.GetBuffInfo()!);
        }
        
        // active potions
        for (int i = _activePotions.Count - 1; i >= 0; i--)
        {
            if(_activePotions[i].GetPotionDuration() == 0)
                DisablePotion(_activePotions[i]);
            else 
                output.Add(_activePotions[i].GetBuffInfo()!);
        }
        return output;
    }

    public bool PotionAvailable(int potionId)
    {
        return _availablePotions.Any(x => x.GetId() == potionId);
    }
}