using UnityEngine;
using System.Collections;
using System;

public class MenuRouter : MonoBehaviour
{
    public void GoToScreen(string screenId)
    {
        if (!MenuManager.Instance.IsTransitioning())
        {
            MenuManager.Instance.ShowScreen(screenId);
        }
    }

    public void GoBack()
    {
        if (!MenuManager.Instance.IsTransitioning())
        {
            MenuManager.Instance.GoBack();
        }
    }

    public void GoToGameScene(string sceneName)
    {
        if (!MenuManager.Instance.IsTransitioning())
        {
            EnsureTransitionManagerExists();


            Action preSceneLoadAction = () =>
            {
                MenuManager.Instance.HideCurrentScreenImmediate();
                Debug.Log("Limpeza de tela e fundo executada após fade-in.");
            };
            
                if (PauseBackgroundController.Instance != null)
                    PauseBackgroundController.Instance.HideBackground();
            SceneTransitionManager.Instance.TransitionToScene(sceneName, preSceneLoadAction);
        }
    }

    public void GoToGameSceneWithDelay(string sceneName, float delay = 0.5f)
    {
        if (!MenuManager.Instance.IsTransitioning())
        {
            StartCoroutine(GoToGameWithDelayCoroutine(sceneName, delay));
        }
    }

    private IEnumerator GoToGameWithDelayCoroutine(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        GoToGameScene(sceneName);
    }

    private void EnsureTransitionManagerExists()
    {
        if (SceneTransitionManager.Instance == null)
        {
            GameObject transitionObj = new GameObject("SceneTransitionManager");
            transitionObj.AddComponent<SceneTransitionManager>();
        }
    }

    public void OnQuitButtonPressed()
    {
        MenuManager.Instance.ShowConfirmation(
        "Quit Game",
        "Are you sure you want to quit?",
        () => Application.Quit(),
        () =>
        {
            MenuManager.Instance.GoBack();
        }
        );
    }
    
    public void OnReturnButtonPressed()
    {
        MenuManager.Instance.ShowConfirmation(
        "Return to Main Menu",
        "Are you sure you want to return to the main menu?",
        () => GoToGameScene("MenuScene"),
        () =>
        {
            MenuManager.Instance.GoBack();
        }
        );
    }
    
}