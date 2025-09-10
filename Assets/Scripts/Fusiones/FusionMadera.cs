using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionMadera : MonoBehaviour
{
    public GameObject cama;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Lana"))
        {
            Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
            Instantiate(cama, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
