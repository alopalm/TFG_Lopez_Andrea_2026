using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProgresoUI : MonoBehaviour
{
    public Slider barraProgreso;
    public TextMeshProUGUI textoContador;
    public TextMeshProUGUI textoInstruccion;

    public void ActualizarProgreso(int actuales, int total, string colorObjetivo)
    {
        barraProgreso.value = (float)actuales / total;
        textoContador.text = $"{actuales}/{total}";
        textoInstruccion.text = $"Coloca el objeto {colorObjetivo} en la caja {colorObjetivo}";
    }
}