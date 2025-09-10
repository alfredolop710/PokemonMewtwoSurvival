using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionFuego : MonoBehaviour
{
    public GameObject piedraMagma;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("RocaDura"))
        {
            Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
            Instantiate(piedraMagma, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
