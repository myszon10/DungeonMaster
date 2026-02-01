using System.Net.Sockets;
using System.Text.Json;
using GameBeta.Controller.Input_Handling;
using GameBeta.Controller.Input_Handling.Handler_Chain;
using GameBeta.Model;
using GameBeta.Model.Entities;
using GameBeta.Model.Items;
using GameBeta.View;

namespace GameBeta.Controller;

public class ClientController
{
    private readonly ClientModel _model;
    private readonly ClientState _state;
    private readonly ClientRenderer _renderer; 
    private readonly InputHandler _inputHandler;
    private readonly NetworkStream _stream;
    private CancellationTokenSource _cts = new();
    private readonly object _renderLock = new();
    
    public ClientController(
        ClientModel model,
        ClientState state,  
        ClientRenderer renderer,
        NetworkStream stream)
    {
        _model = model;
        _state = state;
        _renderer = renderer;
        _stream = stream;
        
        var head = new MoveHandler(this);
        
        BaseHandler curr = head;
        curr = curr.SetNext(new ItemPickupHandler(this));
        curr = curr.SetNext(new DropItemHandler(this));
        curr = curr.SetNext(new DropAllItemsHandler(this));
        curr = curr.SetNext(new EquipHandler(this));
        curr = curr.SetNext(new ClearHandsHandler(this));
        curr = curr.SetNext(new UsePotionHandler(this));
        curr = curr.SetNext(new StartBattleHandler(this));
        curr = curr.SetNext(new AttackHandler(this));
        curr = curr.SetNext(new ChoiceSelectHandler(this));
        curr = curr.SetNext(new QuitHandler(this));
        curr = curr.SetNext(new InvalidActionHandler());
        
        _inputHandler = new InputHandler(head, _state);
        
    }

    public void SafeRender()
    {
        lock (_renderLock)
        {
            _renderer.Render();
        }
    }

    public void StartReceivingUpdates()
    {
        Task.Run(async () =>
        {
            try
            {
                while (!_cts.IsCancellationRequested && _state.isAlive)
                {
                    var update = await JsonProtocol.ReceiveAsync<UpdateDto>(_stream).ConfigureAwait(false);
                    _model.ApplyDelta(update);
                    
                    if(_state.isAlive)
                        SafeRender(); 
                }
                _renderer.RenderGameOver();
            }
            catch (IOException)
            {
                _cts.Cancel();
            }
        }, _cts.Token);
    }
    
    public async Task RunAsync()
    {
        _renderer.RenderWaitingForStart();
        
        var snap = await JsonProtocol.ReceiveAsync<SnapshotDto>(_stream);
        
        _model.ApplySnapshot(snap);

        var assign = await JsonProtocol.ReceiveAsync<PlayerAssignedDto>(_stream);

        _state.playerId = assign.playerId;
        
        _state.isAlive = true;
        _state.sentDeathNotification = false;
        _state.isInBattle = false;

        _renderer.Render();
        
        StartReceivingUpdates();

        while (_state.isAlive)
        {
            char key = InputReader.ReadCommandKey();
            
            var result = _inputHandler.HandleInput(key);
            if (result == null)
            {
                string invalidMsg = $"Invalid key: {key}"; 
                _renderer.SetLastPerformedAction(invalidMsg);
            }
            else 
            {
                await JsonProtocol.SendAsync(_stream, result.Action)
                    .ConfigureAwait(false);
                _renderer.SetLastPerformedAction(result.Description);
            }

            SafeRender(); 
        }
    }
    public PlayerActionDto Move(Direction dir)
    {
        _state.menuInputSelection = false;
        _state.lastMove = dir;
        return new PlayerActionDto
        {
            playerId = _state.playerId,
            actionType = "move",
            parameters = JsonSerializer.SerializeToElement(new { direction = dir })
        };
    }
    public PlayerActionDto PickUp(int itemId)
    {
        _state.menuInputSelection = false;
        return new PlayerActionDto
        {
            playerId = _state.playerId,
            actionType = "pickUp",
            parameters = JsonSerializer.SerializeToElement(new { itemId })
        };
    }
    public PlayerActionDto DropItem(int itemId)
    {
        _state.menuInputSelection = false;
        return new PlayerActionDto {
            playerId   = _state.playerId,
            actionType = "itemDrop",
            parameters = JsonSerializer.SerializeToElement(new { itemId })
        };
    }
    public PlayerActionDto DropAll()
    {
        _state.menuInputSelection = false;
        return new PlayerActionDto {
            playerId   = _state.playerId,
            actionType = "itemDropAll",
            parameters = JsonSerializer.SerializeToElement(new { })
        };
    }
    public PlayerActionDto Equip(char hand, int itemId)
    {
        _state.menuInputSelection = true;
        return new PlayerActionDto {
            playerId   = _state.playerId,
            actionType = "equip",
            parameters = JsonSerializer.SerializeToElement(new { hand, itemId })
        };
    }
    public PlayerActionDto ClearHands()
    {
        _state.menuInputSelection = false;
        return new PlayerActionDto {
            playerId   = _state.playerId,
            actionType = "clearHands",
            parameters = JsonSerializer.SerializeToElement(new { })
        };
    }
    public PlayerActionDto DrinkPotion(int potionId)
    {
        _state.menuInputSelection = false;
        return new PlayerActionDto {
            playerId   = _state.playerId,
            actionType = "drinkPotion",
            parameters = JsonSerializer.SerializeToElement(new { potionId })
        };
    }
    public PlayerActionDto StartBattle(int enemyId)
    {
        _state.menuInputSelection = false;
        _state.isInBattle = true;
        return new PlayerActionDto {
            playerId   = _state.playerId,
            actionType = "startAttack",
            parameters = JsonSerializer.SerializeToElement(new
            {
                enemyId
            })
        };
    }
    public PlayerActionDto Attack(int attackType)
    {
        _state.menuInputSelection = false;
        int enemyId = GetNearbyEnemy();
        return new PlayerActionDto {
            playerId   = _state.playerId,
            actionType = "attack",
            parameters = JsonSerializer.SerializeToElement(new
            {
                playerId = _state.playerId,
                attackType,
                enemyId
            })
        };
    }
    
    
    public List<int> GetItemsUnderPlayer()
        => _model.GetItemsAt(_state.playerId);
    
    public List<int> GetInventoryItems()
        => _model.GetInventoryOf(_state.playerId);

    public List<int> GetAvailablePotions()
        => _model.GetAvailablePotions(_state.playerId);
    
    public int GetNearbyEnemy() => _model.GetNearbyEnemy(_state.playerId);
    public Dictionary<int, IItem> GetItems() => _model.GetItems();
    public Dictionary<int, IEnemy> GetEnemies() => _model.GetEnemies();
}
