using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public float H { get { return m_h; } }
    private float m_h;

    public float V { get { return m_v; } }
    private float m_v;
    
    public bool InputEnabled { get { return inputEnabled; } set { inputEnabled = value; } }
    private bool inputEnabled = false;
    
	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Start () 
	{
        //--------- variable definitions ------------

        //-------------------------------------------
    }
    
	public void GetKeyInput() 
	{
        if (inputEnabled)
        {
            m_h = Input.GetAxisRaw("Horizontal");
            m_v = Input.GetAxisRaw("Vertical");
        }
        else
        {
            m_h = 0;
            m_v = 0;
        }
	}
	

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    //----------------------------------------------------------------------

    #endregion
}
