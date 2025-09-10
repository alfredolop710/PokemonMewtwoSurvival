using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject mewtwo;
    [Header("Pause Menu")]
    public GameObject pauseMenu;
    public GameObject buttonResume;
    [Header("Sound Button")]
    public Image soundImage;
    public Sprite soundOn;
    public Sprite soundOff;
    public GameObject soundGameObject;
    private bool isOn = true;

    private PlayerMovement playerController;

    [Header("Events")]
    public UnityEvent onOpenPauseMenu;
    public UnityEvent onClosePauseMenu;

    private void Awake()
    {
        playerController = GetComponent<PlayerMovement>();
    }
    private void Start()
    {
        pauseMenu.SetActive(false);
    }
    public void OnButtonPause(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started && mewtwo.GetComponent<PlayerMovement>().canLook == true)
        {
            OpenClosePauseMenu();
        }
    }

    private void OpenClosePauseMenu()
    {
        if (pauseMenu.activeInHierarchy)
        {
            pauseMenu.SetActive(false);
            onClosePauseMenu.Invoke();
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1f;
        }
        else
        {
            pauseMenu.SetActive(true);
            onOpenPauseMenu.Invoke();
            Cursor.lockState= CursorLockMode.None;
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(buttonResume);
            Time.timeScale = 0f;
        }
    }

    public void CheckSonido()
    {
        if (isOn)
        {
            soundImage.sprite = soundOff;
            soundGameObject.GetComponent<AudioSource>().volume = 0f;
            isOn = false;
        }
        else
        {
            soundImage.sprite = soundOn;
            soundGameObject.GetComponent<AudioSource>().volume = 0.1f;
            isOn = true;
        }
    }
    public void OnButtonResume()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        pauseMenu.SetActive(false);
    }
    public void OnButtonRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SurvivalWorld");
    }
    public void OnButtonMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuInicio");
    }
}
