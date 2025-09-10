using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionAntiHielo : MonoBehaviour
{
    public GameObject galletaLava;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Galleta"))
        {
            Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
            Instantiate(galletaLava, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
