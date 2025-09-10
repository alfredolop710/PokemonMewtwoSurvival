using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionCoco : MonoBehaviour
{
    public GameObject zumoBaya;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("BayaAranja"))
        {
            Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
            Instantiate(zumoBaya, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
