using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class TherapistSetupXRUI : MonoBehaviour
{
    [Header("Panel condicional ColorSort")]
    public GameObject panelParametrosColorSort;

    [Header("Grupos visuales (feedback de selección)")]
    public SelectableButtonGroup grupoEjercicio;
    public SelectableButtonGroup grupoDificultad;
    public SelectableButtonGroup grupoTotalObjects;
    public SelectableButtonGroup grupoLadoAfectado;
    public SelectableButtonGroup grupoModoTerapia;
    public SelectableButtonGroup grupoDuracion;

    [Header("Datos del paciente")]
    public TMP_InputField inputPatientId;

    private bool affectedLeftSide = true;
    private bool robotEnabled = false;
    private string therapyMode = "VisualOnly";
    private int durationMin = 10;
    private string selectedExercise = "ColorSort";
    private int difficulty = 1;
    private int totalObjects = 8;

    private void Start()
    {
        grupoEjercicio.MarcarSeleccionado(0);
        panelParametrosColorSort.SetActive(true);
        grupoDificultad.MarcarSeleccionado(0);
        grupoTotalObjects.MarcarSeleccionado(1);
        grupoLadoAfectado.MarcarSeleccionado(0);
        grupoModoTerapia.MarcarSeleccionado(0);
        grupoDuracion.MarcarSeleccionado(1);
    }

    public void SetExerciseColorSort()
    {
        selectedExercise = "ColorSort";
        grupoEjercicio.MarcarSeleccionado(0);
        panelParametrosColorSort.SetActive(true);
    }

    public void SetAffectedLeft() { affectedLeftSide = true; grupoLadoAfectado.MarcarSeleccionado(0); }
    public void SetAffectedRight() { affectedLeftSide = false; grupoLadoAfectado.MarcarSeleccionado(1); }

    public void SetVisualOnly() { therapyMode = "VisualOnly"; grupoModoTerapia.MarcarSeleccionado(0); }
    public void SetRobotAssist() { therapyMode = "RobotAssist"; grupoModoTerapia.MarcarSeleccionado(1); }

    public void SetDuration5() { durationMin = 5; grupoDuracion.MarcarSeleccionado(0); }
    public void SetDuration10() { durationMin = 10; grupoDuracion.MarcarSeleccionado(1); }
    public void SetDuration15() { durationMin = 15; grupoDuracion.MarcarSeleccionado(2); }

    public void SetDifficultyEasy() { difficulty = 1; grupoDificultad.MarcarSeleccionado(0); }
    public void SetDifficultyMedium() { difficulty = 2; grupoDificultad.MarcarSeleccionado(1); }
    public void SetDifficultyHard() { difficulty = 3; grupoDificultad.MarcarSeleccionado(2); }

    public void SetTotalObjects6() { totalObjects = 6; grupoTotalObjects.MarcarSeleccionado(0); }
    public void SetTotalObjects8() { totalObjects = 8; grupoTotalObjects.MarcarSeleccionado(1); }
    public void SetTotalObjects10() { totalObjects = 10; grupoTotalObjects.MarcarSeleccionado(2); }

    public void StartSession()
    {
        if (SessionManager.Instance == null)
        {
            Debug.LogWarning("SessionManager no encontrado — creando uno nuevo (fallback).");
            GameObject go = new GameObject("SessionManager");
            go.AddComponent<SessionManager>();
        }

        if (string.IsNullOrWhiteSpace(inputPatientId.text))
        {
            Debug.LogWarning("Ingresa un ID de paciente antes de continuar.");
            return;
        }

        SessionConfig config = SessionManager.Instance.CurrentConfig;
        config.PatientId = inputPatientId.text.Trim().Replace(" ", "_").ToLower();
        config.PatientName = inputPatientId.text.Trim();
        config.SelectedExercise = selectedExercise;
        config.affectedLeftSide = affectedLeftSide;
        config.robotEnabled = (therapyMode == "RobotAssist");
        config.sessionDurationMin = durationMin;
        config.TherapyMode = therapyMode;
        config.TotalObjects = totalObjects;
        config.Difficulty = difficulty;

        if (NetworkManager.Instance != null)
            NetworkManager.Instance.EnviarConfig(config);

        SceneManager.LoadScene("02_session_calibration");
    }
}