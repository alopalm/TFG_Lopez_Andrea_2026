using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TutorialController : MonoBehaviour
{
    [Header("Referencias")]
    public ColorSortExerciseManager exerciseManager;

    [Header("UI")]
    public TextMeshProUGUI textoInstruccionTarea;
    public GameObject botonEmpezarTerapia;

    [Header("Escena siguiente")]
    public string escenaEjercicio = "04_therapy_colorSort";

    private int aciertosPractica = 0;

    public void OnObjetoClasificado(bool acierto)
    {
        if (acierto)
        {
            aciertosPractica++;

            int totalNecesario = exerciseManager.blueCount + exerciseManager.orangeCount;

            if (aciertosPractica >= totalNecesario)
            {
                textoInstruccionTarea.text = "¡Muy bien! Ya puedes empezar la terapia real";
                botonEmpezarTerapia.SetActive(true);
            }
            else
            {
                textoInstruccionTarea.text = "¡Correcto! Prueba con el siguiente objeto";
            }
        }
        else
        {
            textoInstruccionTarea.text = "Casi — inténtalo de nuevo con la caja correcta";
        }
    }

    public void OnClickEmpezarTerapia()
    {
        SceneManager.LoadScene(escenaEjercicio);
    }
}