using UnityEngine;
using System.IO.Ports;

public class ArduinoCle : MonoBehaviour
{
    public string portCom = "COM3";
    public int baud = 9600;
    public float distanceMax = 20f;
    public float delaiDemarrage = 2f;     // attente après reset de l'Arduino
    public float intervalleEnvoi = 0.05f; // 20 envois/s maximum

    private SerialPort port;
    private GameObject cle;
    private byte dernierNiveau = 255;
    private float prochainEnvoi;

    void Start()
    {
        cle = GameObject.FindWithTag("Cle");

        try
        {
            port = new SerialPort(portCom, baud);
            port.Handshake = Handshake.None;
            port.DtrEnable = true;
            port.RtsEnable = true;
            port.WriteTimeout = 100;
            port.ReadTimeout = 100;
            port.Open();
            prochainEnvoi = Time.time + delaiDemarrage;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Arduino non connecté : " + e.Message);
            port = null;
        }
    }

    void Update()
    {
        if (port == null || !port.IsOpen) return;
        if (Time.time < prochainEnvoi) return;

        byte niveau = 0;
        if (cle != null)
        {
            float distance = Vector3.Distance(transform.position, cle.transform.position);
            float proximite = 1f - Mathf.Clamp01(distance / distanceMax);
            niveau = (byte)Mathf.RoundToInt(proximite * 255f);
        }

        if (niveau != dernierNiveau)
        {
            Envoyer(niveau);
            dernierNiveau = niveau;
            prochainEnvoi = Time.time + intervalleEnvoi;
        }
    }

    void Envoyer(byte valeur)
    {
        try
        {
            port.Write(new byte[] { (byte)'N', valeur }, 0, 1);
        }
        catch (System.TimeoutException)
        {
            Debug.LogWarning("Timeout d'écriture série");
            try { port.DiscardOutBuffer(); } catch { }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Erreur série : " + e.Message);
            Fermer();
        }
    }

    void Fermer()
    {
        try
        {
            if (port != null && port.IsOpen) port.Close();
        }
        catch { }
        port = null;
    }

    void OnDestroy()
    {
        if (port != null && port.IsOpen) Envoyer(0);
        Fermer();
    }
}