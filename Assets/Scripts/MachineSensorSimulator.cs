using UnityEngine;
using System.IO;
using System.Net.Sockets;
using System.Text;

public class MachineSensorSimulator : MonoBehaviour
{
    public string machineID = "Machine1";

    // Simulated Sensor Values
    [HideInInspector] public float temperature;
    [HideInInspector] public float vibration;
    [HideInInspector] public float rpm;

    private string serverAddress = "localhost"; // Python Server
    private int serverPort = 65432; // Python Server Port

    private TcpClient client;
    private NetworkStream stream;
    private StreamWriter writer;
    private StreamReader reader;

    public Material normalMaterial; // Material for normal state
    public Material anomalyMaterial; // Material for anomaly state
    private Renderer objectRenderer; // Renderer to change material


    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        // Initialize socket connection to the Python server
        client = new TcpClient(serverAddress, serverPort);
        stream = client.GetStream();
        writer = new StreamWriter(stream);
        reader = new StreamReader(stream);

        Debug.Log("Connected to Python server for data transmission.");
    }

    void Update()
    {

        // Simulate normal operating ranges with occasional anomalies
        temperature = 60f + Mathf.Sin(Time.time) * 5f + Random.Range(-1f, 1f); // e.g., 60 degrees normal, +/- 5 degrees variation    
        vibration = 0.3f + Mathf.Sin(Time.time * 0.5f) * 0.1f + Random.Range(-0.05f, 0.05f); // e.g., 0.3g normal, +/- 0.1g variation, in mm/s
        rpm = 1500f + Mathf.Sin(Time.time) * 50f + Random.Range(-20f, 20f); // e.g., 1500 RPM normal, +/- 50 RPM variation

        // Send data to the Python server
        string sensorData = $"{temperature},{vibration},{rpm}";
        writer.WriteLine(sensorData);
        writer.Flush();

        // Receive anomaly data from the Python server (if any)
        string result = reader.ReadLine();
        if (result == "Anomaly")
        {
            Debug.Log("Anomaly detected! Taking action!");
            Debug.Log(sensorData);
            objectRenderer.material = anomalyMaterial; // Change material to indicate anomaly
        }
        else 
        {
            objectRenderer.material = normalMaterial; // Change material back to normal
        }

    }

    void OnApplicationQuit()
    {
        // Clean up the connection
        writer.Close();
        reader.Close();
        stream.Close();
        client.Close();
        Debug.Log("Disconnected from Python server.");
    }
}
