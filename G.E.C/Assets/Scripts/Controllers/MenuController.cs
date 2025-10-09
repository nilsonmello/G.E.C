using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    public string menuSceneName = "MenuScene";

    void Start()
    {
        Debug.Log($"MenuController: Target scene is '{menuSceneName}'");
    }

    public void ReturnToMenu()
    {
        Debug.Log($"Attempting to return to menu: {menuSceneName}");
        
        EnsureTransitionManagerExists();

        SceneTransitionManager.Instance.TransitionToScene(menuSceneName);
    }

    private void EnsureTransitionManagerExists()
    {
        if (SceneTransitionManager.Instance == null)
        {
            GameObject transitionObj = new GameObject("SceneTransitionManager");
            transitionObj.AddComponent<SceneTransitionManager>();
            
            Debug.Log("SceneTransitionManager created automatically");
        }
    }

    public void ReturnToMenuWithDelay(float delay = 0f)
    {
        if (delay > 0f)
        {
            StartCoroutine(ReturnWithDelayCoroutine(delay));
        }
        else
        {
            ReturnToMenu();
        }
    }

    private IEnumerator ReturnWithDelayCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        ReturnToMenu();
    }
}