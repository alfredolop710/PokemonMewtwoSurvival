using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackController : MonoBehaviour
{
    public Transform attackInitPoint;

    public float attackSpeed;
    public float attackFrequency;
    private float lastTimeAttack;

    public GameObject attackPrefab;
    public GameObject attackPrefab2;
    private Animator animation;
    public bool mt = false;
    public GameObject textCantAttack;

    private void Awake()
    {
        animation = GetComponent<Animator>();
    }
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
        animation.SetTrigger("Attack");
        lastTimeAttack = Time.time;
        Invoke("LaunchAttack", 0.7f);
    }
    public void Attack2()
    {
        if (mt == true) {
            animation.SetTrigger("Attack2");
            lastTimeAttack = Time.time;
            Invoke("LaunchAttack2", 0.7f);
        }
        else { StartCoroutine(TextAttack()); }
    }
    public void LaunchAttack()
    {
        GameObject bola = Instantiate(attackPrefab);
        bola.transform.position = attackInitPoint.position;
        bola.transform.rotation = attackInitPoint.rotation;
        bola.GetComponent<Rigidbody>().velocity = attackInitPoint.forward * attackSpeed;
    }
    public void LaunchAttack2()
    {
        /*GameObject bola = Instantiate(attackPrefab2);
        bola.transform.position = attackInitPoint.position;
        bola.transform.rotation = attackInitPoint.rotation;
        bola.transform.Translate(attackInitPoint.forward * attackSpeed);
        bola.GetComponent<Rigidbody>().velocity = attackInitPoint.forward * attackSpeed;*/
        for (int i = 0; i < 5; i++)
        {
            float offsetValue = (i - 4 / 2f) * 0.5f;
            Vector3 offset = attackInitPoint.right * offsetValue;
            GameObject cubo = Instantiate(attackPrefab2);
            cubo.transform.position = attackInitPoint.position + offset;
            cubo.transform.rotation = attackInitPoint.rotation;
            cubo.GetComponent<Rigidbody>().velocity = attackInitPoint.forward * attackSpeed;
        }
    }
    IEnumerator TextAttack()
    {
        textCantAttack.SetActive(true);
        yield return new WaitForSeconds(2);
        textCantAttack.SetActive(false);
    }
}
