using UnityEngine;
using UnityEngine.InputSystem;

public class EmergencyStopController : MonoBehaviour
{
    public UDPPositionSender udpSender;
    public GameObject overlayEmergencia;

    [Header("Botón paciente - un solo toque")]
    public InputActionReference botonEmergenciaPaciente; // X del controller

    [Header("Control terapeuta - hombre muerto")]
    public InputActionReference botonHabilitarTerapeuta; // pedal o botón externo

    private bool terapeutaHabilitando = false;

    void OnEnable()
    {
        botonEmergenciaPaciente.action.performed += ctx => DetenerEmergencia();
        botonEmergenciaPaciente.action.Enable();

        botonHabilitarTerapeuta.action.started += ctx => terapeutaHabilitando = true;
        botonHabilitarTerapeuta.action.canceled += ctx => SoltarHabilitacionTerapeuta();
        botonHabilitarTerapeuta.action.Enable();
    }

    void OnDisable()
    {
        botonEmergenciaPaciente.action.Disable();
        botonHabilitarTerapeuta.action.Disable();
    }

    void Update()
    {
        // El envío al robot solo está activo si el terapeuta sostiene el botón Y no hay emergencia activa
        udpSender.envioActivo = terapeutaHabilitando && !overlayEmergencia.activeSelf;
    }

    void SoltarHabilitacionTerapeuta()
    {
        terapeutaHabilitando = false;
        udpSender.envioActivo = false;
        udpSender.EnviarComandoParada(); // detención inmediata al soltar, no solo "dejar de enviar"
    }

    public void DetenerEmergencia()
    {
        udpSender.envioActivo = false;
        udpSender.EnviarComandoParada();
        Time.timeScale = 0f;
        overlayEmergencia.SetActive(true);
        Debug.Log("[EMERGENCIA] Parada activada por botón del paciente");
    }
}