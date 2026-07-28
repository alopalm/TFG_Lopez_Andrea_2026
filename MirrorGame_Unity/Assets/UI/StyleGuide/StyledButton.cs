using UnityEngine;
using UnityEngine.UI;

public enum TipoBoton { Positivo, Neutro, Alerta }

[RequireComponent(typeof(Button))]
public class StyledButton : MonoBehaviour
{
    public TherapyUIStyle estilo;
    public TipoBoton tipo = TipoBoton.Neutro;

    void OnEnable()
    {
        AplicarEstilo();
    }

    [ContextMenu("Aplicar Estilo Ahora")]
    public void AplicarEstilo()
    {
        if (estilo == null) return;

        Button boton = GetComponent<Button>();
        ColorBlock colores = boton.colors;

        switch (tipo)
        {
            case TipoBoton.Positivo:
                colores.normalColor = estilo.positivoNormal;
                colores.highlightedColor = estilo.positivoHighlighted;
                colores.pressedColor = estilo.positivoPressed;
                break;
            case TipoBoton.Neutro:
                colores.normalColor = estilo.neutroNormal;
                colores.highlightedColor = estilo.neutroHighlighted;
                colores.pressedColor = estilo.neutroPressed;
                break;
            case TipoBoton.Alerta:
                colores.normalColor = estilo.alertaNormal;
                colores.highlightedColor = estilo.alertaHighlighted;
                colores.pressedColor = estilo.alertaPressed;
                break;
        }

        boton.colors = colores;

        Image img = GetComponent<Image>();
        if (img != null && estilo.spriteBotonRedondeado != null)
        {
            img.sprite = estilo.spriteBotonRedondeado;
            img.type = Image.Type.Sliced;
        }
    }
}