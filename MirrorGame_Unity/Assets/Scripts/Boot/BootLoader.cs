using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BootLoader : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "01_TherapistSetup";
    [SerializeField] private TextMeshProUGUI bootText;

    private void Start()
    {
        if (bootText != null)
            bootText.text = "Iniciando sistema...";
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
