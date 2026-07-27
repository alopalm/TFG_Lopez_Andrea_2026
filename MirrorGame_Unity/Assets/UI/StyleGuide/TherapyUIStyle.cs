using UnityEngine;

[CreateAssetMenu(fileName = "TherapyUIStyle", menuName = "Terapia/UI Style Guide")]
public class TherapyUIStyle : ScriptableObject
{
    [Header("Colores base")]
    public Color fondoCrema = new Color(0.961f, 0.937f, 0.902f);
    public Color fondoBlanco = new Color(1f, 1f, 1f);

    [Header("Textos")]
    public Color textoPrincipal = new Color(0.290f, 0.290f, 0.290f);
    public Color textoSecundario = new Color(0.541f, 0.541f, 0.541f);
    public Color textoSobreOscuro = new Color(0.992f, 0.984f, 0.969f);

    [Header("Acciones - Positivo/Continuar")]
    public Color positivoNormal = new Color(0.373f, 0.784f, 0.663f);
    public Color positivoHighlighted = new Color(0.435f, 0.780f, 0.604f);
    public Color positivoPressed = new Color(0.298f, 0.639f, 0.467f);

    [Header("Acciones - Neutro/Navegación")]
    public Color neutroNormal = new Color(0.722f, 0.659f, 0.533f);
    public Color neutroHighlighted = new Color(0.776f, 0.722f, 0.588f);
    public Color neutroPressed = new Color(0.651f, 0.592f, 0.435f);

    [Header("Acciones - Alerta/Salir")]
    public Color alertaNormal = new Color(0.851f, 0.788f, 0.788f);
    public Color alertaHighlighted = new Color(0.890f, 0.835f, 0.835f);
    public Color alertaPressed = new Color(0.780f, 0.702f, 0.702f);

    [Header("Categorías de clasificación")]
    public Color categoriaAzul = new Color(0.435f, 0.659f, 0.863f);
    public Color categoriaRoja = new Color(0.878f, 0.545f, 0.545f);

    [Header("Barra de progreso")]
    public Color progresoFill = new Color(0.373f, 0.784f, 0.663f);
    public Color progresoCompleto = new Color(0.373f, 0.722f, 0.541f);
    public Color progresoFondo = new Color(0.878f, 0.863f, 0.827f);

    [Header("Tipografía")]
    public TMPro.TMP_FontAsset fuentePrincipal;
    public float tamanoTitulo = 34f;
    public float tamanoSubtitulo = 22f;
    public float tamanoBody = 24f;
    public float tamanoSecundario = 18f;

    [Header("Esquinas y bordes")]
    public Sprite spritePanelRedondeado;
    public Sprite spriteBotonRedondeado;
}