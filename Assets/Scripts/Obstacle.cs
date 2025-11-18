using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public Color obstacleColor;
    public float width = 0.5f;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
    private void OnDrawGizmos()
    {
        Gizmos.color = obstacleColor;
        Gizmos.DrawCube(transform.position, new Vector3(width, width, width));
    }

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------



    //--------------------------------------
    #endregion
}
