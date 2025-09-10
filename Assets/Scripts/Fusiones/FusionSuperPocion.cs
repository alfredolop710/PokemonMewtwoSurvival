using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionSuperPocion : MonoBehaviour
{
    public GameObject hiperPocion;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("AguaFresca"))
        {
            Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
            Instantiate(hiperPocion, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
