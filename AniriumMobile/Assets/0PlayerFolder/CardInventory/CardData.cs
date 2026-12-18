using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Card")]
public class CardData : ScriptableObject
{
    [field: SerializeField] public string Title { get; private set; }

    [field: SerializeField] public string Description { get; private set; }

    [field: SerializeField] public Sprite Image { get; private set; }
    [field: SerializeField] public bool IsThowable { get; private set; }
    [field: SerializeField] public bool IsPotionnn { get; private set; }
    [field: SerializeField] public CardData nextState { get; private set; }

    [field: SerializeField] public int[] CardId { get; private set; }
  //  [field: SerializeField] public GameObject Original { get; private set; }
}
