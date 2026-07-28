using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

/// <summary>
/// BootController exclusivo para el build del TERAPEUTA (Windows/Mac/Linux).
/// Muestra una barra de carga simulada y luego un botón "Continuar"
/// que lleva a la escena de configuración del terapeuta.
/// </summary>
public class BootController_Terapeuta : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI textoEstado;
    public TextMeshProUGUI textoSubtexto;
    public Slider barraCarga;
    public GameObject botonContinuar;

    [Header("Configuración")]
    public float duracionCargaSimulada = 2.5f;

    [Header("Escena destino")]
    public string escenaSiguienteTerapeuta = "01_TherapistSetup";

    void Start()
    {
        if (botonContinuar != null)
            botonContinuar.SetActive(false);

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
            textoSubtexto.text = "Iniciando...";

        Debug.Log("[Boot-Terapeuta] Carga terminada. Cargando escena automáticamente...");
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("01_TherapistSetup");
    }

    void InicializarSistemas()
    {
        bool appOk = AppManager.Instance != null && AppManager.Instance.IsInitialized;
        bool networkOk = NetworkManager.Instance != null && NetworkManager.Instance.IsConnected;
        bool sessionOk = SessionManager.Instance != null;

        if (appOk)
            Debug.Log("[Boot-Terapeuta] AppManager inicializado correctamente.");
        else
            Debug.LogWarning("[Boot-Terapeuta] AppManager no encontrado o no inicializado.");

        if (networkOk)
            Debug.Log("[Boot-Terapeuta] NetworkManager conectado correctamente.");
        else
            Debug.LogWarning("[Boot-Terapeuta] NetworkManager no conectado — verifica IP/puerto configurados.");

        if (sessionOk)
            Debug.Log("[Boot-Terapeuta] SessionManager listo.");
        else
            Debug.LogWarning("[Boot-Terapeuta] SessionManager no encontrado en la escena.");
    }

    // Conectar este método al OnClick del botón "Continuar" en el Inspector
    public void OnClickContinuar()
    {
        Debug.Log("[Boot-Terapeuta] Botón Continuar pulsado. Cargando escena...");
        SceneManager.LoadScene("01_TherapistSetup");
    }
}