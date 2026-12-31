using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Minigame")]
public class MinigameData : ScriptableObject
{
    [field: SerializeField] public int MinigameID{ get; private set; }

    [field: SerializeField] public Sprite MinigameImage { get; private set; }
    [field: SerializeField] public Sprite ScrollBackgroungImage { get; private set; }
    //[field: SerializeField] public CardData nextState { get; private set; }

  //  [field: SerializeField] public GameObject Original { get; private set; }
}
