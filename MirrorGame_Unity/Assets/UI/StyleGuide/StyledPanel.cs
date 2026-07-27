using UnityEngine;
using UnityEngine.UI;

public class StyledPanel : MonoBehaviour
{
    public TherapyUIStyle estilo;
    public bool usarFondoBlanco = false; // false = crema, true = blanco (para escena del terapeuta)

    void OnEnable()
    {
        AplicarEstilo();
    }

    [ContextMenu("Aplicar Estilo Ahora")]
    public void AplicarEstilo()
    {
        if (estilo == null) return;

        Image img = GetComponent<Image>();
        img.color = usarFondoBlanco ? estilo.fondoBlanco : estilo.fondoCrema;

        if (estilo.spritePanelRedondeado != null)
        {
            img.sprite = estilo.spritePanelRedondeado;
            img.type = Image.Type.Sliced;
        }
    }
}