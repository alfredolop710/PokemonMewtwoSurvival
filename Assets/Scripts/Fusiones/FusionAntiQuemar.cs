using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FusionAntiQuemar : MonoBehaviour
{
    public GameObject porcehelado;
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + gameObject.transform.position;
        if (collision.gameObject.CompareTag("HeladoBayaAranja"))
        {
            Instantiate(porcehelado, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("HeladoBayaAtania"))
        {
            Instantiate(porcehelado, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("HeladoBayaPerasi"))
        {
            Instantiate(porcehelado, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("HeladoBayaSafre"))
        {
            Instantiate(porcehelado, instantiatePosition, Quaternion.Euler(Vector3.one));
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
