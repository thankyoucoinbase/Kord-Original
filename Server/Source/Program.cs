// kord-relay [port]   (default 7777, the game's own default)
using System.Runtime.InteropServices;
using Kord.Relay;

var port = args.Length > 0 ? int.Parse(args[0]) : 7777;
var server = new RelayServer(line => Console.WriteLine($"{DateTime.UtcNow:HH:mm:ss} {line}"));
if (!server.Start(port))
{
    Console.Error.WriteLine($"cannot listen on UDP {port}");
    return 1;
}
var running = true;
using var term = PosixSignalRegistration.Create(PosixSignal.SIGTERM, Stop);
using var interrupt = PosixSignalRegistration.Create(PosixSignal.SIGINT, Stop);
Console.WriteLine($"kord-relay listening on UDP {server.Port}");
while (Volatile.Read(ref running))
{
    server.Poll();
    Thread.Sleep(5);
}
server.Stop();
return 0;

void Stop(PosixSignalContext context)
{
    context.Cancel = true;
    Volatile.Write(ref running, false);
}
