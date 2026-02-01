// using GameBeta.Controller;
// using GameBeta.Controller.Input_Handling;
// using GameBeta.Controller.Input_Handling.Handler_Chain;
//
// namespace GameBeta.Model.Generation;
//
// public class InputHandleBuilder : IMapBuilder
// {
//     private bool _itemPickupHandled;
//     private bool _dropItemHandled;
//     private bool _dropAllItemsHandled;
//     private bool _equipHandled;
//     private bool _clearHandsHandled;
//     private bool _potionsHandled;
//     private bool _combatHandled;
//     private bool _choiceSelectionHandled;
//
//     public BaseHandler GetHandler(GameController gameController, ClientState clientState)
//     {
//         BaseHandler handler = new MoveHandler(gameController);
//         BaseHandler currHandler = handler;
//         
//         if (_itemPickupHandled)
//             currHandler = currHandler.SetNextHandler(new ItemPickupHandler(gameController), clientState);
//         
//         if (_dropItemHandled)
//             currHandler = currHandler.SetNextHandler(new DropItemHandler(gameController), clientState);
//         
//         if (_dropAllItemsHandled)
//             currHandler = currHandler.SetNextHandler(new DropAllItemsHandler(gameController), clientState);
//         
//         if (_equipHandled)
//             currHandler = currHandler.SetNextHandler(new EquipHandler(gameController), clientState);
//         
//         if (_clearHandsHandled)
//             currHandler = currHandler.SetNextHandler(new ClearHandsHandler(gameController), clientState);
//         
//         if(_potionsHandled)
//             currHandler = currHandler.SetNextHandler(new UsePotionHandler(gameController), clientState);
//         
//         if (_combatHandled)
//             currHandler = currHandler.SetNextHandler(new StartBattleHandler(gameController), clientState);
//         
//         if (_choiceSelectionHandled)
//             currHandler = currHandler.SetNextHandler(new ChoiceSelectHandler(gameController), clientState);
//
//         currHandler.SetNextHandler(new InvalidActionHandler(), clientState);
//         return handler;
//     }
//
//     public IMapBuilder BuildEmptyMap() => this;
//     public IMapBuilder FillMapWithWalls() => this;
//     public IMapBuilder AddCorridors() => this;
//     public IMapBuilder AddRooms(int roomCount, int roomSize) => this;
//     public IMapBuilder AddCentralRoom(int roomWidth, int roomHeight) => this;
//     public IMapBuilder AddItems(int itemCount)
//     {
//         _itemPickupHandled = true;
//         _dropItemHandled = true;
//         _dropAllItemsHandled = true;
//         _equipHandled = true;
//         _clearHandsHandled = true;
//         _choiceSelectionHandled = true;
//         return this;
//     }
//     public IMapBuilder AddWeapons(int weaponCount)
//     {
//         _itemPickupHandled = true;
//         _dropItemHandled = true;
//         _dropAllItemsHandled = true;
//         _equipHandled = true;
//         _clearHandsHandled = true;
//         _choiceSelectionHandled = true;
//         return this;
//     }
//     public IMapBuilder AddDecoratedWeapons(int weaponCount)
//     {
//         _itemPickupHandled = true;
//         _dropItemHandled = true;
//         _dropAllItemsHandled = true;
//         _equipHandled = true;
//         _clearHandsHandled = true;
//         _choiceSelectionHandled = true;
//         return this;
//     }
//     public IMapBuilder AddPotions(int potionCount)
//     {
//         _itemPickupHandled = true;
//         _dropItemHandled = true;
//         _dropAllItemsHandled = true;
//         _equipHandled = true;
//         _clearHandsHandled = true;
//         _potionsHandled = true;
//         _choiceSelectionHandled = true;
//         return this;
//     }
//
//     public IMapBuilder AddEnemies(int enemyCount)
//     {
//         _combatHandled = true;
//         _choiceSelectionHandled = true;
//         return this;
//     }
// }