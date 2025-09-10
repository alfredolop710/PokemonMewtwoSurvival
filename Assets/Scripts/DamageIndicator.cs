using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageIndicator : MonoBehaviour
{
    public Image damageBorder;
    public float apearanceSpeed;

    public Coroutine disappear;

    public void Appear()
    {
        if(disappear != null)
        {
            StopCoroutine(disappear);
        }
        damageBorder.enabled = true;
        damageBorder.color = Color.white;
        disappear = StartCoroutine(Disappear());
    }

    IEnumerator Disappear()
    {
        float alpha = 1.0f;
        while (alpha > 0.0f)
        {
            alpha -= (1.0f/apearanceSpeed) * Time.deltaTime;
            damageBorder.color = new Color(1.0f, 1.0f, 1.0f, alpha);
            yield return null;
        }
        damageBorder.enabled = false;
    }

}
