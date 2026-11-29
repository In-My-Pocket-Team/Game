using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

// Contains the image and message for one loading tip.
[System.Serializable]
public class LoadingTip
{
    public Sprite image;

    [TextArea(2, 4)]
    public string message;
}

public class LoadingManager : MonoBehaviour
{
    // Stores the name of the scene that will be loaded.
    public static string sceneToLoad;

    [Header("UI References")]
    [SerializeField] private Image displayImage;
    [SerializeField] private TMP_Text displayText;

    [Header("Loading Messages")]
    [SerializeField] private LoadingTip[] loadingTips;

    [Header("Timing")]
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private float readingTime = 2f;

    // Opens the loading screen and saves the scene to load.
    public static void LoadScene(string sceneName)
    {
        sceneToLoad = sceneName;
        SceneManager.LoadScene("LoadingScreen");
    }

    private void Start()
    {
        // Start the loading process when the loading screen opens.
        StartCoroutine(LoadingSequence());
    }

    private IEnumerator LoadingSequence()
    {
        // Check that a scene has been selected.
        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogError("No scene has been selected to load!");
            yield break;
        }

        // Check that loading tips are available.
        if (loadingTips == null || loadingTips.Length == 0)
        {
            Debug.LogError("No loading images or messages have been added!");
            yield break;
        }

        // Load the selected scene in the background.
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        // Show each loading tip while the scene is loading.
        for (int i = 0; i < loadingTips.Length; i++)
        {
            displayImage.sprite = loadingTips[i].image;

            // Display the message with a typing effect.
            yield return StartCoroutine(TypeText(loadingTips[i].message));

            // Keep the tip on screen for the reading time.
            yield return new WaitForSecondsRealtime(readingTime);
        }

        // Wait until the scene is almost fully loaded.
        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        // Activate and display the loaded scene.
        operation.allowSceneActivation = true;
    }

    private IEnumerator TypeText(string message)
    {
        displayText.text = "";

        // Add each character one at a time.
        foreach (char letter in message)
        {
            displayText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
    }
}
