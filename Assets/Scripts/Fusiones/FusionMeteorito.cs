using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionMeteorito : MonoBehaviour
{
    public GameObject mediaOrbe;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Meteorito"))
        {
            if (gameObject.GetInstanceID() < collision.gameObject.GetInstanceID())
            {
                Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
                Instantiate(mediaOrbe, instantiatePosition, Quaternion.Euler(Vector3.one));
                Destroy(gameObject);
                Destroy(collision.gameObject);
            }
        }
    }
}
