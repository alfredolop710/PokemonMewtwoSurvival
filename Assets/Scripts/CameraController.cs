using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    //public GameObject objetoHijo;  // Objeto que se moverá dentro y fuera
    public GameObject mewtwo; // Contenedor del objeto
    private bool isIn = false;
    private Transform ogPosition; // Para recordar la posición original
    public float rotacionX;
    public float sensibilidad;

    private Vector2 angle = new Vector2(90 * Mathf.Deg2Rad, 0);
    private Vector2 deltaMouse;
    public Transform follow;
    public GameObject pointer;
    public GameObject attackPoint;
    private float distance = 5f;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        ogPosition = transform.parent;// Guarda el padre original (puede ser null)
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        deltaMouse = context.ReadValue<Vector2>();
        var deviceUsed = context.control.device;

        if (deviceUsed is Mouse)
        {
            sensibilidad = 0.1f;
        }
        else if (deviceUsed is Gamepad)
        {
            sensibilidad = 0.7f;
        }
    }
    public void OnChangeView(InputAction.CallbackContext context)
    {
        ChangeFather();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void LateUpdate()
    {
        if (mewtwo.GetComponent<PlayerMovement>().canLook == true && Time.timeScale == 1f)
        {
            float horizontal = deltaMouse.x * sensibilidad;
            float vertical = deltaMouse.y * sensibilidad;
            if (horizontal != 0)
            {
                angle.x += horizontal * Mathf.Deg2Rad;
            }
            if (vertical != 0)
            {
                angle.y += vertical * Mathf.Deg2Rad;
                angle.y = Mathf.Clamp(angle.y, -80 * Mathf.Deg2Rad, 50 * Mathf.Deg2Rad);
            }
            
            float y = deltaMouse.x * sensibilidad;
            rotacionX += deltaMouse.y * sensibilidad;
            rotacionX = Mathf.Clamp(rotacionX, -80, 50);
            Vector3 orbit = new Vector3(
                Mathf.Cos(angle.x) * Mathf.Cos(angle.y),
                -Mathf.Sin(angle.y),
                -Mathf.Sin(angle.x) * Mathf.Cos(angle.y));

            if (!isIn)
            {
                transform.position = follow.position + orbit * distance;
                transform.rotation = Quaternion.LookRotation(follow.position - transform.position);
            }
            else
            {
                transform.localRotation = Quaternion.Euler(-rotacionX, 0, 0);
                mewtwo.transform.eulerAngles += Vector3.up * y;
            }

            /*if (Input.GetKeyDown(KeyCode.F5)) // Detecta si se presiona la tecla "F5"
            {
                ChangeFather();
            }*/
        }
    }

    private void ChangeFather()
    {
        if (isIn)
        {
            distance = 5;

            /*objetoHijo.transform.rotation = objetoPadre.transform.rotation;
            objetoHijo.transform.localPosition = new Vector3(0, objetoPadre.transform.position.y + 3f, -10);*/
            //offset = objetoPadre.transform.localPosition;
            transform.SetParent(ogPosition); // Vuelve a su estado original
            attackPoint.transform.localPosition = new Vector3(0, -0.41f, 6.5f);
            pointer.SetActive(false);

        }
        else
        {
            transform.SetParent(mewtwo.transform);// Se mete dentro del padre
            transform.localPosition = new Vector3(0, 2, 0.5f);
            attackPoint.transform.localPosition = new Vector3(0, -0.41f, 1.2f);
            pointer.SetActive(true);
        }

        isIn = !isIn; // Alterna el estado
    }
}
