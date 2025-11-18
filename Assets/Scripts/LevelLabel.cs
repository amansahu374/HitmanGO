using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class LevelLabel : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    Text m_text;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    private void Awake()
    {
        m_text = GetComponent<Text>();
    }

    void Start()
    {
        m_text.text = SceneManager.GetActiveScene().name;
    }

    /*
    void Update () {
		
	}
    */

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    //--------------------------------------
    #endregion
}
