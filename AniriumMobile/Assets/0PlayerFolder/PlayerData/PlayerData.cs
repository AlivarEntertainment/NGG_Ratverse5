using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Player")]
public class PlayerData : ScriptableObject
{
    [field: SerializeField] public int PlayerId{ get; private set; }
    //[field: SerializeField] public string PlayerName{ get; private set; }
    [field: SerializeField] public GameObject PlayerGameObject { get; private set; }

    //[field: SerializeField] public Sprite Image { get; private set; }
    //[field: SerializeField] public CardData nextState { get; private set; }

  //  [field: SerializeField] public GameObject Original { get; private set; }
}
