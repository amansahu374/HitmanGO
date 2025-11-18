using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    protected GameManager m_gameManager;

    protected bool m_isTurnComplete = false;
    public bool IsTurnComplete { get { return m_isTurnComplete; } set { m_isTurnComplete = value; } }

	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	protected virtual void Awake()
	{
        m_gameManager = FindObjectOfType<GameManager>();
	}
    
    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public virtual void FinishTurn()
    {
        m_isTurnComplete = true;

        if (m_gameManager)
        {
            m_gameManager.UpdateTurn();
        }
    }

    //----------------------------------------------------------------------

    #endregion
}
