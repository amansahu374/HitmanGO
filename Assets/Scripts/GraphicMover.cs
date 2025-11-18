using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GraphicMoverMode
{
    MoveTo,
    ScaleTo,
    MoveFrom
}

public class GraphicMover : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public GraphicMoverMode mode;

    public Transform startXForm; 
    public Transform endXForm;

    public float moveTime = 1f;
    public float delay = 1f;
    public iTween.EaseType easeType = iTween.EaseType.easeOutExpo;
    public iTween.LoopType loopType = iTween.LoopType.none;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    private void Awake()
    {
        if (!endXForm)
        {
            endXForm = new GameObject(name + "XFormEnd").transform;

            endXForm.position = transform.position;
            endXForm.localScale = transform.localScale;
            endXForm.rotation = transform.rotation;
        }
        if (!startXForm)
        {
            startXForm = new GameObject(name + "XFormStart").transform;

            startXForm.position = transform.position;
            startXForm.localScale = transform.localScale;
            startXForm.rotation = transform.rotation;
        }
        ResetMode();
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
     
    public void ResetMode()
    {
        switch (mode)
        {
            case GraphicMoverMode.MoveTo:
                transform.position = startXForm.position;
                break;
            case GraphicMoverMode.ScaleTo:
                transform.localScale = startXForm.localScale;
                break;
            case GraphicMoverMode.MoveFrom:
                transform.position = endXForm.position;
                break;
            default:
                break;
        }
    }

    public void Move()
    {
        switch (mode)
        {
            case GraphicMoverMode.MoveTo:
                iTween.MoveTo(gameObject, iTween.Hash(
                    "position", endXForm.position,
                    "time", moveTime,
                    "delay", delay,
                    "easetype", easeType,
                    "looptype", loopType));
                break;
            case GraphicMoverMode.ScaleTo:
                iTween.ScaleTo(gameObject, iTween.Hash(
                   "scale", endXForm.localScale,
                   "time", moveTime,
                   "delay", delay,
                   "easetype", easeType,
                   "looptype", loopType));
                break;
            case GraphicMoverMode.MoveFrom:
                iTween.MoveFrom(gameObject, iTween.Hash(
                   "position", startXForm.position,
                   "time", moveTime,
                   "delay", delay,
                   "easetype", easeType,
                   "looptype", loopType));
                break;
            default:
                break;
        }
    }

    //----------------------------------------------------------------------

    #endregion
}
