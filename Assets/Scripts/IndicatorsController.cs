using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using UnityEngine.SceneManagement;

public class IndicatorsController : MonoBehaviour, IDamage
{
    public Indicators health;
    public Indicators hunger;
    public Indicators thirst;
    public Indicators sleep;

    public float reduceHealthWithHunger;
    public float reduceHealthWithThirst;
    public TextMeshProUGUI healthText;
    public GameObject reviveImage;

    public UnityEvent onSufferDamage;
    public bool revive = false;
    private Animator animation;
    private PlayerMovement mewtwo;
    // Start is called before the first frame update
    void Start()
    {
        health.actualValue = health.initValue;
        hunger.actualValue = hunger.initValue;
        thirst.actualValue = thirst.initValue;
        sleep.actualValue = sleep.initValue;
        reviveImage.GetComponent<Image>().enabled = false;
        animation = GetComponent<Animator>();
        mewtwo = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (revive == true)
        {
           reviveImage.GetComponent<Image>().enabled = true;
        }
        hunger.Remove(hunger.damageIndex * Time.deltaTime);
        thirst.Remove(thirst.damageIndex * Time.deltaTime);
        sleep.Remove(sleep.damageIndex * Time.deltaTime);

        if (hunger.actualValue == 0.0f)
        {
            health.Remove(reduceHealthWithHunger * Time.deltaTime);
        }
        if (thirst.actualValue == 0.0f)
        {
            health.Remove(reduceHealthWithThirst * Time.deltaTime);
        }
        if (sleep.actualValue == 0.0f)
        {
            mewtwo.speed = 4;
        }

        if (health.actualValue == 0.0f)
        {
            Morir();
        }
        healthText.text = ((int)health.actualValue).ToString() + " / " + health.maxValue;
        health.barUI.fillAmount = health.GetPercentage();
        hunger.barUI.fillAmount = hunger.GetPercentage();
        thirst.barUI.fillAmount = thirst.GetPercentage();
        sleep.barUI.fillAmount = sleep.GetPercentage();
        if (health.barUI.fillAmount >= 0.5)
        {
            health.barUI.color = Color.green;
        }
        else if (health.barUI.fillAmount < 0.5 && health.barUI.fillAmount >= 0.2)
        {
            health.barUI.color = Color.yellow;
        }
        else if (health.barUI.fillAmount < 0.2)
        {
            health.barUI.color = Color.red;
        }
    }
    public void RestoreHealth(float quantity)
    {
        health.Add(quantity);
    }
    public void Eat(float quantity)
    {
        hunger.Add(quantity);
    }
    public void Drink(float quantity)
    {
        thirst.Add(quantity);
    }
    public void Sleep(float quantity)
    {
        sleep.Add(quantity);
    }
    public void ProduceDamage(float quantity)
    {
        health.Remove(quantity);
        onSufferDamage?.Invoke();
    }

    private void Morir()
    {
        if (revive == true)
        {
            reviveImage.GetComponent<Image>().enabled = false;
            revive = false;
            Drink(1000);
            Eat(1000);
            RestoreHealth(1000);
        }
        else
        {
            animation.Play("Fight_lost");
            Debug.Log("El juegador ha muerto");
            StartCoroutine(Muelte());
        }
    }
    IEnumerator Muelte()
    {
        yield return new WaitForSeconds(1.4f);
        SceneManager.LoadScene("MenuMuerte");
    }
}
[System.Serializable]
public class Indicators
{
    [HideInInspector]
    public float actualValue;
    public float maxValue;
    public float initValue;
    public float recoveryIndex;
    public float damageIndex;
    public Image barUI;

    public void Add(float quantity)
    {
        actualValue = Mathf.Min(actualValue + quantity, maxValue);
    }
    public void Remove(float quantity)
    {
        actualValue = Mathf.Max(actualValue - quantity, 0);
    }
    public float GetPercentage()
    {
        return actualValue / maxValue;
    }
}
public interface IDamage
{
    void ProduceDamage(float quantityDamage);
}
