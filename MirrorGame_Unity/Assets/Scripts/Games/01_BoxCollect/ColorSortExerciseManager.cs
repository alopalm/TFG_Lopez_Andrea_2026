using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ColorSortExerciseManager : MonoBehaviour
{
    [Header("Spawn setup")]
    public Transform[] spawnPoints;
    public Transform spawnedObjectsRoot;
    public SortableObject bluePrefab;
    public SortableObject orangePrefab;

    [Header("Gameplay")]
    public int blueCount = 2;
    public int orangeCount = 2;

    [Header("UI")]
    public TMP_Text progressText;
    public TMP_Text statusText;
    public GameObject completePanel;

    [Header("Feedback")]
    public Color defaultStatusColor = Color.white;
    public Color correctStatusColor = Color.green;
    public Color wrongStatusColor = Color.red;
    public float feedbackDuration = 0.8f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip correctClip;
    public AudioClip wrongClip;
    public AudioClip completeClip;

    [Header("Goal Highlight")]
    public Renderer leftGoalRenderer;
    public Renderer rightGoalRenderer;
    public Color goalNormalEmission = Color.black;
    public Color goalHighlightEmission = Color.cyan * 2f;

    [Header("Sistemas externos (opcional según escena)")]
    public TutorialController tutorialController;

    private Queue<SortableObject> objectQueue = new Queue<SortableObject>();
    private List<SortableObject> spawnedObjects = new List<SortableObject>();

    private SortableObject currentObject;
    private int correctCount = 0;
    private int totalToSpawn = 0;
    private Coroutine feedbackRoutine;
    private float tiempoInicioEjercicio;

    void Start()
    {
        StartExercise();
    }

    public void StartExercise()
    {
        ClearSpawnedObjects();

        correctCount = 0;
        totalToSpawn = blueCount + orangeCount;
        objectQueue.Clear();
        currentObject = null;
        tiempoInicioEjercicio = Time.time;

        if (completePanel != null)
            completePanel.SetActive(false);

        PrepareQueue();
        SpawnNextObject();

        SetStatus("Clasifica el objeto por color", defaultStatusColor);
    }

    void PrepareQueue()
    {
        List<SortableObject> tempList = new List<SortableObject>();

        for (int i = 0; i < blueCount; i++)
            tempList.Add(bluePrefab);

        for (int i = 0; i < orangeCount; i++)
            tempList.Add(orangePrefab);

        Shuffle(tempList);

        foreach (var prefab in tempList)
            objectQueue.Enqueue(prefab);
    }

    void SpawnNextObject()
    {
        if (objectQueue.Count == 0)
        {
            currentObject = null;
            HighlightGoal("");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No hay spawn points asignados en ColorSortExerciseManager.");
            return;
        }

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        SortableObject prefab = objectQueue.Dequeue();

        currentObject = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, spawnedObjectsRoot);
        currentObject.startPosition = spawnPoint.position;
        currentObject.startRotation = spawnPoint.rotation;
        currentObject.scored = false;

        Rigidbody rb = currentObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = false;
        }

        spawnedObjects.Add(currentObject);
        HighlightNextTarget();
        UpdateProgress();
    }

    void HighlightNextTarget()
    {
        if (currentObject == null)
        {
            HighlightGoal("");
            return;
        }

        if (currentObject.CompareTag("BlueObject"))
            HighlightGoal("Left");
        else if (currentObject.CompareTag("OrangeObject"))
            HighlightGoal("Right");
        else
            HighlightGoal("");
    }

    void HighlightGoal(string side)
    {
        SetGoalEmission(leftGoalRenderer, side == "Left");
        SetGoalEmission(rightGoalRenderer, side == "Right");
    }

    void SetGoalEmission(Renderer rend, bool enabled)
    {
        if (rend == null) return;

        Material mat = rend.material;

        if (enabled)
        {
            mat.SetColor("_EmissionColor", goalHighlightEmission);
            mat.EnableKeyword("_EMISSION");
        }
        else
        {
            mat.SetColor("_EmissionColor", goalNormalEmission);
            mat.EnableKeyword("_EMISSION");
        }
    }

    string ObtenerManoUsada()
    {
        if (SessionManager.Instance != null)
            return SessionManager.Instance.CurrentConfig.affectedLeftSide ? "izquierda" : "derecha";

        return "izquierda"; // fallback si no hay SessionManager (pruebas sueltas)
    }

    public void RegisterCorrect(SortableObject obj, GoalBox box)
    {
        if (obj == null || obj.scored) return;
        if (obj != currentObject) return;

        obj.scored = true;
        correctCount++;

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        ShowTemporaryStatus("¡Correcto!", correctStatusColor);

        if (audioSource != null && correctClip != null)
            audioSource.PlayOneShot(correctClip);

        string categoria = obj.CompareTag("BlueObject") ? "azul" : "naranja";
        MetricsManager.Instance?.RegistrarEvento(correctCount, categoria, box.name, true, ObtenerManoUsada());

        tutorialController?.OnObjetoClasificado(true);

        UpdateProgress();

        if (correctCount >= totalToSpawn)
        {
            CompleteExercise();
            return;
        }

        SpawnNextObject();
    }

    public void RegisterWrong(SortableObject obj, GoalBox box)
    {
        if (obj == null) return;
        if (obj != currentObject) return;

        ShowTemporaryStatus("Color incorrecto", wrongStatusColor);

        if (audioSource != null && wrongClip != null)
            audioSource.PlayOneShot(wrongClip);

        string categoria = obj.CompareTag("BlueObject") ? "azul" : "naranja";
        MetricsManager.Instance?.RegistrarEvento(correctCount, categoria, box.name, false, ObtenerManoUsada());

        tutorialController?.OnObjetoClasificado(false);
    }

    void CompleteExercise()
    {
        HighlightGoal("");
        SetStatus("Ejercicio completado", correctStatusColor);

        if (audioSource != null && completeClip != null)
            audioSource.PlayOneShot(completeClip);

        if (completePanel != null)
        {
            completePanel.SetActive(true);

            PanelCompletadoUI panelUI = completePanel.GetComponent<PanelCompletadoUI>();
            if (panelUI != null)
            {
                float tiempoTotal = Time.time - tiempoInicioEjercicio;
                panelUI.MostrarCompletado(correctCount, totalToSpawn, tiempoTotal);
            }
        }

        MetricsManager.Instance?.FinalizarSesion();
    }

    public void ResetExercise()
    {
        StartExercise();
    }

    void UpdateProgress()
    {
        if (progressText != null)
            progressText.text = $"Objetos: {correctCount}/{totalToSpawn}";
    }

    void SetStatus(string message, Color color)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.color = color;
        }

        UpdateProgress();
    }

    void ShowTemporaryStatus(string message, Color color)
    {
        if (feedbackRoutine != null)
            StopCoroutine(feedbackRoutine);

        feedbackRoutine = StartCoroutine(TemporaryStatusRoutine(message, color));
    }

    IEnumerator TemporaryStatusRoutine(string message, Color color)
    {
        SetStatus(message, color);
        yield return new WaitForSeconds(feedbackDuration);
        SetStatus("Clasifica el objeto por color", defaultStatusColor);
    }

    void ClearSpawnedObjects()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            if (spawnedObjects[i] != null)
                Destroy(spawnedObjects[i].gameObject);
        }

        spawnedObjects.Clear();
        currentObject = null;
        HighlightGoal("");
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
        }
    }
}