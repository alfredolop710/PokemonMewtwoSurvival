using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstantiateRandomPokemon : MonoBehaviour
{
    public GameObject[] pokemonPrefabs;
    public float xMin;
    public float xMax;
    public float zMin;
    public float zMax;
    GameObject pokemon;
    private float pokemonTime;
    private PlayerMovement mewtwo;
    // Start is called before the first frame update
    void Start()
    {
        pokemonTime = Time.time;
        mewtwo = FindObjectOfType<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position, mewtwo.transform.position);
        if (distance <= 200)
        {
            if (GameObject.FindGameObjectsWithTag("Pokemon").Length < 20)
            {
                if (Time.time - pokemonTime >= 1)
                {
                    pokemonTime = Time.time;
                    InstantiatePokemon();
                }
            }
        }
        
    }
    private void InstantiatePokemon()
    {
        int randomIndex = Random.Range(0, pokemonPrefabs.Length);
        pokemon = pokemonPrefabs[randomIndex];
        float positionX = Random.Range(xMin, xMax);
        float positionZ = Random.Range(zMin, zMax);
        Vector3 instantiatePosition = new Vector3(positionX, 0, positionZ) + transform.position;
        Instantiate(pokemon, instantiatePosition, Quaternion.identity);
    }
}
