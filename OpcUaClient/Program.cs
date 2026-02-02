//------------------working code--------------------------
class Program
{
    static async Task Main()
    {
        // ✅ Create the OPC UA client
        var opcClient = new OpcUaTemperatureClient();

        try
        {
            // Connect to the server and prepare database
            await opcClient.ConnectAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Failed to connect to OPC UA Server: " + ex.Message);
            return;
        }

        // Subscribe to all sensors
        Console.WriteLine("Subscribing to sensor values...");
        opcClient.SubscribeToSensors();

        Console.WriteLine("Press ENTER to exit...");
        Console.ReadLine();

        // Disconnect from server and dispose resources
        opcClient.Disconnect();
    }
}

