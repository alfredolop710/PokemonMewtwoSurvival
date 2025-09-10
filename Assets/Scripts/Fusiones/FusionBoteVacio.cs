using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionBoteVacio : MonoBehaviour
{
    public GameObject pocion;
    public GameObject despertar;
    public GameObject antihielo;
    public GameObject antiquemar;
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
        if (collision.gameObject.CompareTag("Planta"))
        {
            Instantiate(pocion, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BayaAtania"))
        {
            Instantiate(despertar, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BayaPerasi"))
        {
            Instantiate(antihielo, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BayaSafre"))
        {
            Instantiate(antiquemar, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
