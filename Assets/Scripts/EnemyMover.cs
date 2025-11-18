using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Movementype
{
    Patrol,
    Stationary,
    Spinner
}   

public class EnemyMover : Mover 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public Vector3 directionToMove = new Vector3(0, 0, Board.spacing);
    public Movementype movementType = Movementype.Stationary;

    public float standTime = 1f;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    protected override void Awake()
	{   
        base.Awake();
        faceDestination = true;
	}

    protected override void Start () 
	{
        base.Start();
    }

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------
    
    public void MoveOneTurn()
    {
        switch (movementType)
        {
            case Movementype.Stationary:
                Stand();
                break;
            case Movementype.Patrol:
                Patrol();
                break;
            case Movementype.Spinner:
                Spin();
                break;            
        }
    }

    void Patrol()
    {
        StartCoroutine(PatrolRoutine());
    }

    IEnumerator PatrolRoutine()
    {
        Vector3 startPos = new Vector3(m_currentNode.Coordinate.x, 0, m_currentNode.Coordinate.y);

        Vector3 newDest = startPos + transform.TransformVector(directionToMove);

        Vector3 nextDest = startPos + transform.TransformVector(directionToMove * 2);

        Move(newDest, 0f);

        while (isMoving)
            yield return null;

        Node newDestNode = m_board.FindNodeAt(newDest);
        Node nextDestNode = m_board.FindNodeAt(nextDest);

        if(nextDestNode == null  || !newDestNode.linkedNode.Contains(nextDestNode))
        {
            destination = startPos;
            FaceDestination();

            yield return new WaitForSeconds(rotateTime);
        }

        finishMovementEvent.Invoke();
    }

    void Stand()
    {
        StartCoroutine(StandRoutine());
    }

    IEnumerator StandRoutine()
    {
        yield return new WaitForSeconds(standTime);
        finishMovementEvent.Invoke();
    }

    void Spin()
    {
        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        destination = transform.position + transform.TransformVector(directionToMove * -1);
        FaceDestination();

        yield return new WaitForSeconds(rotateTime);

        finishMovementEvent.Invoke();
    }

    //----------------------------------------------------------------------

    #endregion
}
