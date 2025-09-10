using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElementObject : MonoBehaviour, IInteractuable
{
    public ElementData[] elements;
    public GameObject pokemonInstantiate;
    ElementData element;
    InventoryController inventoryController;
    private PlayerMovement mewtwo;
    ElementObject dropPoint;

    private void Start()
    {
        inventoryController = GetComponent<InventoryController>();
        mewtwo = FindObjectOfType<PlayerMovement>();
        dropPoint = this;
        int randomIndex = Random.Range(0, elements.Length);
        element = elements[randomIndex];
    }

    public string getInteractuableMessage()
    {
        return string.Format("Coger {0} ", element.name);
    }

    public void OnInteract()
    {
        InventoryController.instance.AddElement(element);
        Destroy(gameObject);
    }
    public void OnInteractFalsePokeball()
    {
        Instantiate(pokemonInstantiate, dropPoint.transform.position, Quaternion.Euler(Vector3.one));
        Destroy(gameObject);
    }
    public void OnInteractMoon()
    {
        mewtwo.transform.position = new Vector3(7500, -130, 500);
        Destroy(gameObject);
    }
}
