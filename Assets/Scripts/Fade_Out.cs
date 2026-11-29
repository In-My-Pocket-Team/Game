using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Fade_Out : MonoBehaviour
{
    // The black UI image used for the fade effect.
    private Image Black;

    [Header("Scene Transition Settings")]
    [SerializeField] private string nextSceneName;

    [SerializeField] private bool useLoadingScreen;

    private void Start()
    {
        // Hide the fade overlay when the scene starts.
        gameObject.SetActive(false);

        Black = GetComponent<Image>();
        Hide();
    }

    private void Hide()
    {
        // Make the image fully transparent.
        Black.canvasRenderer.SetAlpha(0.0f);
    }

    public void FadeOut()
    {
        // Show the overlay and begin fading to black.
        gameObject.SetActive(true);
        StartCoroutine(FadeAndLoadRoutine());
    }

    private IEnumerator FadeAndLoadRoutine()
    {
        // Gradually fade the screen to black.
        Black.CrossFadeAlpha(1.0f, 2.0f, false);

        // Wait for the fade to finish before changing scenes.
        yield return new WaitForSeconds(2.0f);

        // Load the next scene using the selected loading method.
        if (useLoadingScreen)
        {
            LoadingManager.LoadScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
