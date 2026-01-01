using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
//
=====================================================================
====
// 1. SERVER LOGIC (Class name is Server, Main method renamed to StartServer)
//
=====================================================================
====
public class Server
{
private static readonly Dictionary<string, string> Users = new Dictionary<string, string>();
private const int Port = 13000;

// Start Server method
public static void StartServer(string[] args)
{
Users.Add("test", "pass");
Console.WriteLine($"[SERVER] Running. Default user: 'test', pass: 'pass'");
TcpListener listener = null;
try
{
listener = new TcpListener(IPAddress.Any, Port);
listener.Start();
Console.WriteLine($"[SERVER] Listening on port {Port}...");
while (true)
{
TcpClient client = listener.AcceptTcpClient();
Console.WriteLine("\n[SERVER] --- New Client Connected ---");
new Thread(() => HandleClient(client)).Start();
}
}
catch (Exception e)
{
Console.WriteLine($"[SERVER] Error: {e.Message}");
}
finally
{
listener?.Stop();
}
}
private static void HandleClient(TcpClient client)
{
NetworkStream stream = client.GetStream();
// Helper to read data
Func<string> Read = () => {
byte[] buffer = new byte[256];
int bytes = stream.Read(buffer, 0, buffer.Length);
return Encoding.ASCII.GetString(buffer, 0, bytes).Trim();
};
// Helper to send data
Action<string> Send = (msg) => {
byte[] message = Encoding.ASCII.GetBytes(msg + "\n");
stream.Write(message, 0, message.Length);

};
try
{
Send("Welcome! Choose: 1. Sign Up | 2. Login");
string choice = Read();
if (choice == "1")
{
HandleSignUp(Read, Send);
}
else if (choice == "2")
{
HandleLogin(Read, Send);
}
else
{
Send("ERROR: Invalid choice. Disconnecting.");
}
}
catch { /* Client disconnected */ }
finally
{
client.Close();
Console.WriteLine("[SERVER] --- Client Disconnected ---");
}
}
private static void HandleSignUp(Func<string> Read, Action<string> Send)
{
Send("PROMPT: Enter new Username:");
string username = Read();
Send("PROMPT: Enter Password:");
string password = Read();
lock (Users)
{
if (Users.ContainsKey(username))
{
Send($"RESPONSE: SIGNUP_FAILURE: Username '{username}' already exists.");
}
else
{
Users.Add(username, password);
Send($"RESPONSE: SIGNUP_SUCCESS: User '{username}' registered. Please
login.");

Console.WriteLine($"[SERVER LOG] New user registered: {username}");
}
}
}
private static void HandleLogin(Func<string> Read, Action<string> Send)
{
Send("PROMPT: Enter Username:");
string username = Read();
Send("PROMPT: Enter Password:");
string password = Read();
string storedPassword;
lock (Users)
{
Users.TryGetValue(username, out storedPassword);
}
if (storedPassword != null && storedPassword == password)
{
Send($"RESPONSE: LOGIN_SUCCESS: Welcome back, {username}!");
}
else
{
Send("RESPONSE: LOGIN_FAILURE: Invalid username or password.");
}
}
}
//CLIENT:
// 2. CLIENT LOGIC (Class name is Client, Main method renamed to StartClient)

// -------------------------------------------------------------------------
public class Client
{
private const string ServerIP = "127.0.0.1";
private const int ServerPort = 13000;
// Client ka shuru hone ka method
public static void StartClient(string[] args)
{
Console.WriteLine("--- C# TCP Client Authentication ---");
TcpClient client = null;
try
{
client = new TcpClient(ServerIP, ServerPort);
Console.WriteLine("Connected to server successfully.");
NetworkStream stream = client.GetStream();
Func<string> Read = () => {
byte[] buffer = new byte[256];
int bytes = stream.Read(buffer, 0, buffer.Length);
return Encoding.ASCII.GetString(buffer, 0, bytes).Trim();
};
Action<string> Send = (input) => {
byte[] data = Encoding.ASCII.GetBytes(input + "\n");
stream.Write(data, 0, data.Length);
};
string serverResponse;
while ((serverResponse = Read()) != null)
{
Console.WriteLine($"[SERVER] {serverResponse}");
// Server se input prompt aane par user se input lena
if (serverResponse.Contains("Choose:") ||
serverResponse.StartsWith("PROMPT:"))
{
Console.Write("Your Input > ");
string userInput = Console.ReadLine();
Send(userInput);
}
// Jab server final response de de, toh connection band kar dena
if (serverResponse.StartsWith("RESPONSE:"))

{
break;
}
}
}
catch (SocketException)
{
Console.WriteLine("\n[ERROR] Could not connect. Is the Server running?");
}
catch (Exception e)
{
Console.WriteLine($"\n[ERROR] An error occurred: {e.Message}");
}
finally
{
client?.Close();
Console.WriteLine("Connection closed. Press Enter to exit...");
Console.ReadLine();
}
}
}

//
=====================================================================
====
// 3. MAIN ENTRY POINT
//
=====================================================================
====
public class Program
{
// only this Main method.
public static void Main(string[] args)
{
Console.WriteLine("--- CHOOSE MODE ---");
Console.WriteLine("Enter 'S' to run as Server, or 'C' to run as Client:");
string mode = Console.ReadLine()?.ToUpper();
if (mode == "S")
{
Console.WriteLine("\nStarting Server...");
// Server ki logic chalao
Server.StartServer(args);
}
else if (mode == "C")

{
Console.WriteLine("\nStarting Client...");
// Client ki logic chalao
Client.StartClient(args);
}
else
{
Console.WriteLine("Invalid mode. Exiting.");
}
}
}

