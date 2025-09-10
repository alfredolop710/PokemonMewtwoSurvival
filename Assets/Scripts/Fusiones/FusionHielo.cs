using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionHielo : MonoBehaviour
{
    public GameObject heladoBayaAranja;
    public GameObject heladoBayaAtania;
    public GameObject heladoBayaPerasi;
    public GameObject heladoBayaSafre;
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
        if (collision.gameObject.CompareTag("BayaAranja"))
        {
            Instantiate(heladoBayaAranja, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BayaAtania"))
        {
            Instantiate(heladoBayaAtania, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BayaPerasi"))
        {
            Instantiate(heladoBayaPerasi, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BayaSafre"))
        {
            Instantiate(heladoBayaSafre, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
