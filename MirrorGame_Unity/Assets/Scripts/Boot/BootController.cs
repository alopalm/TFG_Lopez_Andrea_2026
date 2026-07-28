using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class BootController : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI textoEstado;
    public TextMeshProUGUI textoSubtexto;
    public Slider barraCarga;
    public GameObject botonContinuar;

    [Header("Configuración")]
    public float duracionCargaSimulada = 2.5f; // tiempo mínimo mostrando el loading, aunque cargue más rápido

    [Header("Escenas destino")]
    public string escenaSiguientePaciente = "05_vr_calibration";
    public string escenaSiguienteTerapeuta = "01_therapist_setup";

    private bool esQuest;

    void Start()
    {
        DetectarPlataforma();
        StartCoroutine(SecuenciaCarga());
    }

    void DetectarPlataforma()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        esQuest = true;
#else
        esQuest = false;
#endif
        // Alternativa más explícita si prefieres forzarlo manualmente en vez de por plataforma:
        // esQuest = Application.platform == RuntimePlatform.Android;
    }

    IEnumerator SecuenciaCarga()
    {
        // Inicializar sistemas persistentes ANTES de avanzar
        InicializarSistemas();

        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < duracionCargaSimulada)
        {
            tiempoTranscurrido += Time.deltaTime;
            barraCarga.value = Mathf.Clamp01(tiempoTranscurrido / duracionCargaSimulada);
            yield return null;
        }
        barraCarga.value = 1f;

        if (esQuest)
        {
            textoEstado.text = "Entorno listo";
            textoSubtexto.text = "Iniciando sesión...";
            yield return new WaitForSeconds(0.5f);
            SceneManager.LoadScene(escenaSiguientePaciente);
        }
        else
        {
            textoEstado.text = "Entorno listo";
            textoSubtexto.text = "Presiona continuar para empezar";
            botonContinuar.SetActive(true);
        }
    }

    void InicializarSistemas()
    {
        bool appOk = AppManager.Instance != null && AppManager.Instance.IsInitialized;
        bool networkOk = NetworkManager.Instance != null && NetworkManager.Instance.IsConnected;
        bool sessionOk = SessionManager.Instance != null;

        if (appOk)
            Debug.Log("[Boot] AppManager inicializado correctamente.");
        else
            Debug.LogWarning("[Boot] AppManager no encontrado o no inicializado.");

        if (networkOk)
            Debug.Log("[Boot] NetworkManager conectado correctamente.");
        else
            Debug.LogWarning("[Boot] NetworkManager no conectado — verifica IP/puerto configurados.");

        if (sessionOk)
            Debug.Log("[Boot] SessionManager listo.");
        else
            Debug.LogWarning("[Boot] SessionManager no encontrado en la escena.");
    }

    public void OnClickContinuar()
    {
        SceneManager.LoadScene(escenaSiguienteTerapeuta);
    }
}