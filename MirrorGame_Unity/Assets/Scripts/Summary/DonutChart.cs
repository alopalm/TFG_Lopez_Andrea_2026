using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DonutChart : MonoBehaviour
{
    public Image fillAciertos; // Image Type: Filled, Fill Method: Radial 360
    public Image fillErrores;
    public TextMeshProUGUI textoCentro;

    public void Configurar(int aciertos, int errores)
    {
        int total = aciertos + errores;
        if (total == 0) return;

        float proporcionAciertos = (float)aciertos / total;

        fillAciertos.fillAmount = proporcionAciertos;
        fillErrores.fillAmount = 1f; // el fondo rojo cubre el 100%, el verde se dibuja encima

        textoCentro.text = $"{Mathf.RoundToInt(proporcionAciertos * 100)}%";
    }
}