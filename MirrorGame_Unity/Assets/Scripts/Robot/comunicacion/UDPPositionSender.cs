using UnityEngine;
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Globalization;

public class UDPPositionSender : MonoBehaviour
{
    [Header("Configuración de Red")]
    public string ipServidor = "192.168.1.102";
    public int puerto = 5005;
    
    [Tooltip("Frecuencia de envío de paquetes de red a ROS.")]
    [Range(10, 90)]
    public int frecuenciaEnvio = 50;

    [Header("Target Tracking")]
    [Tooltip("Arrastra aquí tu objeto 'mirroredHandTarget' (la bola).")]
    public Transform targetPosicion;

    [Tooltip("El mismo Transform de referencia (pecho/bodyCenter) que usa tu script de Mirror. Necesario para calcular la posición correctamente sin importar cómo esté parentado el target.")]
    public Transform mirrorPlaneRoot;

    [Header("Límites Reales del Niryo Ned 2 (ROS)")]
    public float minX_Robot = 0.12f;  public float maxX_Robot = 0.32f;
    public float minY_Robot = -0.15f; public float maxY_Robot = 0.15f;
    public float minZ_Robot = 0.16f;  public float maxZ_Robot = 0.35f;

    [Header("Rangos del Cubo de Unity (Sincronizados con MirrorController)")]
    public float minX_Uni = -0.40f;   public float maxX_Uni = 0.40f;
    public float minY_Uni = -0.30f;   public float maxY_Uni = 0.40f;
    public float minZ_Uni = 0.25f;    public float maxZ_Uni = 0.80f;

    private UdpClient clienteUdp;
    private IPEndPoint puntoFinal;
    
    private float intervaloEnvio;
    private float tiempoUltimoEnvio = 0f;
    public bool envioActivo = true;

    private static readonly CultureInfo INV = CultureInfo.InvariantCulture;

    void Start()
    {
       
        if (SessionManager.Instance != null)
        {
            var c = SessionManager.Instance.CurrentConfig;
            minX_Uni = c.calMinX;
            maxX_Uni = c.calMaxX;
            minY_Uni = c.calMinY;
            maxY_Uni = c.calMaxY;
            minZ_Uni = c.calMinZ;
            maxZ_Uni = c.calMaxZ;
        }
        if (targetPosicion == null)
            targetPosicion = transform;

        if (mirrorPlaneRoot == null)
            Debug.LogWarning("[UDPSender] mirrorPlaneRoot no asignado — se usará localPosition directo, verifica que targetPosicion esté parentado correctamente.");

        intervaloEnvio = 1f / frecuenciaEnvio;

        try
        {
            clienteUdp = new UdpClient();
            puntoFinal = new IPEndPoint(IPAddress.Parse(ipServidor), puerto);
            Debug.Log($"[UDPSender] Conectado a la red UDP del Niryo -> {ipServidor}:{puerto}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[UDPSender] Error al abrir socket UDP: {e.Message}");
        }
    }

    void FixedUpdate()
    {
        if (Time.time - tiempoUltimoEnvio >= intervaloEnvio)
        {
            EnviarDatosTeleoperacion();
            tiempoUltimoEnvio = Time.time;
        }
    }

    void EnviarDatosTeleoperacion()
    {
        if (!envioActivo || clienteUdp == null || targetPosicion == null) return;

        try
        {
            // Si tenemos mirrorPlaneRoot, calculamos explícitamente respecto a él.
            // Si no, caemos al comportamiento anterior (localPosition directo).
            Vector3 posUnity;
            Quaternion rotUnity;

            if (mirrorPlaneRoot != null)
            {
                posUnity = mirrorPlaneRoot.InverseTransformPoint(targetPosicion.position);
                rotUnity = Quaternion.Inverse(mirrorPlaneRoot.rotation) * targetPosicion.rotation;
            }
            else
            {
                posUnity = targetPosicion.localPosition;
                rotUnity = targetPosicion.localRotation;
            }

            float robotX = Mathf.Clamp(MapRange(posUnity.z, minZ_Uni, maxZ_Uni, minX_Robot, maxX_Robot), minX_Robot, maxX_Robot);
            float robotY = Mathf.Clamp(MapRange(posUnity.x, minX_Uni, maxX_Uni, minY_Robot, maxY_Robot), minY_Robot, maxY_Robot);
            float robotZ = Mathf.Clamp(MapRange(posUnity.y, minY_Uni, maxY_Uni, minZ_Robot, maxZ_Robot), minZ_Robot, maxZ_Robot);

            Vector3 euler = rotUnity.eulerAngles;
            float rosRoll  = euler.z;  
            float rosPitch = euler.x;  
            float rosYaw   = euler.y;  
            Quaternion rotROS = Quaternion.Euler(rosPitch, rosYaw, rosRoll);

            string mensaje = string.Format(INV,
                "{0:F4},{1:F4},{2:F4},{3:F4},{4:F4},{5:F4},{6:F4}", 
                robotX, robotY, robotZ, 
                rotROS.x, rotROS.y, rotROS.z, rotROS.w
            );

            byte[] datos = Encoding.UTF8.GetBytes(mensaje);
            clienteUdp.BeginSend(datos, datos.Length, puntoFinal, null, null);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[UDPSender] Error de transmisión: " + e.Message);
        }
    }

    private float MapRange(float value, float fromSource, float toSource, float fromTarget, float toTarget)
    {
        if (Mathf.Approximately(toSource, fromSource)) return fromTarget;
        return fromTarget + (value - fromSource) * (toTarget - fromTarget) / (toSource - fromSource);
    }

    public void EnviarComandoParada()
    {
        if (clienteUdp == null) return;
        string mensajeStop = "STOP";
        byte[] datos = Encoding.UTF8.GetBytes(mensajeStop);
        clienteUdp.BeginSend(datos, datos.Length, puntoFinal, null, null);
    }

    void OnApplicationQuit()
    {
        if (clienteUdp != null) clienteUdp.Close();
    }
}