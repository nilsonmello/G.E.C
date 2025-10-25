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
    
    [Header("End Game Settings")]
    public string endGameScreenId = "End";

    private Dictionary<string, MenuScreen> screenLookup = new Dictionary<string, MenuScreen>();
    private Stack<MenuScreen> screenHistory = new Stack<MenuScreen>();
    private MenuScreen currentScreen;
    private bool isTransitioning = false;
    private string pendingScreenId = "";
    public MenuScreen CurrentScreen => currentScreen;

    [Header("Game Results")]
    public int finalScore = 0;
    public int finalMaxCombo = 0;
    public string finalRank = "F";

    private AudioSource menuAudioSource;
    private Coroutine currentMusicFadeCoroutine;
    [Header("Audio Fade Settings")]
    public float musicFadeDuration = 1.2f;
    public float musicVolume = 1f;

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

        menuAudioSource = gameObject.AddComponent<AudioSource>();
        menuAudioSource.loop = true;
        menuAudioSource.playOnAwake = false;
        menuAudioSource.volume = 0f;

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
        StopScreenMusic(true);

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
            if (currentScreen != null && currentScreen.screenId == endGameScreenId) 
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
                Time.timeScale = 1f; 
            }
            
            StopScreenMusic(true);

            currentScreen.OnHideImmediate();
            currentScreen = null;
        }
    }

    public void PlayScreenMusic(AudioClip clip)
    {
        if (menuAudioSource == null || clip == null) return;

        if (menuAudioSource.clip == clip && menuAudioSource.isPlaying)
            return;

        if (currentMusicFadeCoroutine != null)
            StopCoroutine(currentMusicFadeCoroutine);

        currentMusicFadeCoroutine = StartCoroutine(FadeInMusic(clip));
    }

    public void StopScreenMusic(bool immediate = false)
    {
        if (menuAudioSource == null || !menuAudioSource.isPlaying) return;

        if (currentMusicFadeCoroutine != null)
            StopCoroutine(currentMusicFadeCoroutine);

        if (immediate)
        {
            menuAudioSource.Stop();
            menuAudioSource.volume = 0f;
        }
        else
        {
            currentMusicFadeCoroutine = StartCoroutine(FadeOutMusic());
        }
    }

    private IEnumerator FadeInMusic(AudioClip clip)
    {
        menuAudioSource.clip = clip;
        menuAudioSource.volume = 0f;
        menuAudioSource.Play();

        float elapsed = 0f;
        while (elapsed < musicFadeDuration)
        {
            menuAudioSource.volume = Mathf.Lerp(0f, musicVolume, elapsed / musicFadeDuration);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        menuAudioSource.volume = musicVolume;
    }

    private IEnumerator FadeOutMusic()
    {
        float startVol = menuAudioSource.volume;
        float elapsed = 0f;

        while (elapsed < musicFadeDuration)
        {
            menuAudioSource.volume = Mathf.Lerp(startVol, 0f, elapsed / musicFadeDuration);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        menuAudioSource.volume = 0f;
        menuAudioSource.Stop();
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

    public bool IsTransitioning() => isTransitioning;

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

    public void ShowEndGameScreen()
    {
        ScoreManager scoreManager = FindAnyObjectByType<ScoreManager>();

        if (scoreManager != null)
        {
            finalScore = scoreManager.GetScore();
            finalMaxCombo = scoreManager.GetMaxCombo();

            int totalTargets = scoreManager.GetTotalTargets();
            int totalHits = scoreManager.GetTotalHits();

            finalRank = RankCalculator.GetRank(totalTargets, totalHits, finalMaxCombo);
        }
        else
        {
            finalScore = 0;
            finalMaxCombo = 0;
            finalRank = "F";
        }

        Time.timeScale = 1f;

        string endGameSceneName = "EndScene";

        if (SceneTransitionManager.Instance == null)
        {
            GameObject transitionObj = new GameObject("SceneTransitionManager");
            transitionObj.AddComponent<SceneTransitionManager>();
        }

        Action preSceneLoadAction = () =>
        {
            HideCurrentScreenImmediate();
        };

        Action postSceneLoadAction = () =>
        {
            ShowScreen(endGameScreenId);
        };

        SceneTransitionManager.Instance.TransitionToScene(endGameSceneName, preSceneLoadAction, postSceneLoadAction);
    }
}
