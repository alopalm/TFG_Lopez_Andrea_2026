using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

/// <summary>
/// BootController exclusivo para el build de QUEST (Android).
/// Muestra una barra de carga simulada y luego pasa automáticamente
/// a la escena de calibración/sesión del paciente, sin botón.
/// </summary>
public class BootController_Quest : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI textoEstado;
    public TextMeshProUGUI textoSubtexto;
    public Slider barraCarga;

    [Header("Configuración")]
    public float duracionCargaSimulada = 2.5f;
    public float esperaAntesDeCambiarEscena = 0.5f;

    [Header("Escena destino")]
    public string escenaSiguientePaciente = "02_SessionCalibration";

    void Start()
    {
        StartCoroutine(SecuenciaCarga());
    }

    IEnumerator SecuenciaCarga()
    {
        InicializarSistemas();

        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < duracionCargaSimulada)
        {
            tiempoTranscurrido += Time.deltaTime;
            if (barraCarga != null)
                barraCarga.value = Mathf.Clamp01(tiempoTranscurrido / duracionCargaSimulada);
            yield return null;
        }
        if (barraCarga != null)
            barraCarga.value = 1f;

        if (textoEstado != null)
            textoEstado.text = "Entorno listo";
        if (textoSubtexto != null)
            textoSubtexto.text = "Iniciando sesión...";

        yield return new WaitForSeconds(esperaAntesDeCambiarEscena);

        SceneManager.LoadScene(escenaSiguientePaciente);
    }

    void InicializarSistemas()
    {
        bool appOk = AppManager.Instance != null && AppManager.Instance.IsInitialized;
        bool networkOk = NetworkManager.Instance != null && NetworkManager.Instance.IsConnected;
        bool sessionOk = SessionManager.Instance != null;

        if (appOk)
            Debug.Log("[Boot-Quest] AppManager inicializado correctamente.");
        else
            Debug.LogWarning("[Boot-Quest] AppManager no encontrado o no inicializado.");

        if (networkOk)
            Debug.Log("[Boot-Quest] NetworkManager conectado correctamente.");
        else
            Debug.LogWarning("[Boot-Quest] NetworkManager no conectado — verifica IP/puerto configurados.");

        if (sessionOk)
            Debug.Log("[Boot-Quest] SessionManager listo.");
        else
            Debug.LogWarning("[Boot-Quest] SessionManager no encontrado en la escena.");
    }
}
