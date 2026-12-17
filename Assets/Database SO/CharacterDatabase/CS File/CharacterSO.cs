using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "CharacterDatabase/CharacterSO)")]
public class CharacterSO : ScriptableObject
{
    public Sprite chaIcon;
    public string chaId;
    public GameObject chaModel;
    public string chaName;
    public float chaBaseHp;
    public float chaBaseDmg;
    public float chaBaseDfs;
    public float meleeSpeed;
    public float walkSpeed;
    public int turnPointPlayer;

    [Tooltip("ประเภทอาวุธที่ถนัด (none = สวมไม่ได้)")]
    public Itemtype weaponType = Itemtype.none;
}
