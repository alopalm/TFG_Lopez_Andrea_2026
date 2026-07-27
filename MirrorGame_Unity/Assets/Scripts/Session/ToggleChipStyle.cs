using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleChipStyle : MonoBehaviour
{
    public Image fondo;
    public Color colorSeleccionado = new Color(0.435f, 0.659f, 0.863f); // #6FA8DC
    public Color colorNoSeleccionado = new Color(0.910f, 0.906f, 0.898f); // gris claro

    private Toggle toggle;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(ActualizarVisual);
        ActualizarVisual(toggle.isOn);
    }

    void ActualizarVisual(bool seleccionado)
    {
        fondo.color = seleccionado ? colorSeleccionado : colorNoSeleccionado;
    }
}