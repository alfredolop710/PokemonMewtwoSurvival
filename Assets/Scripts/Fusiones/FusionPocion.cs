using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionPocion : MonoBehaviour
{
    public GameObject superPocion;
    public GameObject aguaFresca;
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
        if (collision.gameObject.CompareTag("ZumoBaya"))
        {
            Instantiate(superPocion, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BotellaAgua"))
        {
            Instantiate(aguaFresca, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
