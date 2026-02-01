// using System;
// using System.Net;
// using System.Net.Sockets;
// using System.Text;
// using System.Threading;
// using System.Threading.Tasks;
// using GameBeta;
// using GameBeta.Model;
// using GameBeta.Model.Generation;
// using GameBeta.View.Rendering;
// using GameBeta.Controller;
// using GameBeta.View;
//
// class Program
// {
//     static async Task Main()
//     {
//         Console.OutputEncoding = Encoding.UTF8;
//         Console.CursorVisible  = false;
//
//         // Uruchamiamy serwer w tle
//         var serverTask = Task.Run(async () =>
//         {
//             const int port = 5555;
//
//             // 1. Budowa świata
//             var model    = new GameModel();
//             var director = new DungeonDirector();
//             model.InitializeWorld(director, startX:1, startY:1);
//
//             // 2. Start listenera i ServerController
//             var serverCtrl = new ServerController(model);
//             var listener = new TcpListener(IPAddress.Any, port);
//             listener.Start();
//             Console.WriteLine($"[Server] Listening on port {port}");
//
//             const int maxPlayers = 1; // singleplayer
//             int connected = 0;
//             
//             // Akceptujemy jednego klienta (naszy lokalny client)
//             while (connected < maxPlayers)
//             {
//                 var tcpClient = await listener.AcceptTcpClientAsync().ConfigureAwait(false);
//                 int newPlayerId = model.AddPlayer();
//                 serverCtrl.RegisterClient(tcpClient.GetStream(), newPlayerId);
//                 connected++;
//                 Console.WriteLine($"[Server] Client connected (playerId={newPlayerId})");
//             }
//
//             // Wysyłamy początkowy snapshot i przypisanie gracza
//             await serverCtrl.BroadcastInitialState().ConfigureAwait(false);
//             Console.WriteLine("[Server] Initial state broadcasted.");
//             // Serwer będzie obsługiwał dalsze akcje w tle dzięki Task w RegisterClient
//         });
//
//         // Krótka przerwa, żeby serwer zdążył się uruchomić
//         await Task.Delay(500);
//
//         // Uruchamiamy klienta w głównym wątku
//         const string host = "127.0.0.1";
//         const int portClient = 5555;
//         Console.WriteLine($"[Client] Connecting to {host}:{portClient}...");
//         var clientTcp = new TcpClient();
//         await clientTcp.ConnectAsync(host, portClient).ConfigureAwait(false);
//         Console.WriteLine("[Client] Connected. Starting game...");
//
//         var clientState = new ClientState();
//         var clientModel = new ClientModel(clientState);
//         var clientRenderer = new ClientRenderer(clientModel, clientState);
//         var clientCtrl = new ClientController(clientModel, clientState,
//                                               clientRenderer, clientTcp.GetStream());
//
//         // Uruchomienie pętli klienta (render + input)
//         await clientCtrl.RunAsync().ConfigureAwait(false);
//
//         // Po zakończeniu gry czekamy na zakończenie serwera (opcjonalne)
//         await serverTask.ConfigureAwait(false);
//     }
// }


// Program.cs
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using GameBeta;
using GameBeta.Model;
using GameBeta.Model.Generation;
using GameBeta.View.Rendering;
using GameBeta.Controller;
using GameBeta.View; // for ServerController and ClientController

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible  = false;

        Console.Write("Start as (S)erver or (C)lient? ");
        char mode = char.ToUpper(Console.ReadKey(true).KeyChar);
        Console.WriteLine(mode);

        if (mode == 'S')
        {
            Console.Write("Enter port (default 5555): ");
            string? portLine = Console.ReadLine();
            int port = int.TryParse(portLine, out var p) ? p : 5555;

            // 1. Budowa świata
            var model    = new GameModel();
            var director = new DungeonDirector();
            model.InitializeWorld(director, startX:1, startY:1);

            // 2. Start listenera i ServerController
            var serverCtrl = new ServerController(model);
            var listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"Server listening on port {port}");

            const int maxPlayers = 9;
            var connected = 0;
            Console.WriteLine($"Waiting for clients to connect (max {maxPlayers}).");
            Console.WriteLine("Press 'x' any time to start the game with current players.");

            while (true)
            {
                if (listener.Pending() && connected < maxPlayers)
                {
                    var tcpClient = listener.AcceptTcpClient();
                    int newPlayerId = model.AddPlayer();
                    serverCtrl.RegisterClient(tcpClient.GetStream(), newPlayerId);
                    connected++;
                    Console.WriteLine($"Client #{connected} connected (playerId={newPlayerId})");
                }

                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.X)
                {
                    Console.WriteLine("Start command received.");
                    break;
                }

                if (connected == maxPlayers)
                {
                    Console.WriteLine("Max players reached.");
                    break;
                }

                Thread.Sleep(100);
            }

            // Console.WriteLine("Calling BroadcastInitialState()..."); // LOG
            await serverCtrl.BroadcastInitialState();
            // Console.WriteLine("BroadcastInitialState() returned. Game started."); // LOG
            // Console.WriteLine("Snapshot sent. Game started.");
            Console.ReadKey();
        }
        else if (mode == 'C')
        {
            Console.Write("Enter server address (default 127.0.0.1): ");
            string? host = Console.ReadLine();
            if (string.IsNullOrEmpty(host)) host = "127.0.0.1";

            Console.Write("Enter port (default 5555): ");
            string? portLine = Console.ReadLine();
            int port = int.TryParse(portLine, out var p) ? p : 5555;

            Console.WriteLine($"Connecting to {host}:{port}...");
            var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(host, port);
            Console.WriteLine("Connected. Handing over to ClientController…");

            var clientState = new ClientState();
            var clientModel = new ClientModel(clientState);
            var clientRenderer = new ClientRenderer(clientModel, clientState);
            var clientCtrl = new ClientController(clientModel, clientState,
                                                    clientRenderer, tcpClient.GetStream());

            await clientCtrl.RunAsync();
        }
        else
        {
            Console.WriteLine("Invalid choice. Exiting.");
        }
    }
}
