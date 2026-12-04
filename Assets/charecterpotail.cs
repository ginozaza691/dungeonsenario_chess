using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class charecterpotail : MonoBehaviour
{
[SerializeField] Image[] playerPotail;

private void Start() {
    for (int i = 0; i < playerPotail.Count(); i++)
        {

            if (i < 0)
            {

                Transform child = playerSwich.Instance.allplayer.GetChild(i);
                

                playerPotail[i].sprite = child.GetComponent<PlayerStatus>().chaIcon;
            }
        }
}
}
