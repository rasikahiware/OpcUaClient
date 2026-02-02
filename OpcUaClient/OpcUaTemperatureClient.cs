//------------------working code--------------------------
using Opc.Ua;
using Opc.Ua.Client;
using Opc.Ua.Configuration;
using OpcUaClient;
using System;
using System.IO;
using System.Threading.Tasks;

public class OpcUaTemperatureClient
{
    private Session _session;
    private ushort _namespaceIndex;
    private SensorDataContext _db;

    public async Task ConnectAsync()
    {
        // 1️⃣ Create PKI folders
        Directory.CreateDirectory("pki/own");
        Directory.CreateDirectory("pki/issuer");
        Directory.CreateDirectory("pki/trusted");
        Directory.CreateDirectory("pki/rejected");

        // 2️⃣ OPC UA client configuration
        var config = new ApplicationConfiguration
        {
            ApplicationName = "OpcUaClient",
            ApplicationUri = "urn:localhost:OpcUaClient",
            ApplicationType = ApplicationType.Client,
            SecurityConfiguration = new SecurityConfiguration
            {
                AutoAcceptUntrustedCertificates = true,
                ApplicationCertificate = new CertificateIdentifier { StoreType = "Directory", StorePath = "pki/own" },
                TrustedIssuerCertificates = new CertificateTrustList { StoreType = "Directory", StorePath = "pki/issuer" },
                TrustedPeerCertificates = new CertificateTrustList { StoreType = "Directory", StorePath = "pki/trusted" },
                RejectedCertificateStore = new CertificateTrustList { StoreType = "Directory", StorePath = "pki/rejected" }
            },
            ClientConfiguration = new ClientConfiguration { DefaultSessionTimeout = 60000 },
            TransportQuotas = new TransportQuotas { OperationTimeout = 15000 }
        };

        await config.Validate(ApplicationType.Client);
        await Task.Delay(500);

        // 3️⃣ Select endpoint (no security)
        var endpointDescription = CoreClientUtils.SelectEndpoint(config, "opc.tcp://127.0.0.1:4840", false);
        endpointDescription.SecurityMode = MessageSecurityMode.None;
        endpointDescription.SecurityPolicyUri = SecurityPolicies.None;

        var endpointConfiguration = EndpointConfiguration.Create(config);
        var endpoint = new ConfiguredEndpoint(null, endpointDescription, endpointConfiguration);

        _session = await Session.Create(config, endpoint, false, "OpcUaTemperatureClient", 60000, null, null);
        Console.WriteLine("✅ Connected to OPC UA Server");

        // 4️⃣ Namespace index
        int nsIndex = _session.NamespaceUris.GetIndex("http://demo.org/sensors/");
        _namespaceIndex = nsIndex == -1 ? (ushort)2 : (ushort)nsIndex;
        Console.WriteLine($"Using namespace index: {_namespaceIndex}");

        // 5️⃣ Initialize database & create table if missing
        _db = new SensorDataContext();
        _db.Database.EnsureCreated();
        Console.WriteLine("✅ Database & SensorData table ready at: " + Path.Combine(AppContext.BaseDirectory, "sensor_data.db"));
    }

    public void SubscribeToSensors()
    {
        var subscription = new Subscription
        {
            PublishingInterval = 1000,
            DisplayName = "SensorSubscription",
            KeepAliveCount = 10,
            LifetimeCount = 100,
            MaxNotificationsPerPublish = 100u,
            PublishingEnabled = true
        };

        _session.AddSubscription(subscription);
        subscription.Create();
        Console.WriteLine("🔹 Subscription created");

        string[] sensors = { "Temperature", "RPM", "Pressure", "Vibration", "Force" };

        foreach (var sensor in sensors)
        {
            var nodeId = new NodeId(sensor, _namespaceIndex);
            var item = new MonitoredItem(subscription.DefaultItem)
            {
                StartNodeId = nodeId,
                AttributeId = Attributes.Value,
                DisplayName = sensor,
                SamplingInterval = 500,
                QueueSize = 10u,
                DiscardOldest = true
            };

            item.Notification += OnSensorChanged;
            subscription.AddItem(item);

            Console.WriteLine($"Subscribed to NodeId: {nodeId}");
        }

        subscription.ApplyChanges();
        Console.WriteLine("✅ All sensors subscribed. Listening for data...");
    }

    private Random _random = new Random();

    private void OnSensorChanged(MonitoredItem item, MonitoredItemNotificationEventArgs e)
    {
        foreach (var value in item.DequeueValues())
        {
            try
            {
                if (value.Value == null) continue;

                // Try parse the sensor value
                if (!double.TryParse(value.Value.ToString(), out double sensorValue)) continue;

                // 🔹 Random machine assignment
                string machineType = "Machine" + _random.Next(1, 6); // 1 to 5 inclusive
                string sensorType = item.DisplayName;

                // 🔹 Unit mapping
                string unit = sensorType switch
                {
                    "Temperature" => "°C",
                    "RPM" => "RPM",
                    "Pressure" => "bar",
                    "Vibration" => "mm/s",
                    "Force" => "N",
                    _ => ""
                };

                // 🔹 Save to database
                _db.SensorData.Add(new SensorDataEntity
                {
                    MachineType = machineType,
                    SensorType = sensorType,
                    Value = sensorValue,
                    Unit = unit,
                    Timestamp = DateTime.UtcNow
                });
                _db.SaveChanges();

                // 🔹 Console log
                Console.WriteLine($"📊 {DateTime.Now:HH:mm:ss} | {machineType} | {sensorType} = {sensorValue:F2} {unit}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error processing {item.DisplayName}: {ex.Message}");
            }
        }
    }


    public void Disconnect()
    {
        _session?.Close();
        _session?.Dispose();
        _db?.Dispose();
        Console.WriteLine("✅ Disconnected from OPC UA Server");
    }
}
