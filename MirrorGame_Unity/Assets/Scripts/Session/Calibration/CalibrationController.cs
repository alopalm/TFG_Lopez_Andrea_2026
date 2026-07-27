using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class CalibrationController : MonoBehaviour
{
    [Header("Referencias de escena")]
    public Transform chestAnchor;
    public Transform leftHandVRTarget; // mano sana (source del mirror)


    [Header("UI")]
    public TextMeshProUGUI textoInstruccion;
    public TextMeshProUGUI textoPaso;
    public Slider barraProgreso;
    public Button botonConfirmar;
    public TextMeshProUGUI textoBoton;

    [Header("Escena siguiente")]
    public string escenaEjercicio = "03_therapy_play";

    private int pasoActual = 0;
    private const int totalPasos = 3;

    private float minX, maxX, minY, maxY, minZ, maxZ;

    void Start()
    {
        if (SessionManager.Instance == null || string.IsNullOrEmpty(SessionManager.Instance.CurrentConfig.PatientId))
        {
            textoInstruccion.text = "Esperando configuración del terapeuta...";
            botonConfirmar.gameObject.SetActive(false);

            NetworkManager.Instance.OnConfigRecibido += OnConfigListo;
        }
        else
        {
            MostrarPaso(0);
        }
    }

    void OnConfigListo(string json)
    {
        NetworkManager.Instance.OnConfigRecibido -= OnConfigListo;
        botonConfirmar.gameObject.SetActive(true);
        MostrarPaso(0);
    }

    void OnDestroy()
    {
        if (NetworkManager.Instance != null)
            NetworkManager.Instance.OnConfigRecibido -= OnConfigListo;
    }
    void MostrarPaso(int paso)
    {
        pasoActual = paso;
        barraProgreso.value = (float)paso / totalPasos;
        textoPaso.text = $"Paso {paso + 1} de {totalPasos}";

        switch (paso)
        {
            case 0:
                textoInstruccion.text = "Mantente en una postura cómoda, mirando al frente";
                textoBoton.text = "Confirmar postura";
                break;
            case 1:
                textoInstruccion.text = "Estira el brazo sano hacia adelante, lo más lejos que puedas";
                textoBoton.text = "Confirmar alcance máximo";
                break;
            case 2:
                textoInstruccion.text = "Ahora relaja el brazo cerca del cuerpo";
                textoBoton.text = "Confirmar posición cercana";
                break;
        }
    }

    public void OnClickConfirmarPaso()
    {
        Vector3 posLocal = chestAnchor.InverseTransformPoint(leftHandVRTarget.position);

        switch (pasoActual)
        {
            case 0:
                // Postura neutra: usamos esto como referencia de centro, no hace falta guardar rango aún
                break;
            case 1:
                // Alcance máximo: define maxZ, y aproxima min/maxX, min/maxY
                maxZ = posLocal.z;
                maxX = Mathf.Abs(posLocal.x) + 0.1f; // margen de seguridad
                minX = -maxX;
                maxY = posLocal.y + 0.1f;
                break;
            case 2:
                // Posición cercana: define minZ
                minZ = posLocal.z;
                minY = posLocal.y - 0.1f;
                break;
        }

        if (pasoActual < totalPasos - 1)
        {
            MostrarPaso(pasoActual + 1);
        }
        else
        {
            FinalizarCalibracion();
        }
    }

    void FinalizarCalibracion()
    {
        var config = SessionManager.Instance.CurrentConfig;
        config.calMinX = minX;
        config.calMaxX = maxX;
        config.calMinY = minY;
        config.calMaxY = maxY;
        config.calMinZ = minZ;
        config.calMaxZ = maxZ;
        config.calibrationCompleted = true;

        textoInstruccion.text = "Calibración completada";
        textoBoton.text = "Comenzar terapia";

        botonConfirmar.onClick.RemoveAllListeners();
        botonConfirmar.onClick.AddListener(IniciarEjercicio);
    }

    void IniciarEjercicio()
    {
        MetricsManager.Instance?.IniciarSesion();
        SceneManager.LoadScene(escenaEjercicio);
    }
}