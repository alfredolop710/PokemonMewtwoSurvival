using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAtackObject : MonoBehaviour
{
    public int damageAttack;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, 5);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<IndicatorsController>().ProduceDamage(damageAttack);
            if (collision.gameObject.GetComponent<IndicatorsController>().health.actualValue > 0)
            {
                collision.gameObject.GetComponent<Animator>().SetTrigger("IsAttacked");
            }
        }
        Destroy(gameObject);
    }
}
