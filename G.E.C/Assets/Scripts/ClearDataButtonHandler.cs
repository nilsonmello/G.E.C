using UnityEngine;

public class ClearDataButtonHandler : MonoBehaviour
{
    public void Update()
    {

    if(Input.GetKeyDown(KeyCode.L))
        {
        SaveManager.ClearAllScores();            
        }

    }
}