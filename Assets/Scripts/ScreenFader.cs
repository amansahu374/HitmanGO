using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(MaskableGraphic))]
public class ScreenFader : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public Color solidColor = Color.white;
    public Color clearColor = new Color(1, 1, 1, 0);
    
    public float delay;
    public float timeToFade;
    public iTween.EaseType easeType = iTween.EaseType.easeOutExpo;

    MaskableGraphic graphic;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    private void Awake()
    {
        graphic = GetComponent<MaskableGraphic>();
    }

    void Start () 
	{
        //--------- variable definitions ------------

        //-------------------------------------------
    }
    
    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    void UpdateColor(Color newColor)
    {
        graphic.color = newColor;
    }

    public void FadeOff()
    {
        iTween.ValueTo(gameObject,iTween.Hash(
            "from", solidColor,
            "to", clearColor,
            "time", timeToFade,
            "delat", delay,
            "easetype", easeType,
            "onupdate", "UpdateColor"));
    }

    public void FadeOn()
    {
        iTween.ValueTo(gameObject,iTween.Hash(
            "from", clearColor,
            "to", solidColor,
            "time", timeToFade,
            "delat", delay,
            "easetype", easeType,
            "onupdate", "UpdateColor"));
    }

    //----------------------------------------------------------------------

    #endregion
}
