using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace GameBeta.Model
{
    public static class JsonProtocol
    {
        private static readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false,
            IncludeFields = true
        };
        public static JsonSerializerOptions serializerOptions => _serializerOptions;

        private static readonly ConcurrentDictionary<NetworkStream, StreamReader> _readers
            = new();

        public static async Task SendAsync<T>(NetworkStream stream, T dto)
        {
            string json = JsonSerializer.Serialize(dto, serializerOptions);
            byte[] data = Encoding.UTF8.GetBytes(json + "\n");
            await stream.WriteAsync(data, 0, data.Length).ConfigureAwait(false);
        }

        public static async Task<T> ReceiveAsync<T>(NetworkStream stream)
        {
            var reader = _readers.GetOrAdd(stream,
                s => new StreamReader(s, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true));

            string? line = await reader.ReadLineAsync().ConfigureAwait(false);
            if (line == null)
                throw new IOException("Connection closed by the server.");
            return JsonSerializer.Deserialize<T>(line, serializerOptions)!;
        }
    }
}