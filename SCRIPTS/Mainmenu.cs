using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Button Sounds")]
    [SerializeField] private AudioSource buttonAudioSource;
    [SerializeField] private AudioClip playSound;
    [SerializeField] private AudioClip exitSound;
    [SerializeField] private AudioClip hoverSound;

    public void PlayGame()
    {
        if (buttonAudioSource != null && playSound != null)
        {
            buttonAudioSource.PlayOneShot(playSound);
        }

        SceneManager.LoadScene("SampleScene");
    }

    public void ExitGame()
    {
        if (buttonAudioSource != null && exitSound != null)
        {
            buttonAudioSource.PlayOneShot(exitSound);
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}