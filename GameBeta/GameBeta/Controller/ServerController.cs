using System.Collections.Concurrent;
using System.Net.Sockets;
using GameBeta.Model;
using GameBeta.Model.Items;

namespace GameBeta.Controller
{
    public class ServerController
    {
        private readonly GameModel _model;
        private readonly EnemyBehaviorManager _behaviorManager;
        private readonly EnemyMovementController _movementController;
        private readonly List<NetworkStream> _clients = new();
        private readonly Dictionary<NetworkStream, int> _clientIds = new();
        private readonly ConcurrentQueue<PlayerAction> _actionQueue = new();

        public ServerController(GameModel model)
        {
            _model = model;
            _behaviorManager = new EnemyBehaviorManager(_model.Enemies.Values);
            _movementController = new EnemyMovementController(_model, _behaviorManager);
        }

        public void RegisterClient(NetworkStream stream, int playerId)
        {
            _clients.Add(stream);
            _clientIds[stream] = playerId;
            _ = Task.Run(() => HandleClient(stream));
        }
        
        public async Task BroadcastInitialState()
        {
            var snap = SnapshotGenerator.Create(_model);
            
            foreach (var stream in _clients)
            {
                int id = _clientIds[stream];
                try
                {
                    await JsonProtocol.SendAsync(stream, snap);
                    Console.WriteLine($"[Server] Snapshot sent to player {id}");
                    var assign = new PlayerAssignedDto(_clientIds[stream]);
                    await JsonProtocol.SendAsync(stream, assign);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Server][Error] failed to send initial state to player {id}: {ex.Message}");
                    _clients.Remove(stream);
                }
            }
            Console.WriteLine("[Server] BroadcastInitialState completed.");
        }
        
        private async Task HandleClient(NetworkStream stream)
        {
            try
            {
                while (true)
                {
                    var action = await JsonProtocol.ReceiveAsync<PlayerAction>(stream)
                        .ConfigureAwait(false);
                    
                    _actionQueue.Enqueue(action);
            
                    var events = new List<IEventData>();
            
                    while (_actionQueue.TryDequeue(out var act))
                        events.AddRange(act.Execute(_model));
            
                    foreach (var evt in events.OfType<ItemPickedUpData>())
                    {
                        var inventory = _model.GetPlayerItems(evt.playerId);
                        var picked = inventory.FirstOrDefault(i => i.GetId() == evt.itemId) as ItemBase;
                        picked?.OnPicked(_behaviorManager);
                    }
            
                    foreach (var evt in events.OfType<ItemDroppedData>())
                    {
                        var itemsOnTile = _model.GetItemsFromPlayerTile(evt.playerId);
                        var dropped = itemsOnTile
                                .FirstOrDefault(i => i.GetId() == evt.itemId) 
                            as ItemBase;
                        dropped?.OnDropped(_behaviorManager);
                    }
                    
                    events.AddRange(_movementController.ProcessEnemies());
                    
                    var delta = DeltaGenerator.CreateDelta(events);
                    
                    foreach (var client in _clients.ToList())
                    {
                        try
                        {
                            await JsonProtocol.SendAsync(client, delta).ConfigureAwait(false);
                        }
                        catch (IOException)
                        {
                            _clients.Remove(client);
                        }
                    }
                }
            }
            catch (IOException ex)
            {
                _clients.Remove(stream);
            }
        }
    }
}
