using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    public Image iconoPausaPlay;
    public Sprite spritePausa;
    public Sprite spritePlay;
    public GameObject panelPausa;

    private bool enPausa = false;
    public UDPPositionSender udpSender; 
    public void OnClickPausaPlay()
    {
        if (enPausa)
        {
            Reanudar();
        }
        else
        {
            Pausar();
        }
    }

    void Pausar()
    {
        enPausa = true;
        Time.timeScale = 0f;
        iconoPausaPlay.sprite = spritePlay;
        panelPausa.SetActive(true);
        udpSender.envioActivo = false;
    }

    public void Reanudar() // público para poder llamarlo desde ButtonReanudar también
    {
        enPausa = false;
        Time.timeScale = 1f;
        iconoPausaPlay.sprite = spritePausa;
        panelPausa.SetActive(false);
        udpSender.envioActivo = true;
    }

    public void OnClickMenu()
    {
        MetricsManager.Instance.FinalizarSesion();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }
}