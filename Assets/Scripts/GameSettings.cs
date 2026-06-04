using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    private bool isPaused;
    void Start()
    {
        // Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
            {
                Time.timeScale = 1;
            }
            else
            {
                Time.timeScale = 0;
            }
            isPaused = !isPaused;
        }
        if (Input.GetKey(KeyCode.Q))
        {
            UnityEditor.EditorApplication.isPlaying = false;
            // Application.Quit();
        }
    }
}
