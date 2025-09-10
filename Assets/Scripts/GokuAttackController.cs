using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GokuAttackController : MonoBehaviour
{
    public Transform attackInitPoint;

    public float attackSpeed;
    public float attackFrequency;
    private float lastTimeAttack;

    public GameObject attackPrefab;

    public bool CanAttack()
    {
        if (Time.time - lastTimeAttack >= attackFrequency)
        {
            return true;
        }
        return false;
    }
    public void Attack()
    {
        lastTimeAttack = Time.time;
        Invoke("LaunchAttack", 0.7f);
    }
    public void LaunchAttack()
    {
        GameObject bola = Instantiate(attackPrefab);
        bola.transform.position = attackInitPoint.position;
        bola.transform.rotation = attackInitPoint.rotation;
        bola.GetComponent<Rigidbody>().velocity = attackInitPoint.forward * attackSpeed;
    }
}
