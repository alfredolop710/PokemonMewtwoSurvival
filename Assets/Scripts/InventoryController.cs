using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    public InventoryObjectUI[] uiInventoryObject;
    public InventoryObject[] inventoryObject;

    public GameObject inventoryWindow;
    public Transform positionDrop;
    public GameObject mewtwo;
    public GameObject textFusionUsed;
    public GameObject textCanAttack;
    public GameObject imageNoFire;
    public GameObject imageNoIce;
    public GameObject snorlax;

    private InventoryObject selectedElement;
    private int indexElementSelected;
    [Header("Element Selected")]
    public TextMeshProUGUI nameElementSelected;
    public TextMeshProUGUI descriptionElementSelected;
    public int elementQuantity;
    public GameObject useButton;
    public GameObject dropButton;
    public GameObject firstInventorySlot;
    private bool camaTeletransporte = false;
    public bool usePreventFire = false;
    public bool usePreventIce = false;
    public GameObject dropSound;
    public AudioClip dropSoundClip;

    private PlayerMovement playerController;
    private IndicatorsController indicatorsController;
    private AttackController attackController;
    private DayNightCycle cycle;
    

    [Header("Events")]
    public UnityEvent onOpenInventory;
    public UnityEvent onCloseInventory;

    //Singleton
    public static InventoryController instance;

    private void Awake()
    {
        instance = this;
        playerController = GetComponent<PlayerMovement>();
        indicatorsController = GetComponent<IndicatorsController>();
        attackController = GetComponent<AttackController>();
        textFusionUsed.SetActive(false);
        textCanAttack.SetActive(false);
        imageNoFire.SetActive(false);
        imageNoIce.SetActive(false);
    }
    private void Start()
    {
        inventoryWindow.SetActive(false);
        cycle = FindObjectOfType<DayNightCycle>();
        inventoryObject = new InventoryObject[uiInventoryObject.Length];

        for (int x = 0; x < inventoryObject.Length; x++)
        {
            inventoryObject[x] = new InventoryObject();
            uiInventoryObject[x].index = x;
            uiInventoryObject[x].Clear();
        }
        ClearWindowElementSelected();
    }
    private void Update()
    {
        if (usePreventFire == true)
        {
            indicatorsController.thirst.damageIndex = 4;
            indicatorsController.hunger.damageIndex = 2;
        }
    }

    public void OnButtonInventory(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started)
        {
            OpenCloseInventoryWindow();
        }
    }

    private void OpenCloseInventoryWindow()
    {
        if (inventoryWindow.activeInHierarchy)
        {
            inventoryWindow.SetActive(false);
            onCloseInventory.Invoke();
            playerController.OnOffCursor(false);
        }
        else
        {
            inventoryWindow.SetActive(true);
            onOpenInventory.Invoke();
            ClearWindowElementSelected();
            playerController.OnOffCursor(true);
        }
    }

    public bool IsOpen()
    {
        return inventoryWindow.activeInHierarchy;
    }

    public void AddElement(ElementData element)
    {
        InventoryObject elementToStore = GetElementStored(element);

        if (elementToStore != null)
        {
            elementToStore.quantity++;
            UpdateUI();
            return;
        }

        InventoryObject emptyElement = GetEmptySpace();
        if (emptyElement != null)
        {

            emptyElement.element = element;
            emptyElement.quantity = 1;
            UpdateUI();
            return;
        }
        DropElement(element);
    }

    void DropElement(ElementData element)
    {
        Instantiate(element.dropPrefab, positionDrop.position, Quaternion.Euler(Vector3.one));
    }

    private void UpdateUI()
    {
        for (int x = 0; x < inventoryObject.Length; x++)
        {

            if (inventoryObject[x].element != null)
                uiInventoryObject[x].Settle(inventoryObject[x]);
            else
                uiInventoryObject[x].Clear();
        }
    }
    InventoryObject GetElementStored(ElementData element)
    {

        for (int x = 0; x < inventoryObject.Length; x++)
        {
            if (inventoryObject[x].element == element)
                return inventoryObject[x];

        }
        return null;
    }
    InventoryObject GetEmptySpace()
    {

        for (int x = 0; x < inventoryObject.Length; x++)
        {
            if (inventoryObject[x].element == null)
                return inventoryObject[x];
        }

        return null;
    }

    public void SelectedElement(int index)
    {

        if (inventoryObject[index].element == null)
            return;
        selectedElement = inventoryObject[index];
        indexElementSelected = index;

        nameElementSelected.text = selectedElement.element.name;
        descriptionElementSelected.text = selectedElement.element.description;

        useButton.SetActive(true);
        dropButton.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(useButton);
    }
    private void ClearWindowElementSelected()
    {
        selectedElement = null;
        nameElementSelected.text = string.Empty;
        descriptionElementSelected.text = string.Empty;

        useButton.SetActive(false);
        dropButton.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstInventorySlot);
    }
    public void OnUseButton()
    {
        switch (selectedElement.element.type)
        {
            case TypeElements.Potion:
                indicatorsController.RestoreHealth(20);
                break;

            case TypeElements.SuperPotion:
                indicatorsController.RestoreHealth(60);
                break;

            case TypeElements.HiperPotion:
                indicatorsController.RestoreHealth(120);
                break;

            case TypeElements.MaxPotion:
                indicatorsController.RestoreHealth(1000);
                break;

            case TypeElements.RestTodo:
                indicatorsController.RestoreHealth(1000);
                indicatorsController.Drink(1000);
                indicatorsController.Eat(1000);
                indicatorsController.Sleep(1000);
                break;

            case TypeElements.PlantaMedicinal:
                indicatorsController.RestoreHealth(10);
                indicatorsController.Eat(40);
                break;

            case TypeElements.Hunger:
                indicatorsController.Eat(elementQuantity);
                break;

            case TypeElements.BayaAranja:
                indicatorsController.Eat(50);
                indicatorsController.RestoreHealth(10);
                break;

            case TypeElements.BayaAtania:
                indicatorsController.Sleep(10);
                indicatorsController.Eat(50);
                break;

            case TypeElements.BayaPerasi:
                indicatorsController.Eat(50);
                StartCoroutine(UseBayaPerasi());
                break;

            case TypeElements.BayaSafre:
                indicatorsController.Eat(50);
                StartCoroutine(UseBayaSafre());
                break;

            case TypeElements.HeladoBayaSafre:
                indicatorsController.Eat(200);
                StartCoroutine(UseBayaSafre());
                break;

            case TypeElements.HeladoBayaAranja:
                indicatorsController.Eat(200);
                indicatorsController.RestoreHealth(10);
                break;

            case TypeElements.HeladoBayaAtania:
                indicatorsController.Eat(200);
                indicatorsController.Sleep(10);
                break;

            case TypeElements.HeladoBayaPerasi:
                indicatorsController.Eat(200);
                StartCoroutine(UseBayaPerasi());
                break;

            case TypeElements.PorceHelado:
                indicatorsController.Eat(300);
                StartCoroutine(UsePorcehelado());
                break;

            case TypeElements.Galleta:
                indicatorsController.Eat(100);
                break;

            case TypeElements.GalletaLava:
                indicatorsController.Eat(200);
                StartCoroutine(UseGalletaLava());
                break;

            case TypeElements.Coconut:
                indicatorsController.Eat(200);
                indicatorsController.Drink(50);
                break;

            case TypeElements.Platano:
                indicatorsController.Eat(200);
                break;

            case TypeElements.Cafe:
                indicatorsController.Sleep(50);
                indicatorsController.Drink(200);
                break;

            case TypeElements.BotellaAgua:
                indicatorsController.Drink(200);
                break;

            case TypeElements.FreshWater:
                indicatorsController.RestoreHealth(30);
                indicatorsController.Drink(300);
                break;

            case TypeElements.Lemonade:
                indicatorsController.RestoreHealth(70);
                indicatorsController.Drink(300);
                break;

            case TypeElements.ZumoBaya:
                indicatorsController.RestoreHealth(20);
                indicatorsController.Drink(200);
                break;

            case TypeElements.Antihielo:
                StartCoroutine(UseAntiHielo());
                break;
            case TypeElements.Antiquemar:
                StartCoroutine(UseAntiQuemar());
                break;

            case TypeElements.Bed:
                indicatorsController.Sleep(1000);
                cycle.transform.eulerAngles = new Vector3(0f, -90, 0);
                if (camaTeletransporte == false) 
                {
                    int randomIndex = Random.Range(0, 10);
                    if (randomIndex == 1)
                    {
                        mewtwo.transform.position = new Vector3(-9288.37f, -185f, 439.36f);
                        camaTeletransporte = true;
                    }
                }
                break;

            case TypeElements.Despertar:
                indicatorsController.Sleep(50);
                break;

            case TypeElements.Jager:
                indicatorsController.Drink(200);
                indicatorsController.ProduceDamage(10);
                break;

            case TypeElements.Teleporter:
                mewtwo.transform.position = new Vector3(0, 22, 0);
                break;

            case TypeElements.EmptyBottle:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Rocadura:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Rocamagma:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Cristal:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Fire:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.SandBag:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Madera:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Meteorito:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.MediaOrbe:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.OrbePsiquica:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.OrbeSiniestra:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Hilo:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Lana:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.TrozoHielo:
                StartCoroutine(TextObject());
                AddElement(selectedElement.element);
                break;

            case TypeElements.Revivir:
                indicatorsController.revive = true;
                break;

            case TypeElements.PokeFlauta:
                Instantiate(snorlax, mewtwo.transform.GetChild(10).position, Quaternion.Euler(Vector3.one));
                break;

            case TypeElements.MTPsicocarga:
                StartCoroutine(TextAttack());
                attackController.mt = true;
                break;


        }

        DeleteSelectedElement();
    }
    public void OnDropButton()
    {
        dropSound.GetComponent<AudioSource>().PlayOneShot(dropSoundClip);
        DropElement(selectedElement.element);
        DeleteSelectedElement();
    }

    private void DeleteSelectedElement()
    {
        selectedElement.quantity--;
        if (selectedElement.quantity == 0)
        {
            selectedElement.element = null;
            ClearWindowElementSelected();
        }
        UpdateUI();
    }
    IEnumerator TextObject()
    {
        textFusionUsed.SetActive(true);
        yield return new WaitForSeconds(2);
        textFusionUsed.SetActive(false);
    }IEnumerator TextAttack()
    {
        textCanAttack.SetActive(true);
        yield return new WaitForSeconds(2);
        textCanAttack.SetActive(false);
    }
    IEnumerator UseBayaPerasi()
    {
        imageNoIce.SetActive(true);
        usePreventIce = true;
        yield return new WaitForSeconds(5);
        imageNoIce.SetActive(false);
        usePreventIce = false;
    }
    IEnumerator UseBayaSafre()
    {
        imageNoFire.SetActive(true);
        usePreventFire = true;
        yield return new WaitForSeconds(5);
        imageNoFire.SetActive(false);
        usePreventFire = false;
    }
    IEnumerator UseAntiHielo()
    {
        imageNoIce.SetActive(true);
        usePreventIce = true;
        yield return new WaitForSeconds(30);
        imageNoIce.SetActive(false);
        usePreventIce = false;
    }
    IEnumerator UseAntiQuemar()
    {
        imageNoFire.SetActive(true);
        usePreventFire = true;
        yield return new WaitForSeconds(30);
        imageNoFire.SetActive(false);
        usePreventFire = false;
    }
    IEnumerator UseGalletaLava()
    {
        imageNoIce.SetActive(true);
        usePreventIce = true;
        yield return new WaitForSeconds(60);
        imageNoIce.SetActive(false);
        usePreventIce = false;
    }
    IEnumerator UsePorcehelado()
    {
        imageNoFire.SetActive(true);
        usePreventFire = true;
        yield return new WaitForSeconds(60);
        imageNoFire.SetActive(false);
        usePreventFire = false;
    }
}
public class InventoryObject
{
    public ElementData element;
    public int quantity;
}
