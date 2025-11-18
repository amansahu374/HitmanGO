using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySensor : MonoBehaviour 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public Vector3 directionToSearch = new Vector3(0, 0, 2);

    Node m_nodeToSearch;
    Board m_board;

    bool m_foundPlayer = false;
    public bool FoundPlayer { get { return m_foundPlayer; } }

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    void Awake()
	{
        m_board = FindObjectOfType<Board>(); 
	}

	void Update () 
	{
    }

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public void UpdateSensor(Node enemyNode)
    {
        Vector3 worldSpacePositionToSearch = transform.TransformVector(directionToSearch) + transform.position;

        if (m_board)
        {
            m_nodeToSearch = m_board.FindNodeAt(worldSpacePositionToSearch);

            if (!enemyNode.linkedNode.Contains(m_nodeToSearch))
            {
                m_foundPlayer = false;
                return;
            }

            if(m_nodeToSearch == m_board.PlayerNode)
            {
                m_foundPlayer = true;
            }
        }
    }

    //----------------------------------------------------------------------

    #endregion
}
