using UnityEngine;
using UnityEngine.InputSystem;

public class qUITAPPLICATION : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.escapeKey.isPressed)
        {
             Application.Quit();
        
        }
    }
}
