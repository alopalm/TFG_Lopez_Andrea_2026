using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ColorSortExercise_V2 : MonoBehaviour
{
    [Header("Spawn setup")]
    public Transform[] spawnPoints;
    public Transform spawnedObjectsRoot;
    public SortableObject bluePrefab;
    public SortableObject orangePrefab;

    [Header("Gameplay (se sobrescriben desde SessionConfig al iniciar)")]
    [Tooltip("Valores usados solo como fallback si no hay SessionManager (pruebas sueltas en el Editor).")]
    public int blueCount = 2;
    public int orangeCount = 2;

    [Header("Modo tutorial")]
    [Tooltip("Si está activo, ignora SessionConfig.TotalObjects/Difficulty y usa siempre " +
             "1 objeto de cada color, en modo secuencial con resaltado. Marcar SOLO en 03_therapy_play.")]
    public bool esEscenaTutorial = false;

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
    private HashSet<SortableObject> activeObjects = new HashSet<SortableObject>();

    private SortableObject currentObject;
    private int correctCount = 0;
    private int totalToSpawn = 0;
    private Coroutine feedbackRoutine;
    private float tiempoInicioEjercicio;

    private bool modoTodosALaVez = false;
    private bool modoSinResaltado = false;

    void Start()
    {
        StartExercise();
    }

    public void StartExercise()
    {
        ClearSpawnedObjects();

        AplicarConfiguracionSesion();

        correctCount = 0;
        totalToSpawn = blueCount + orangeCount;
        objectQueue.Clear();
        currentObject = null;
        tiempoInicioEjercicio = Time.time;

        if (completePanel != null)
            completePanel.SetActive(false);

        PrepareQueue();

        if (modoTodosALaVez)
            SpawnAllObjects();
        else
            SpawnNextObject();

        SetStatus("Clasifica el objeto por color", defaultStatusColor);
    }

    void AplicarConfiguracionSesion()
    {
        if (esEscenaTutorial)
        {
            blueCount = 1;
            orangeCount = 1;
            modoSinResaltado = false;
            modoTodosALaVez = false;
            return;
        }

        if (SessionManager.Instance != null)
        {
            var config = SessionManager.Instance.CurrentConfig;

            int total = config.TotalObjects;
            blueCount = total / 2;
            orangeCount = total - blueCount; // si es impar, el naranja se lleva el objeto extra

            modoSinResaltado = config.Difficulty >= 2; // Medio y Difícil
            modoTodosALaVez = config.Difficulty >= 3;  // Solo Difícil
        }
        else
        {
            // Fallback: mantiene los valores fijados a mano en el Inspector (pruebas sueltas)
            modoSinResaltado = false;
            modoTodosALaVez = false;
        }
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

    // ---------- MODO SECUENCIAL (Fácil / Medio / Tutorial) ----------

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

    // ---------- MODO TODOS A LA VEZ (Difícil) ----------

    void SpawnAllObjects()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No hay spawn points asignados en ColorSortExerciseManager.");
            return;
        }

        activeObjects.Clear();
        int index = 0;

        while (objectQueue.Count > 0)
        {
            Transform spawnPoint = spawnPoints[index % spawnPoints.Length];
            SortableObject prefab = objectQueue.Dequeue();

            SortableObject instancia = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, spawnedObjectsRoot);
            instancia.startPosition = spawnPoint.position;
            instancia.startRotation = spawnPoint.rotation;
            instancia.scored = false;

            Rigidbody rb = instancia.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = false;
            }

            spawnedObjects.Add(instancia);
            activeObjects.Add(instancia);
            index++;
        }

        currentObject = null;
        HighlightGoal("");
        UpdateProgress();
    }

    void HighlightNextTarget()
    {
        if (modoSinResaltado)
        {
            HighlightGoal("");
            return;
        }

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

        return "izquierda";
    }

    public void RegisterCorrect(SortableObject obj, GoalBox box)
    {
        if (obj == null || obj.scored) return;

        if (!modoTodosALaVez && obj != currentObject) return;
        if (modoTodosALaVez && !activeObjects.Contains(obj)) return;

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

        if (modoTodosALaVez)
            activeObjects.Remove(obj);

        if (correctCount >= totalToSpawn)
        {
            CompleteExercise();
            return;
        }

        if (!modoTodosALaVez)
            SpawnNextObject();
    }

    public void RegisterWrong(SortableObject obj, GoalBox box)
    {
        if (obj == null) return;

        if (!modoTodosALaVez && obj != currentObject) return;
        if (modoTodosALaVez && !activeObjects.Contains(obj)) return;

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
        activeObjects.Clear();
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