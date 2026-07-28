using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ClasificacionEvento
{
    public int numeroObjeto;
    public string categoriaObjeto;
    public string cajaElegida;
    public bool correcto;
    public float tiempoReaccion;
    public string manoUsada;
    public string timestamp;
}

[Serializable]
public class SesionData
{
    public string idPaciente;
    public string fechaInicio;
    public string fechaFin;
    public int totalObjetos;
    public int aciertos;
    public int errores;
    public float tiempoTotalSesion;
    public List<ClasificacionEvento> eventos = new List<ClasificacionEvento>();
    public List<MuestraAmplitud> muestrasAmplitud = new List<MuestraAmplitud>(); 
}
    [Serializable]
    public class MuestraAmplitud
    {
        public float tiempoSesion;
        public float distanciaX;
        public float distanciaZ;
        public float posX, posY, posZ;
    }

    // Dentro de SesionData, agrega:
public class MetricsManager : MonoBehaviour
{
    public static MetricsManager Instance;
    private bool sesionGuardada = false;
    private SesionData sesionActual;
    private float tiempoInicioSesion;
    private float tiempoUltimoObjeto;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void IniciarSesion()
    {
        sesionGuardada = false;
        sesionActual = new SesionData
        {
            idPaciente = SessionManager.Instance.CurrentConfig.PatientId,
            fechaInicio = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
        tiempoInicioSesion = Time.time;
        tiempoUltimoObjeto = Time.time;
    }

    public void RegistrarEvento(int numeroObjeto, string categoria, string caja, bool correcto, string mano)
    {
        if (sesionActual == null) return;

        float reaccion = Time.time - tiempoUltimoObjeto;
        tiempoUltimoObjeto = Time.time;

        var evento = new ClasificacionEvento
        {
            numeroObjeto = numeroObjeto,
            categoriaObjeto = categoria,
            cajaElegida = caja,
            correcto = correcto,
            tiempoReaccion = reaccion,
            manoUsada = mano,
            timestamp = DateTime.Now.ToString("HH:mm:ss")
        };

        sesionActual.eventos.Add(evento);
        sesionActual.totalObjetos++;
        if (correcto) sesionActual.aciertos++; else sesionActual.errores++;
    }

   // Dentro de MetricsManager, agrega el método:
    public void RegistrarAmplitud(float distanciaX, float distanciaZ, Vector3 posicionLocal)
    {
        if (sesionActual == null) return;

        sesionActual.muestrasAmplitud.Add(new MuestraAmplitud
        {
            tiempoSesion = Time.time - tiempoInicioSesion,
            distanciaX = distanciaX,
            distanciaZ = distanciaZ,
            posX = posicionLocal.x,
            posY = posicionLocal.y,
            posZ = posicionLocal.z
        });
    }

    public void FinalizarSesion()
    {
        if (sesionActual == null || sesionGuardada) return;

        sesionGuardada = true;
        sesionActual.fechaFin = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        sesionActual.tiempoTotalSesion = Time.time - tiempoInicioSesion;

        GuardarJSON();
        GuardarCSV();

        NetworkManager.Instance.EnviarResultado(sesionActual);
    }

    void GuardarJSON()
    {
        string json = JsonUtility.ToJson(sesionActual, true);
        string nombreArchivo = $"sesion_{sesionActual.idPaciente}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
        string ruta = Path.Combine(Application.persistentDataPath, nombreArchivo);
        File.WriteAllText(ruta, json);
        Debug.Log("Métricas guardadas en: " + ruta);
    }

    void GuardarCSV()
    {
        string nombreArchivo = $"sesion_{sesionActual.idPaciente}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        string ruta = Path.Combine(Application.persistentDataPath, nombreArchivo);

        using (StreamWriter sw = new StreamWriter(ruta))
        {
            sw.WriteLine("numeroObjeto,categoria,cajaElegida,correcto,tiempoReaccion,manoUsada,timestamp");
            foreach (var e in sesionActual.eventos)
            {
                sw.WriteLine($"{e.numeroObjeto},{e.categoriaObjeto},{e.cajaElegida},{e.correcto},{e.tiempoReaccion:F2},{e.manoUsada},{e.timestamp}");
            }
        }
        Debug.Log("CSV guardado en: " + ruta);
    }
}