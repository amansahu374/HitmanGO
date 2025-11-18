using System.Collections;
using UnityEngine;

public class Link : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public float borderWidth = 0.1f; 
    public float lineThickness = 0.25f; 
    public float scaleTime = 1f; 
    public float delay = 1f;

    public iTween.EaseType easeType = iTween.EaseType.easeOutSine;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    private void Start()
    {

    }

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    public void DrawLink(Vector3 startPos, Vector3 endPos)
    {
        transform.localScale = new Vector3(lineThickness, 1, 0);

        Vector3 dirVector = endPos - startPos;
        float zScale = dirVector.magnitude - 2 * borderWidth;

        transform.rotation = Quaternion.LookRotation(dirVector);
        transform.position += transform.forward * borderWidth;
        
        iTween.ScaleTo(gameObject, iTween.Hash(
            "z", zScale,
            "delay",delay,
            "easetype",easeType,
            "time", scaleTime));
    }

    //--------------------------------------
    #endregion
}
