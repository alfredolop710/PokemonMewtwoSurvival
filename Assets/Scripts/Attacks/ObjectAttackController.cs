using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectAttackController : MonoBehaviour
{
    public int damageAttack;
    public GameObject maderaPrefab;
    public GameObject piedraPrefab;
    public GameObject fuegoPrefab;
    public GameObject cristalPrefab;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, 6);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pokemon"))
        {
            collision.gameObject.GetComponent<EnemyController>().DamagePsEnemy(damageAttack);
            if (collision.gameObject.GetComponent<EnemyController>().ps > 0)
            {
                collision.gameObject.GetComponent<Animator>().SetTrigger("IsAttacked");
            }
        }
        if (collision.gameObject.CompareTag("Pokemon1Object"))
        {
            collision.gameObject.GetComponent<Enemy1ObjectController>().DamagePsEnemy(damageAttack);
            if (collision.gameObject.GetComponent<Enemy1ObjectController>().ps > 0)
            {
                collision.gameObject.GetComponent<Animator>().SetTrigger("IsAttacked");
            }
        }
        if (collision.gameObject.CompareTag("Goku"))
        {
            collision.gameObject.GetComponent<GokuController>().DamagePsEnemy(damageAttack);
        }
        if (collision.gameObject.CompareTag("BloqueMadera"))
        {
            int randomIndex = Random.Range(0, 4);
            if (randomIndex == 2)
            {
                Instantiate(maderaPrefab, collision.transform.position, Quaternion.Euler(Vector3.one));
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BloquePiedra"))
        {
            int randomIndex = Random.Range(0, 4);
            if (randomIndex == 2)
            {
                Instantiate(piedraPrefab, collision.transform.position, Quaternion.Euler(Vector3.one));
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BloqueLava"))
        {
            int randomIndex = Random.Range(0, 4);
            if (randomIndex == 2)
            {
                Instantiate(fuegoPrefab, collision.transform.position, Quaternion.Euler(Vector3.one));
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("BloqueCristal"))
        {
            int randomIndex = Random.Range(0, 4);
            if (randomIndex == 2)
            {
                Instantiate(cristalPrefab, collision.transform.position, Quaternion.Euler(Vector3.one));
            }
            Destroy(collision.gameObject);
        }
        Destroy(gameObject);
    }

}
