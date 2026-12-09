using UnityEngine;
using System.IO.Ports;

public class ArduinoCle : MonoBehaviour
{
    public string portCom = "COM3";   // à adapter (voir plus bas)
    public int baud = 9600;
    public float distanceMax = 20f;   // au-delà, la LED est éteinte

    private SerialPort port;
    private GameObject cle;
    private byte dernierNiveau = 255;

    void Start()
    {
        cle = GameObject.FindWithTag("Cle");

        try
        {
            port = new SerialPort(portCom, baud);
            port.Open();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Arduino non connecté : " + e.Message);
        }
    }

    void Update()
    {
        if (port == null || !port.IsOpen) return;

        byte niveau = 0; // 0 = LED éteinte

        // Si la clé existe encore, on calcule la proximité
        if (cle != null)
        {
            float distance = Vector3.Distance(transform.position, cle.transform.position);
            float proximite = 1f - Mathf.Clamp01(distance / distanceMax);
            niveau = (byte)Mathf.RoundToInt(proximite * 255f);
        }

        // On n'envoie que si la valeur change
        if (niveau != dernierNiveau)
        {
            port.Write(new byte[] { niveau }, 0, 1);
            dernierNiveau = niveau;
        }
    }

    void OnDestroy()
    {
        if (port != null && port.IsOpen)
        {
            port.Write(new byte[] { 0 }, 0, 1);
            port.Close();
        }
    }
}