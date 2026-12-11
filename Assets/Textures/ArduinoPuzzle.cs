using System;
using System.Collections.Concurrent;
using System.IO.Ports;
using System.Threading;
using UnityEngine;
using TMPro;

public class ArduinoPuzzle : MonoBehaviour
{
    [Header("Connexion")]
    public string portName = "COM3";   // Mac : /dev/cu.usbmodemXXXX
    public int baudRate = 9600;

    [Header("Énigme : DO RE MI DO MI FA SOL")]
    public int[] solution = { 1, 2, 3, 1, 3, 4, 5 };

    [Header("Affichage (optionnel)")]
    public TMP_Text messageText;
    public string successMessage = "Énigme réussie !";

    private static readonly string[] noteNames = { "DO", "RE", "MI", "FA", "SOL" };

    private SerialPort port;
    private Thread readThread;
    private volatile bool running;

    private readonly ConcurrentQueue<(int, bool)> events = new ConcurrentQueue<(int, bool)>();
    private int progress = 0;
    private bool solved = false;

    void Start()
    {
        if (messageText != null) messageText.text = "";

        try
        {
            port = new SerialPort(portName, baudRate);
            port.ReadTimeout = 100;
            port.Open();
            Debug.Log("Port " + portName + " ouvert.");
        }
        catch (Exception e)
        {
            Debug.LogError("Impossible d'ouvrir " + portName + " : " + e.Message);
            return;
        }

        running = true;
        readThread = new Thread(ReadLoop);
        readThread.Start();
    }

    void ReadLoop()
    {
        while (running)
        {
            try
            {
                string line = port.ReadLine().Trim();   // ex : "P3" ou "R3"
                if (line.Length >= 2 && int.TryParse(line.Substring(1), out int b))
                    events.Enqueue((b, line[0] == 'P'));
            }
            catch (TimeoutException) { }
            catch (Exception e) { Debug.LogWarning(e.Message); }
        }
    }

    void Update()
    {
        while (events.TryDequeue(out var e))
        {
            int button = e.Item1;
            bool pressed = e.Item2;

            if (button < 1 || button > noteNames.Length) continue;

            if (pressed)
            {
                Debug.Log("Appui : " + noteNames[button - 1]);
                if (!solved) OnButtonPressed(button);
            }
        }
    }

    void OnButtonPressed(int button)
    {
        if (button == solution[progress])
        {
            progress++;
            Debug.Log("Bien ! (" + progress + "/" + solution.Length + ")");

            if (progress >= solution.Length)
                Success();
        }
        else
        {
            Debug.Log("Mauvaise note, on recommence.");
            // Si la mauvaise note est un DO, elle compte comme début de la mélodie
            progress = (button == solution[0]) ? 1 : 0;
        }
    }

    void Success()
    {
        solved = true;
        Debug.Log(successMessage);
        if (messageText != null) messageText.text = successMessage;
    }

    void OnDestroy()
    {
        running = false;
        if (readThread != null) readThread.Join();
        if (port != null && port.IsOpen) port.Close();
    }
}