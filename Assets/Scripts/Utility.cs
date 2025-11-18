using UnityEngine;

public class Utility
{
    #region Script Summary
    //--------------------------------------
    //this script is
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------
    
    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
   

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public static Vector2 Vector2Round(Vector2 inputVector)
    {
        return new Vector2(Mathf.Round(inputVector.x), Mathf.Round(inputVector.y));
    }
    
    public static Vector3 Vector3Round(Vector3 inputVector)
    {
        return new Vector3(Mathf.Round(inputVector.x), Mathf.Round(inputVector.y), Mathf.Round(inputVector.z));
    }

    //--------------------------------------
    #endregion
}
