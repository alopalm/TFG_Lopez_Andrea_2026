
using UnityEngine;
public class SessionConfigController : MonoBehaviour
{
    public TMPro.TMP_InputField inputNombrePaciente;
    public UnityEngine.UI.Slider sliderDificultad;
    public UnityEngine.UI.Slider sliderTotalObjetos;

    public void OnClickIniciarSesion()
    {
        SessionManager.Instance.CurrentConfig.PatientId = inputNombrePaciente.text.Replace(" ", "_").ToLower();
        SessionManager.Instance.CurrentConfig.PatientName = inputNombrePaciente.text;
        SessionManager.Instance.CurrentConfig.TotalObjects = (int)sliderTotalObjetos.value;
        SessionManager.Instance.CurrentConfig.Difficulty = (int)sliderDificultad.value;

        NetworkManager.Instance.EnviarConfig(SessionManager.Instance.CurrentConfig);

        // feedback visual: "Configuración enviada, esperando a que el paciente inicie"
    }
}