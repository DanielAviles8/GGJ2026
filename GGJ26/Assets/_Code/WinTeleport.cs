using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinTeleport : MonoBehaviour
{
    [SerializeField] private WinCondition winCondition;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
         {
        if (winCondition != null)
        {
            if(winCondition.getKeysToWin() == winCondition.getNeededKeysToWin() )
            {
                EndGame();
            }
        }
        }
    }

    private void EndGame()
    {
        //END OF THE GAME HERE, YAY
        Debug.Log("Win Game Text");
    }
}
