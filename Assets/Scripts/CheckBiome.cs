using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckBiome : MonoBehaviour
{
    private IndicatorsController indicators;
    private InventoryController inventoryController;
    // Start is called before the first frame update
    void Start()
    {
        indicators = GetComponent<IndicatorsController>();
        inventoryController = GetComponent<InventoryController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("BiomaVolcan"))
        {
            indicators.thirst.damageIndex = 15;
        }
        if (other.CompareTag("BiomaDesierto"))
        {
            indicators.thirst.damageIndex = 7;
            indicators.hunger.damageIndex = 5;
        }
        if (other.CompareTag("BiomaMontaña"))
        {
            indicators.hunger.damageIndex = 5;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("BiomaVolcan"))
        {
            indicators.thirst.damageIndex = 4;
        }
        if (other.CompareTag("BiomaDesierto"))
        {
            indicators.thirst.damageIndex = 4;
            indicators.hunger.damageIndex = 2;
        }
        if (other.CompareTag("BiomaMontaña"))
        {
            indicators.hunger.damageIndex = 2;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (inventoryController.usePreventFire == false)
        {
            if (other.CompareTag("BiomaVolcan"))
            {
                indicators.thirst.damageIndex = 15;
            }
            if (other.CompareTag("BiomaDesierto"))
            {
                indicators.thirst.damageIndex = 7;
                indicators.hunger.damageIndex = 5;
            }
            if (other.CompareTag("BiomaMontaña"))
            {
                indicators.hunger.damageIndex = 5;
            }
        }
    }
}
