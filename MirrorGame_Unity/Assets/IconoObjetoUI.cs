using UnityEngine;
using UnityEngine.UI;

public class IconoObjetoUI : MonoBehaviour
{
    public Image iconoImage;

    public void ActualizarIcono(Sprite nuevoSprite)
    {
        iconoImage.sprite = nuevoSprite;
    }
}