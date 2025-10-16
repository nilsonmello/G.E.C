using UnityEngine;
using System.Collections;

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
            SceneTransitionManager.Instance.TransitionToScene(sceneName);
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
        "Sair do Jogo",
        "Tem certeza que deseja sair?",
        () => Application.Quit(),
        () =>
        { 
            Debug.Log("Jogador cancelou a saída.");
            MenuManager.Instance.GoBack();
        }
        );
    }
}