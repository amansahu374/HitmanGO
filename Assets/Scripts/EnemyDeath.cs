using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeath : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public Vector3 offscreenOffset = new Vector3(0, 10, 0);

    Board m_board;

    public float deathDelay = 0f;
    public float offscreenDelay = 1f;

    public iTween.EaseType easeType = iTween.EaseType.easeInOutQuint;
    public float moveTime = 0.5f;

	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake()
	{
        m_board = FindObjectOfType<Board>();
	}
    
    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public void MoveOffscreen(Vector3 target)
    {
        iTween.MoveTo(gameObject, iTween.Hash(
            "x",target.x,
            "y",target.y,
            "z",target.z,
            "time", moveTime,
            "easetype", easeType));
    }

    public void Die()
    {
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        yield return new WaitForSeconds(deathDelay);

        Vector3 offscreenPos = transform.position + offscreenOffset;

        MoveOffscreen(offscreenOffset);

        yield return new WaitForSeconds(moveTime + offscreenDelay);

        if(m_board.capturePosition.Count > 0 && m_board.CurrentCapturePosition < m_board.capturePosition.Count)
        {
            Vector3 capturePos = m_board.capturePosition[m_board.CurrentCapturePosition].position;
            transform.position = capturePos + offscreenOffset;

            MoveOffscreen(capturePos);
            yield return new WaitForSeconds(moveTime + offscreenDelay);

            m_board.CurrentCapturePosition++;
            Mathf.Clamp(m_board.CurrentCapturePosition, 0, m_board.capturePosition.Count - 1);
        }

    }

    //----------------------------------------------------------------------

    #endregion
}
