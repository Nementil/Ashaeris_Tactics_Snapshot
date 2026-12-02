using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Menu : MonoBehaviour
{
    [SerializeField] GameObject Panel;
    [SerializeField] Button firstMenuButton;
    [SerializeField] SO_Inputs input;
    private bool gameStarted=false;
    private bool gameIsPaused=false;

    private void Awake() {
        //Time.timeScale = 0f;
        //Cursor.lockState = CursorLockMode.None;
        //Cursor.visible=true;
        gameStarted=true;
    }

    private void Update() {
        if (input.pause && gameStarted)
        {
            Debug.Log("ESCAPE PRESSED");
            if (gameIsPaused)
            {
                Resume();
            }
            else{
                Pause();
            }
        }
    }

    public void PlayGame(){
        if(!gameStarted){
            Time.timeScale = 1f;
            Panel.SetActive(false);
            gameStarted=true;
        }
        else Resume();
        //currentMount=CameraObj.transform;
    }
    private void Pause()
    {
        //Debug.Log("PAUSE");
        //Cursor.lockState = CursorLockMode.None;
        //Cursor.visible=true;
        Panel.SetActive(true);
        //MenuPanel.SetActive(true);
        Time.timeScale = 0f;
        gameIsPaused = true;
    }

    private void Resume()
    {
        //Debug.Log("RESUME");
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible=false;
        Panel.SetActive(false);
        //MenuPanel.SetActive(false);
        Time.timeScale = 1f;
        gameIsPaused = false;
    }

    public void RestartGame()
    {
        Debug.Log("Restarting Scene");
        Time.timeScale = 1f;
        SceneManager.LoadScene( SceneManager.GetActiveScene().buildIndex );
    }
    
    public void QuitGame(){
        //Debug.Log("Quitting");
        Application.Quit();
    }
}