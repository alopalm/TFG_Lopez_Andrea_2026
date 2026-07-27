using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelectableButtonGroup : MonoBehaviour
{
    public Button[] botones;
    public Color colorFondoSeleccionado;
    public Color colorFondoNormal = new Color(0.878f, 0.863f, 0.827f);
    public Color colorTextoSeleccionado = Color.white;
    public Color colorTextoNormal = new Color(0.420f, 0.420f, 0.420f);

    public void MarcarSeleccionado(int indice)
    {
        for (int i = 0; i < botones.Length; i++)
        {
            bool esSeleccionado = (i == indice);

            Image img = botones[i].GetComponent<Image>();
            if (img != null)
                img.color = esSeleccionado ? colorFondoSeleccionado : colorFondoNormal;

            // Neutralizamos el ColorBlock para que NO interfiera con el color de la Image
            var colors = botones[i].colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.95f, 0.95f, 0.95f); // ligerísimo brillo al pasar el mouse
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);     // ligero oscurecimiento al presionar
            colors.selectedColor = Color.white;
            colors.colorMultiplier = 1f;
            botones[i].colors = colors;

            TextMeshProUGUI texto = botones[i].GetComponentInChildren<TextMeshProUGUI>();
            if (texto != null)
                texto.color = esSeleccionado ? colorTextoSeleccionado : colorTextoNormal;
        }
    }
}