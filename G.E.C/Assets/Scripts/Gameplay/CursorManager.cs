using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Texture2D defaultCursorTexture;
    
    public Vector2 cursorHotspot = Vector2.zero;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        
        SetCustomCursor(defaultCursorTexture, cursorHotspot, CursorMode.Auto);
    }

    public void SetCustomCursor(Texture2D cursorTexture, Vector2 hotspot, CursorMode mode)
    {
        Cursor.SetCursor(cursorTexture, hotspot, mode);
    }
    
    public void ResetToDefaultSystemCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    public void SetCutCursor(Texture2D bladeTexture)
    {
        Vector2 centerHotspot = new Vector2(bladeTexture.width / 2, bladeTexture.height / 2);
        Cursor.SetCursor(bladeTexture, centerHotspot, CursorMode.Auto);
    }
}