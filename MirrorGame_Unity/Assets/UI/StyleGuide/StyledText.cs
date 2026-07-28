using UnityEngine;
using TMPro;

public enum TipoTexto { Titulo, Subtitulo, Body, Secundario }

[RequireComponent(typeof(TextMeshProUGUI))]
public class StyledText : MonoBehaviour
{
    public TherapyUIStyle estilo;
    public TipoTexto tipo = TipoTexto.Body;
    public bool usarColorSobreOscuro = false;

    void OnEnable()
    {
        AplicarEstilo();
    }

    [ContextMenu("Aplicar Estilo Ahora")]
    public void AplicarEstilo()
    {
        if (estilo == null) return;

        TextMeshProUGUI texto = GetComponent<TextMeshProUGUI>();

        if (estilo.fuentePrincipal != null)
            texto.font = estilo.fuentePrincipal;

        texto.color = usarColorSobreOscuro ? estilo.textoSobreOscuro :
                      (tipo == TipoTexto.Secundario ? estilo.textoSecundario : estilo.textoPrincipal);

        switch (tipo)
        {
            case TipoTexto.Titulo: texto.fontSize = estilo.tamanoTitulo; texto.fontStyle = FontStyles.Bold; break;
            case TipoTexto.Subtitulo: texto.fontSize = estilo.tamanoSubtitulo; texto.fontStyle = FontStyles.Normal; break;
            case TipoTexto.Body: texto.fontSize = estilo.tamanoBody; texto.fontStyle = FontStyles.Normal; break;
            case TipoTexto.Secundario: texto.fontSize = estilo.tamanoSecundario; texto.fontStyle = FontStyles.Normal; break;
        }
    }
}