using UnityEngine;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Concurrent;

public class NetworkManager : PersistentSingleton<NetworkManager>
{
    [Header("Destino (a quién le envío)")]
    public string destinoIP = "192.168.1.50"; // IP del OTRO dispositivo (PC si estoy en Quest, o viceversa)
    public int destinoPuerto = 5056;

    [Header("Escucha (en qué puerto recibo)")]
    public int puertoEscucha = 5056;

    private UdpClient clienteEnvio;
    private UdpClient clienteEscucha;
    private Thread hiloEscucha;
    private bool escuchando = false;
    private ConcurrentQueue<string> mensajesRecibidos = new ConcurrentQueue<string>();

    public bool IsConnected { get; private set; } = false;

    public event Action<string> OnConfigRecibido;
    public event Action<string> OnResultadoRecibido;
     public event Action OnAckRecibido;

    private const string PREFIJO_CONFIG = "CONFIG:";
    private const string PREFIJO_RESULTADO = "RESULTADO:";
    private const string PREFIJO_ACK = "ACK_CONFIG:";
    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        IniciarCliente();
        IniciarEscucha();
    }

    void IniciarCliente()
    {
        try
        {
            clienteEnvio = new UdpClient();
            IsConnected = true;
            Debug.Log("[NetworkManager] Cliente UDP listo para enviar.");
        }
        catch (Exception e)
        {
            Debug.LogError("[NetworkManager] Error al iniciar cliente UDP: " + e.Message);
            IsConnected = false;
        }
    }

    void IniciarEscucha()
    {
        hiloEscucha = new Thread(() =>
        {
            try
            {
                clienteEscucha = new UdpClient(puertoEscucha);
                escuchando = true;
                Debug.Log($"[NetworkManager] Escuchando en puerto {puertoEscucha}...");

                while (escuchando)
                {
                    IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                    byte[] datos = clienteEscucha.Receive(ref remoteEP);
                    string mensaje = Encoding.UTF8.GetString(datos);
                    mensajesRecibidos.Enqueue(mensaje);
                }
            }
            catch (Exception e)
            {
                if (escuchando) // evita loguear el error esperado al cerrar el socket con OnApplicationQuit
                    Debug.LogError("[NetworkManager] Error en escucha UDP: " + e.Message);
            }
        });
        hiloEscucha.IsBackground = true;
        hiloEscucha.Start();
    }

    void Update()
    {
        while (mensajesRecibidos.TryDequeue(out string mensaje))
        {
            ProcesarMensaje(mensaje);
        }
    }
    public void EnviarAck()
    {
        Enviar(PREFIJO_ACK + "ok");
    }
    void ProcesarMensaje(string mensaje)
    {
        if (mensaje.StartsWith(PREFIJO_CONFIG))
        {
            string json = mensaje.Substring(PREFIJO_CONFIG.Length);
            OnConfigRecibido?.Invoke(json);
        }
        else if (mensaje.StartsWith(PREFIJO_RESULTADO))
        {
            string json = mensaje.Substring(PREFIJO_RESULTADO.Length);
            OnResultadoRecibido?.Invoke(json);
        }
        else if (mensaje.StartsWith(PREFIJO_ACK))
        {
            OnAckRecibido?.Invoke();
        }
        else
        {
            Debug.LogWarning("[NetworkManager] Mensaje recibido sin prefijo reconocido: " + mensaje);
        }
    }

    // ---------- ENVÍO ----------

    public void EnviarConfig(SessionConfig config)
    {
        string json = JsonUtility.ToJson(config);
        Enviar(PREFIJO_CONFIG + json);
    }

    public void EnviarResultado(SesionData sesion)
    {
        string json = JsonUtility.ToJson(sesion);
        Enviar(PREFIJO_RESULTADO + json);
    }

    void Enviar(string mensaje)
    {
        if (clienteEnvio == null) return;
        try
        {
            byte[] datos = Encoding.UTF8.GetBytes(mensaje);
            clienteEnvio.Send(datos, datos.Length, destinoIP, destinoPuerto);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[NetworkManager] Error al enviar: " + e.Message);
        }
    }

    void OnApplicationQuit()
    {
        escuchando = false;
        clienteEnvio?.Close();
        clienteEscucha?.Close();
        hiloEscucha?.Abort();
    }
}