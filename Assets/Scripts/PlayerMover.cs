using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMover : Mover 
{
    #region Script's Summary
    //This script is taking position and moving the player to a new position
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------
   
    PlayerCompass m_playerCompass;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    protected override void Awake()
    {
        base.Awake();
        m_playerCompass = FindObjectOfType<PlayerCompass>();
    }

    protected override void Start () 
	{
        base.Start();
        UpdateBoard();
    }

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------
    
    protected override IEnumerator MoveRoutine(Vector3 destination, float delay)
    {
        if(m_playerCompass)
            m_playerCompass.ShowArrows(false);

        yield return StartCoroutine(base.MoveRoutine(destination, delay));

        UpdateBoard();

        if(m_playerCompass)
            m_playerCompass.ShowArrows(true);

        finishMovementEvent.Invoke();
    }

    void UpdateBoard()
    {
        m_board.UpdatePlayerNode();
    }

    //----------------------------------------------------------------------

    #endregion
}
