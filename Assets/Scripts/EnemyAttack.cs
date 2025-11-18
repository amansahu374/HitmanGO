using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    private PlayerManager m_playerManager;

	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake()
	{
        m_playerManager = FindObjectOfType<PlayerManager>();
	}
   
    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public void Attack()
    {
        if (m_playerManager)
        {
            m_playerManager.Die();
        }
    }

    //----------------------------------------------------------------------

    #endregion
}
