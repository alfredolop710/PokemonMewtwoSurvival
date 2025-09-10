using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderPorteria : MonoBehaviour
{
    public GameObject pokeballs;
    public AudioClip golaso;
    public GameObject mewtwo;
    // Start is called before the first frame update
    void Start()
    {
        pokeballs.SetActive(false);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pokeball"))
        {
            mewtwo.GetComponent<AudioSource>().PlayOneShot(golaso);
            pokeballs.SetActive(true);
            Destroy(gameObject);
        }
    }
}
