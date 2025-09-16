using UnityEngine;
using System.IO;
using System.Net.Sockets;

public class AnomalyVisualizer : MonoBehaviour
{
    public Material normalMaterial;
    public Material anomalyMaterial; // Material for anomaly state
    public GameObject simulatorObject; // Reference to the MachineSensorSimulator object
    public MachineSensorSimulator simulator;
    private Renderer objectRenderer; // Renderer to change material
    private TcpClient client;
    private StreamWriter writer;
    private StreamReader reader;

    void Start()
    {
        simulator = simulatorObject.GetComponent<MachineSensorSimulator>();
        objectRenderer = GetComponent<Renderer>();
        objectRenderer.material = normalMaterial; // Set initial material to normal

        try 
        {
            client = new TcpClient("localhost", 65432); // Connect to the Python server
            NetworkStream stream = client.GetStream();
            writer = new StreamWriter(stream);
            reader = new StreamReader(stream);
        } 
        catch (SocketException e) 
        {
            Debug.LogError("Socket exception: " + e.Message);
        }
    }

    void Update()
    {
        if (client != null || !client.Connected) return; // Ensure client is connected

        float temperature = simulator.temperature;// Simulated temperature
        float vibration = simulator.vibration; // Simulated vibration
        float rpm = simulator.rpm; // Simulated RPM

        string message = $"{temperature},{vibration},{rpm}";

        try 
        {
            writer.WriteLine(message); // Send data to the server
            writer.Flush(); // Ensure data is sent immediately

            string result = reader.ReadLine(); // Read response from the server
            if (result == "Anomaly")
            {
                Debug.Log("Anomaly detected! Taking action!");
                objectRenderer.material = anomalyMaterial; // Change material to indicate anomaly
            }
            else
            {
                objectRenderer.material = normalMaterial; // Reset to normal material
            }
        } 
        catch (IOException e) 
        {
            Debug.LogError("IO exception: " + e.Message);
        }
    }

    void OnAlicationQuit()
    {
        writer?.Close();
        reader?.Close();
        client?.Close(); // Close the connection when the application quits
        Debug.Log("Connection closed.");
    }

}
