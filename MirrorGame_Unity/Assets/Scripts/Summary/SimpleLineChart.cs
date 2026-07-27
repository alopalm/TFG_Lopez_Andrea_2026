using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SimpleLineChart : MonoBehaviour
{
    public RectTransform contenedor;
    public GameObject prefabPuntoLinea; // un Image circular pequeño (10x10)
    public GameObject prefabSegmentoLinea; // un Image delgado (para conectar puntos)
    public Color colorLinea = new Color(0.373f, 0.784f, 0.663f); // #5FB88A

    private List<GameObject> elementosCreados = new List<GameObject>();

    public void DibujarGrafico(List<float> valores, float valorMax)
    {
        LimpiarGrafico();

        if (valores.Count < 2) return;

        float ancho = contenedor.rect.width;
        float alto = contenedor.rect.height;
        float espacioX = ancho / (valores.Count - 1);

        Vector2 puntoAnterior = Vector2.zero;

        for (int i = 0; i < valores.Count; i++)
        {
            float x = i * espacioX;
            float y = (valores[i] / valorMax) * alto;
            Vector2 puntoActual = new Vector2(x, y);

            // Punto
            GameObject punto = Instantiate(prefabPuntoLinea, contenedor);
            punto.GetComponent<RectTransform>().anchoredPosition = puntoActual;
            punto.GetComponent<Image>().color = colorLinea;
            elementosCreados.Add(punto);

            // Segmento conectando con el punto anterior
            if (i > 0)
            {
                GameObject segmento = Instantiate(prefabSegmentoLinea, contenedor);
                RectTransform segRect = segmento.GetComponent<RectTransform>();

                Vector2 direccion = puntoActual - puntoAnterior;
                float distancia = direccion.magnitude;
                float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

                segRect.sizeDelta = new Vector2(distancia, 3f); // grosor de línea 3px
                segRect.anchoredPosition = puntoAnterior + direccion / 2f;
                segRect.localRotation = Quaternion.Euler(0, 0, angulo);
                segmento.GetComponent<Image>().color = colorLinea;

                elementosCreados.Add(segmento);
            }

            puntoAnterior = puntoActual;
        }
    }

    void LimpiarGrafico()
    {
        foreach (var obj in elementosCreados) Destroy(obj);
        elementosCreados.Clear();
    }
}