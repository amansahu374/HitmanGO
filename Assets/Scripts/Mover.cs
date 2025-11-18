using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Mover : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public Vector3 destination;
    public iTween.EaseType easeType = iTween.EaseType.easeInOutBack;
    public bool isMoving = false;
    public float movingSpeed;
    public float iTweenDelay;

    public bool faceDestination = false;
    public float rotateTime = 0.5f;

    protected Board m_board;
    protected Node m_currentNode;
    public Node CurrentNode { get { return m_currentNode; } }

    public UnityEvent finishMovementEvent;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    protected virtual void Awake()
	{
        m_board = FindObjectOfType<Board>();
    }

    protected virtual void Start () 
	{
        UpdateCurrentNode();
    }

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public void Move(Vector3 destinationPos, float delay = 0.25f)
    {
        if (isMoving)
            return;

        if (m_board)
        {
            Node targetNode = m_board.FindNodeAt(destinationPos);

            if (targetNode && m_currentNode)
            {
                if (m_currentNode.linkedNode.Contains(targetNode))
                    StartCoroutine(MoveRoutine(destinationPos, iTweenDelay));
                else
                    Debug.Log("can't move to : " +targetNode.name);
            }
        }
    }

    protected virtual IEnumerator MoveRoutine(Vector3 destinationPos, float delay)
    {
        isMoving = true;
        destination = destinationPos;

        if (faceDestination)
        {
            FaceDestination();
            yield return new WaitForSeconds(.25f);
        }

        yield return new WaitForSeconds(delay);

        iTween.MoveTo(gameObject, iTween.Hash(
            "x", destinationPos.x,
            "y", destinationPos.y,
            "z", destinationPos.z,
            "delay", iTweenDelay,
            "easetype", easeType,
            "speed", movingSpeed));

        while (Vector3.Distance(transform.position, destinationPos) > 0.01f)
            yield return null;

        iTween.Stop(gameObject);

        transform.position = destinationPos;
        isMoving = false;

        UpdateCurrentNode();
    }

    public void MoveLeft()
    {
        Vector3 newPos = transform.position + new Vector3(-Board.spacing, 0, 0);
        Move(newPos, 0);
    }

    public void MoveRight()
    {
        Vector3 newPos = transform.position + new Vector3(Board.spacing, 0, 0);
        Move(newPos, 0);
    }

    public void MoveForward()
    {
        Vector3 newPos = transform.position + new Vector3(0, 0, Board.spacing);
        Move(newPos, 0);
    }

    public void MoveBackward()
    {
        Vector3 newPos = transform.position + new Vector3(0, 0, -Board.spacing);
        Move(newPos, 0);
    }

    public void InitBoard()
    {
        m_board.PlayerNode.InitNode();
    }

    protected void UpdateCurrentNode()
    {
        if (m_board)
        {
            m_currentNode = m_board.FindNodeAt(transform.position);
        }
    }

    protected void FaceDestination()
    {
        Vector3 direction = destination - transform.position;
        Quaternion rotation = Quaternion.LookRotation(direction);

        iTween.RotateTo(gameObject, iTween.Hash(
            "y", rotation.eulerAngles.y,
            "time", rotateTime,
            "easetype", easeType));
    }

    //----------------------------------------------------------------------

    #endregion
}
