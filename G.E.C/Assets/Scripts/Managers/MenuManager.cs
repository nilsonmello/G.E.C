using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System;

[System.Serializable]
public struct SceneInitialScreen
{
    public string sceneName;
    public string screenId;
}

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    [Header("Screens Config")]
    public List<MenuScreen> screenPrefabs = new List<MenuScreen>();
    public List<MenuScreen> sceneScreens = new List<MenuScreen>();
    public Transform screenParent;

    [Header("Initial screens per scene")]
    public List<SceneInitialScreen> initialScreens;

    [Header("Pause Settings")]
    public string pauseScreenId = "3";
    
    // NOVO: Configuração para a tela final do jogo
    [Header("End Game Settings")]
    public string endGameScreenId = "END";

    private Dictionary<string, MenuScreen> screenLookup = new Dictionary<string, MenuScreen>();
    private Stack<MenuScreen> screenHistory = new Stack<MenuScreen>();
    private MenuScreen currentScreen;
    private bool isTransitioning = false;
    private string pendingScreenId = "";
    public MenuScreen CurrentScreen => currentScreen;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        Time.timeScale = 1f;

        foreach (var prefab in screenPrefabs)
        {
            if (prefab == null) continue;

            var screenInstance = Instantiate(prefab, screenParent);
            screenInstance.OnHideImmediate();

            if (!screenLookup.ContainsKey(screenInstance.screenId))
                screenLookup.Add(screenInstance.screenId, screenInstance);
        }

        foreach (var screen in sceneScreens)
        {
            if (screen == null) continue;

            screen.OnHideImmediate();

            if (!screenLookup.ContainsKey(screen.screenId))
                screenLookup.Add(screen.screenId, screen);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HideCurrentScreenImmediate();
        Time.timeScale = 1f;

        foreach (var entry in initialScreens)
        {
            if (entry.sceneName == scene.name)
            {
                if (screenLookup.TryGetValue(entry.screenId, out var screen))
                    StartCoroutine(ShowScreenDelayed(screen));
                break;
            }
        }
    }

    private IEnumerator ShowScreenDelayed(MenuScreen screen)
    {
        screen.gameObject.SetActive(true);
        yield return null;
        ShowScreen(screen.screenId);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Adicionado: Não permite abrir a pausa se estiver na tela final
            if (currentScreen != null && currentScreen.screenId == endGameScreenId) 
                return;
            
            if (currentScreen != null && currentScreen.screenId != pauseScreenId)
                return;

            ToggleScreen(pauseScreenId);
        }
    }

    public void ToggleScreen(string screenId)
    {
        if (currentScreen != null)
        {
            if (currentScreen.screenId == screenId)
            {
                if (!currentScreen.IsTransitioning())
                    StartCoroutine(HideCurrentAndReset());
            }
        }
        else
        {
            ShowScreen(screenId);
        }
    }

    private IEnumerator HideCurrentAndReset()
    {
        MenuScreen screenToHide = currentScreen;
        screenToHide.OnHide();
        yield return new WaitUntil(() => !screenToHide.IsTransitioning());
        
        if (screenToHide.screenId == pauseScreenId)
        {
            Time.timeScale = 1f;
            ResumeGameMusic();

            if (PauseBackgroundController.Instance != null)
                PauseBackgroundController.Instance.HideBackground();
        }

        currentScreen = null;
    }

    public void CloseTabScreen()
    {
        if (currentScreen != null && currentScreen.screenId == pauseScreenId && !currentScreen.IsTransitioning())
        {
            StartCoroutine(HideCurrentAndReset());
        }
    }

    public void ShowScreen(string screenId)
    {
        if (isTransitioning)
        {
            pendingScreenId = screenId;
            return;
        }

        StartCoroutine(TransitionToScreen(screenId));
    }

    private IEnumerator TransitionToScreen(string screenId)
    {
        isTransitioning = true;

        if (currentScreen != null)
        {
            currentScreen.OnHide();
            yield return new WaitUntil(() => !currentScreen.IsTransitioning() && !currentScreen.gameObject.activeInHierarchy);
            
            // Adicionado: Não adiciona a tela final ao histórico para evitar loop de "voltar"
            if (currentScreen.screenId != endGameScreenId) 
            {
                 screenHistory.Push(currentScreen);
            }
        }

        if (screenLookup.TryGetValue(screenId, out var nextScreen))
        {
            currentScreen = nextScreen;

            if (currentScreen.screenId == pauseScreenId)
            {
                Time.timeScale = 0f;
                PauseGameMusic();

                if (PauseBackgroundController.Instance != null)
                    PauseBackgroundController.Instance.ShowBackground();
            }
            // Adicionado: Se for a tela final, assegura o timeScale=1 para a UI funcionar
            else if (currentScreen.screenId == endGameScreenId)
            {
                Time.timeScale = 1f;
            }

            if (!currentScreen.gameObject.activeInHierarchy)
                currentScreen.gameObject.SetActive(true);

            currentScreen.OnShow();
            yield return new WaitUntil(() => !currentScreen.IsTransitioning());
        }

        isTransitioning = false;

        if (!string.IsNullOrEmpty(pendingScreenId))
        {
            string nextPending = pendingScreenId;
            pendingScreenId = "";
            ShowScreen(nextPending);
        }
    }

    public void GoBack()
    {
        if (screenHistory.Count > 0 && !isTransitioning)
            StartCoroutine(TransitionBack());
    }

    private IEnumerator TransitionBack()
    {
        isTransitioning = true;

        if (currentScreen != null)
        {
            currentScreen.OnHide();
            yield return new WaitUntil(() => !currentScreen.IsTransitioning() && !currentScreen.gameObject.activeInHierarchy);
        }

        if (currentScreen != null && currentScreen.screenId == pauseScreenId)
        {
            Time.timeScale = 1f;
            ResumeGameMusic();

            if (PauseBackgroundController.Instance != null)
                PauseBackgroundController.Instance.HideBackground();

            Debug.Log("Rodou esse caralho");
        }

        currentScreen = screenHistory.Pop();

        if (!currentScreen.gameObject.activeInHierarchy)
            currentScreen.gameObject.SetActive(true);

        currentScreen.OnShow();
        yield return new WaitUntil(() => !currentScreen.IsTransitioning());

        isTransitioning = false;
    }

    public void HideScreen(string screenId)
    {
        if (screenLookup.TryGetValue(screenId, out var screen) && screen == currentScreen)
        {
            screen.OnHide();
            currentScreen = null;
            
            if (screenId == pauseScreenId)
            {
                Time.timeScale = 1f;
                ResumeGameMusic();

                if (PauseBackgroundController.Instance != null)
                    PauseBackgroundController.Instance.HideBackground();
            }
        }
    }

    public void HideCurrentScreenImmediate()
    {
        if (currentScreen != null)
        {
            if (currentScreen.screenId == pauseScreenId)
            {
                Time.timeScale = 1f;
                ResumeGameMusic();

                if (PauseBackgroundController.Instance != null)
                    PauseBackgroundController.Instance.HideBackground();
            }
            else if (currentScreen.screenId == endGameScreenId)
            {
                Time.timeScale = 1f; // Garantir que está 1 para não travar após esconder
            }

            currentScreen.OnHideImmediate();
            currentScreen = null;
        }
    }

    private void PauseGameMusic()
    {
        TargetSpawner spawner = FindAnyObjectByType<TargetSpawner>();
        if (spawner != null)
        {
            spawner.OnGamePaused();
        }
    }

    private void ResumeGameMusic()
    {
        TargetSpawner spawner = FindAnyObjectByType<TargetSpawner>();
        if (spawner != null)
        {
            spawner.OnGameResumed();
        }
    }

    public bool IsTransitioning()
    {
        return isTransitioning;
    }

    public ConfirmationPopup ShowConfirmation(string title, string message, Action onConfirm, Action onCancel = null)
    {
        if (!screenLookup.ContainsKey("7"))
        {
            var prefab = Resources.Load<ConfirmationPopup>("Prefabs/Menu/ConfirmationScreen");
            if (prefab != null)
            {
                var instance = Instantiate(prefab, screenParent);
                instance.OnHideImmediate();
                screenLookup.Add(instance.screenId, instance);
            }
            else
            {
                return null;
            }
        }

        ShowScreen("7");

        if (screenLookup.TryGetValue("7", out var screen))
        {
            var popup = screen as ConfirmationPopup;
            popup.Setup(title, message, onConfirm, onCancel);
            return popup;
        }
        return null;
    }

    // NOVO: Método para acionar a tela final do jogo
    public void ShowEndGameScreen()
    {
        if (!screenLookup.ContainsKey(endGameScreenId))
        {
            Debug.LogError($"Screen with ID '{endGameScreenId}' not found. Cannot show End Game screen. Check your MenuManager setup.");
            return;
        }

        // Garante que o jogo não está pausado antes de abrir a tela
        Time.timeScale = 1f;

        // Esconde qualquer tela anterior
        HideCurrentScreenImmediate();

        // Mostra a tela final
        ShowScreen(endGameScreenId);
    }
}