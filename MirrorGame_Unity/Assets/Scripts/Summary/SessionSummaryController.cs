using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class SessionSummaryController : MonoBehaviour
{
    public SessionDataLoader loader;
    public DonutChart graficoPrecision;
    public SimpleLineChart graficoTiempoReaccion;
    public SimpleLineChart graficoAmplitud;
    public SimpleLineChart graficoHistorial;
    public TextMeshProUGUI infoPaciente;

    public string idPacienteActual = "paciente01"; // se setea desde la escena anterior

    void Start()
    {
        SesionData sesion = loader.CargarUltimaSesion(idPacienteActual);
        if (sesion == null) return;

        infoPaciente.text = $"Paciente: {sesion.idPaciente} — {sesion.fechaInicio}";

        graficoPrecision.Configurar(sesion.aciertos, sesion.errores);

        List<float> tiemposReaccion = sesion.eventos.Select(e => e.tiempoReaccion).ToList();
        graficoTiempoReaccion.DibujarGrafico(tiemposReaccion, tiemposReaccion.Count > 0 ? tiemposReaccion.Max() : 1f);

        List<float> amplitudes = sesion.muestrasAmplitud.Select(m => m.distanciaZ).ToList();
        graficoAmplitud.DibujarGrafico(amplitudes, amplitudes.Count > 0 ? amplitudes.Max() : 1f);

        // Historial entre sesiones (precisión por sesión)
        SesionData[] historial = loader.CargarHistorialCompleto(idPacienteActual);
        List<float> precisionPorSesion = historial.Select(s => 
            s.totalObjetos > 0 ? (float)s.aciertos / s.totalObjetos * 100f : 0f
        ).ToList();
        graficoHistorial.DibujarGrafico(precisionPorSesion, 100f);
    }

    public void OnClickExportarCSV()
    {
        // El CSV ya se genera automáticamente en MetricsManager.FinalizarSesion()
        // Aquí podrías abrir el explorador de archivos, o mostrar la ruta al terapeuta
        Debug.Log("CSV disponible en: " + Application.persistentDataPath);
    }
        public void OnClickExportarJSON()
    {
        // El CSV ya se genera automáticamente en MetricsManager.FinalizarSesion()
        // Aquí podrías abrir el explorador de archivos, o mostrar la ruta al terapeuta
        Debug.Log("CSV disponible en: " + Application.persistentDataPath);
    }

    public void OnClickVolverMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}