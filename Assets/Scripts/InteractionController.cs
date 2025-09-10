using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InteractionController : MonoBehaviour
{
    public float checkIndexTime = 0.05f;
    private float checkLastTime;
    public float checkMaxDistance;
    public LayerMask layerRayMasc;

    private GameObject actualGameobjectInteractuable;
    private IInteractuable actualInteractuable;

    public TextMeshProUGUI textMessage;
    public Image imageKeyButton;
    public Sprite ps4Square;
    public Sprite fKey;
    private Camera camara;
    private CameraController camController;
    private bool falsePokeball = false;
    private bool moon = false;

    // Start is called before the first frame update
    private void Start()
    {
        camara = Camera.main;
        camController = camara.GetComponent<CameraController>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (Time.time - checkLastTime > checkIndexTime)
        {
            if (camController.sensibilidad < 0.3f)
            {
                imageKeyButton.GetComponent<Image>().sprite = fKey;
            }
            else
            {
                imageKeyButton.GetComponent<Image>().sprite = ps4Square;
            }
            checkLastTime = Time.time;
            Ray ray = camara.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
            if (Physics.Raycast(ray, out RaycastHit launchRay, checkMaxDistance, layerRayMasc))
            {
                if (launchRay.collider.gameObject != actualGameobjectInteractuable)
                {
                    actualGameobjectInteractuable = launchRay.collider.gameObject;
                    actualInteractuable = launchRay.collider.GetComponent<IInteractuable>();
                    if (launchRay.collider.gameObject.tag == "Pokeball")
                    {
                        setTextMessagePokeball();
                        falsePokeball = false;
                        moon = false;
                    }
                    else if (launchRay.collider.gameObject.tag == "BerryTree")
                    {
                        setTextMessageBerryTree();
                        falsePokeball = false;
                        moon = false;
                    }
                    else if (launchRay.collider.gameObject.tag == "FalsePokeball")
                    {
                        setTextMessagePokeball();
                        falsePokeball = true;
                        moon = false;
                    }
                    else if (launchRay.collider.gameObject.tag == "Moon")
                    {
                        setTextMessageMoon();
                        falsePokeball = false;
                        moon = true;
                    }
                    else
                    {
                        setTextMessage();
                        falsePokeball = false;
                        moon = false;
                    }
                    
                }
            }
            else
            {
                actualGameobjectInteractuable = null;
                actualInteractuable = null;
                textMessage.gameObject.SetActive(false);
            }
        }
    }
    public void OnInteractiveStart(InputAction.CallbackContext context)
    {
        if(context.phase == InputActionPhase.Started && actualInteractuable != null)
        {
            if (falsePokeball == true)
            {
                actualInteractuable.OnInteractFalsePokeball();
                actualGameobjectInteractuable = null;
                actualInteractuable = null;
                textMessage.gameObject.SetActive(false);
            }
            else if (moon == true)
            {
                actualInteractuable.OnInteractMoon();
                actualGameobjectInteractuable = null;
                actualInteractuable = null;
                textMessage.gameObject.SetActive(false);
            }
            else
            {
                actualInteractuable.OnInteract();
                actualGameobjectInteractuable = null;
                actualInteractuable = null;
                textMessage.gameObject.SetActive(false);
            }
        }
    }
    void setTextMessage()
    {
        textMessage.gameObject.SetActive(true);
        textMessage.text = string.Format("{0}", actualInteractuable.getInteractuableMessage());
    }
    void setTextMessagePokeball()
    {
        textMessage.gameObject.SetActive(true);
        textMessage.text = "Abrir Pokeball";
    }
    void setTextMessageBerryTree()
    {
        textMessage.gameObject.SetActive(true);
        textMessage.text = "Coger Baya";
    }
    void setTextMessageMoon()
    {
        textMessage.gameObject.SetActive(true);
        textMessage.text = "Ir a la luna";
    }
}
public interface IInteractuable
{
    string getInteractuableMessage();
    void OnInteract();
    void OnInteractFalsePokeball();
    void OnInteractMoon();
}
