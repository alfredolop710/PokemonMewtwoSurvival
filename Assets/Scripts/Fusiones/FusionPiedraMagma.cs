using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionPiedraMagma : MonoBehaviour
{
    public GameObject galleta;
    public GameObject cristal;
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
        if (collision.gameObject.CompareTag("Planta"))
        {
            Instantiate(galleta, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Arena"))
        {   
            Instantiate(cristal, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
