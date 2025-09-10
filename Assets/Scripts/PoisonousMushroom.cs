using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonousMushroom : MonoBehaviour
{
    public int poisonQuantity;
    public float damageIndex;
    private List<IDamage> listToDamage = new List<IDamage>();
    // Start is called before the first frame update
    private void Start()
    {
        StartCoroutine(ManageDamage());
    }

    IEnumerator ManageDamage()
    {
        while (true)
        {
            for (int i = 0; i < listToDamage.Count; i++)
            {
                listToDamage[i].ProduceDamage(poisonQuantity);
            }
            yield return new WaitForSeconds(damageIndex);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<IDamage>() != null)
        {
            listToDamage.Add(collision.gameObject.GetComponent<IDamage>());
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.GetComponent<IDamage>() != null)
        {
            listToDamage.Remove(collision.gameObject.GetComponent<IDamage>());
        }
    }
}
