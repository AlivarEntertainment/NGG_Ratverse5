using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Vagabond")]
public class VagabondData : ScriptableObject
{
    [field: SerializeField] public int Minigame_Reward{ get; private set; }
    [field: SerializeField] public int Object_Reward{ get; private set; }
    [field: SerializeField] public GameObject Minigame { get; private set; }
    [field: SerializeField] public string TargetObject { get; private set; }
    [field: SerializeField] public Sprite ImageV { get; private set; }
}
