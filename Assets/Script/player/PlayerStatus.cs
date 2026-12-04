using System.IO;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
   [SerializeField] public Sprite chaIcon;
[SerializeField] CharacterSO characterSO;
[SerializeField] public float maxHealth;
[SerializeField] public float damge;
[SerializeField] public float defence; 
[SerializeField] public float meleeSpeed;
[SerializeField] public float walkspeed;
[SerializeField]public float totalDmg;
[SerializeField]public string Name;


private void Awake() {
   maxHealth = characterSO.chaBaseHp;
   damge = characterSO.chaBaseDmg;
   defence = characterSO.chaBaseDfs;
   meleeSpeed = characterSO.meleeSpeed;
   chaIcon = characterSO.chaIcon;
   walkspeed = characterSO.walkSpeed;
   totalDmg = GetComponent<playerAttack>().totalDmg;
   Name = characterSO.chaName;
}
}
