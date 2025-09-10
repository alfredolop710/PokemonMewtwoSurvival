using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TypeElements
{
    Hunger, FreshWater, Bed, Jager, Potion, SuperPotion, HiperPotion, MaxPotion, Lemonade, Teleporter, EmptyBottle, Coconut, Rocadura, Rocamagma, Cristal, PlantaMedicinal, Revivir,
    Fire, SandBag, BayaAranja, BayaPerasi, BayaAtania, BayaSafre, Antihielo, Antiquemar, Despertar, Madera, Meteorito, MediaOrbe, OrbePsiquica, OrbeSiniestra, MTPsicocarga, Lana, Cafe,
    TrozoHielo, HeladoBayaAranja, HeladoBayaPerasi, HeladoBayaSafre, HeladoBayaAtania, PorceHelado, Galleta, GalletaLava, Platano, BotellaAgua, Hilo, ZumoBaya, RestTodo, PokeFlauta
}
[CreateAssetMenu(fileName ="Elements", menuName ="New Element")]
public class ElementData : ScriptableObject
{
    [Header("Info")]
    public string name;
    public string description;
    public Sprite icon;
    public GameObject dropPrefab;

    public TypeElements type;
}
