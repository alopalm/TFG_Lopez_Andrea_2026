using UnityEngine;

public class SessionConfigReceiver : MonoBehaviour
{
    void OnEnable()
    {
        NetworkManager.Instance.OnConfigRecibido += ManejarConfigRecibida;
    }

    void OnDisable()
    {
        if (NetworkManager.Instance != null)
            NetworkManager.Instance.OnConfigRecibido -= ManejarConfigRecibida;
    }

    void ManejarConfigRecibida(string json)
    {
        SessionConfig config = JsonUtility.FromJson<SessionConfig>(json);
        SessionManager.Instance.CurrentConfig = config;
        Debug.Log($"[SessionConfigReceiver] Config recibida para: {config.PatientName}");

        NetworkManager.Instance.EnviarAck(); 
    }
}