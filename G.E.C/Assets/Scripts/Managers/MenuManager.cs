using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    [Header("Screens Config")]
    public List<MenuScreen> screenPrefabs = new List<MenuScreen>();
    public List<MenuScreen> sceneScreens = new List<MenuScreen>();
    public Transform screenParent;

    private Dictionary<string, MenuScreen> screenLookup = new Dictionary<string, MenuScreen>();
    private Stack<MenuScreen> screenHistory = new Stack<MenuScreen>();
    private MenuScreen currentScreen;
    private bool isTransitioning = false;
    private string pendingScreenId = "";

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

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

        Debug.Log("Registered screens:");
        foreach (var kv in screenLookup)
        {
            Debug.Log($" - {kv.Key}");
        }
    }

    void Start()
    {
        ShowScreen("1");
    }

    public void ShowScreen(string screenId)
    {
        if (isTransitioning)
        {
            Debug.Log($"transition in progress. Queuing screen: {screenId}");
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

            screenHistory.Push(currentScreen);
        }

        if (screenLookup.TryGetValue(screenId, out var nextScreen))
        {
            currentScreen = nextScreen;
            currentScreen.OnShow();

            yield return new WaitUntil(() => !currentScreen.IsTransitioning());
        }
        else
        {
            Debug.LogWarning($"screen {screenId} not found!");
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
        {
            StartCoroutine(TransitionBack());
        }
        else
        {
            Debug.Log("no previous screen to go back to or transition in progress.");
        }
    }

    private IEnumerator TransitionBack()
    {
        isTransitioning = true;

        if (currentScreen != null)
        {
            currentScreen.OnHide();
            yield return new WaitUntil(() => !currentScreen.IsTransitioning() && !currentScreen.gameObject.activeInHierarchy);
        }

        currentScreen = screenHistory.Pop();
        currentScreen.OnShow();

        yield return new WaitUntil(() => !currentScreen.IsTransitioning());

        isTransitioning = false;
    }

    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}