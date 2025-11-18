using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PostProcessing;

public class EndScreen : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public PostProcessingProfile defaultProfile;
    public PostProcessingProfile blurProfile;
    public PostProcessingBehaviour cameraPostProcess;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    void Start () 
	{
        //--------- variable definitions ------------

        //-------------------------------------------
    }
    
    /*
	void Update () 
	{

	}
	*/

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public void EnableCameraBlur(bool state)
    {
        cameraPostProcess.profile = state ? blurProfile : defaultProfile;
    }

    //----------------------------------------------------------------------

    #endregion
}
