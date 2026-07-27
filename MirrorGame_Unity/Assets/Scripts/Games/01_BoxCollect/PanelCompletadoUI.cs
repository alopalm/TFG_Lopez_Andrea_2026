using UnityEngine;
using TMPro;

public class PanelCompletadoUI : MonoBehaviour
{
    public GameObject panelEjercicio;      // PanelFondo
    public GameObject panelCompletado;     // PanelCompletado

    public TextMeshProUGUI textoAciertos;
    public TextMeshProUGUI textoTiempo;

    public void MostrarCompletado(int aciertos, int total, float tiempoSegundos)
    {
        panelEjercicio.SetActive(false);
        panelCompletado.SetActive(true);

        textoAciertos.text = $"Aciertos: {aciertos}/{total}";
        int minutos = Mathf.FloorToInt(tiempoSegundos / 60);
        int segundos = Mathf.FloorToInt(tiempoSegundos % 60);
        textoTiempo.text = $"Tiempo: {minutos}:{segundos:00}";

        MetricsManager.Instance.FinalizarSesion(); // guarda métricas automáticamente al completar
    }

    public void OnClickContinuar()
    {
        panelCompletado.SetActive(false);
        // Aquí decides: volver al menú, cargar siguiente nivel, etc.
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuPrincipal");
    }
}