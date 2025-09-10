using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionCristal : MonoBehaviour
{
    public GameObject boteVacio;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cristal"))
        {
            if (gameObject.GetInstanceID() < collision.gameObject.GetInstanceID())
            {
                Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
                Instantiate(boteVacio, instantiatePosition, Quaternion.Euler(Vector3.one));
                Destroy(gameObject);
                Destroy(collision.gameObject);
            }
        }
    }
}
