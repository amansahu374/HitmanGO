using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerDeath : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public string playerDeathTrigger = "IsDead";

    private Animator playerAnimController;

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    private void Awake()
    {
        playerAnimController = GetComponent<Animator>();
    }

    public void Die()
    {
        if (playerAnimController)
        {
            playerAnimController.SetTrigger(playerDeathTrigger);
        }
    }

    //----------------------------------------------------------------------

    #endregion
}
