using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MenuController1 : MonoBehaviour
{
    public GameObject menuInicio;
    public GameObject menuControles;
    public GameObject buttonInicio;
    public GameObject buttonAtras;
    private void Start()
    {
        menuInicio.SetActive(true);
        menuControles.SetActive(false);
    }
    public void OnButtonInicio()
    {
        SceneManager.LoadScene("SurvivalWorld");
    }
    public void OnButtonControles()
    {
        menuInicio.SetActive(false);
        menuControles.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(buttonAtras);
    }
    public void OnButtonAtrasControles()
    {
        menuInicio.SetActive(true);
        menuControles.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(buttonInicio);
    }
    public void OnButtonSalir()
    {
        Application.Quit();
    }
    public void OnButtonVolverMenu()
    {
        SceneManager.LoadScene("MenuInicio");
    }
}
