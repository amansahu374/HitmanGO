using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is managing the board 
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public static readonly float spacing = 2f;
    public static readonly Vector2[] directions =
    {
        new Vector2(spacing, 0),
        new Vector2(-spacing, 0),
        new Vector2(0, spacing),
        new Vector2(0, -spacing)
    };

    List<Node> m_allNodes = new List<Node>();
    public List<Node> AllNodes { get { return m_allNodes; } }
    
    Node m_playerNode;
    public Node PlayerNode { get { return m_playerNode; } }

    PlayerMover m_player;

    public List<Transform> capturePosition;
    int m_currentCapturePosition = 0;
    public int CurrentCapturePosition { get { return m_currentCapturePosition; } set { m_currentCapturePosition = value;} }

    Node m_goalNode;
    public Node GoalNode { get { return m_goalNode; } }

    public GameObject goalPrefab;
    public float drawGoalTime = 2f;
    public float drawGoalDelay = 2f;
    public iTween.EaseType drawGoaleaseType = iTween.EaseType.easeInExpo;

    public float capturePositionIconSize = 0.4f;
    public Color capturePositionIconColor = Color.red;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    private void Awake()
    {
        m_player = FindObjectOfType<PlayerMover>();
        GetNodeList();
        m_goalNode = FindGoalNode();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = capturePositionIconColor;

        foreach (var position in capturePosition)
        {
            Gizmos.DrawCube(position.position, Vector3.one * capturePositionIconSize);
        }
    }

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    public void GetNodeList()
    {
        Node[] nList = FindObjectsOfType<Node>();
        m_allNodes = new List<Node>(nList);
    }

    public Node FindNodeAt(Vector3 destination)
    {
        Vector2 dest = Utility.Vector2Round(new Vector2(destination.x, destination.z));
        return m_allNodes.Find(n => n.Coordinate == dest);
    }

    public Node FindGoalNode()
    {
        return m_allNodes.Find(n => n.isLevelGoal);
    }

    public Node FindPlayerNode()
    {
        if (!m_player.isMoving) {
            return FindNodeAt(m_player.transform.position);
        }
        return null;
    }

    public List<EnemyManager> FindEnemiesAt(Node node)
    {
        List<EnemyManager> foundEnemies = new List<EnemyManager>();
        EnemyManager[] enemies = FindObjectsOfType<EnemyManager>();

        foreach (var enemy in enemies)
        {
            EnemyMover mover = enemy.GetComponent<EnemyMover>();

            if (mover.CurrentNode == node)
                foundEnemies.Add(enemy);
        }
        return foundEnemies;
    }

    public void UpdatePlayerNode()
    {
        m_playerNode = FindPlayerNode();
    }

    public void DrawGoalPrefab()
    {
        if (m_goalNode)
        {
            GameObject goalInstance = Instantiate(goalPrefab, m_goalNode.transform.position, Quaternion.identity);
            iTween.ScaleFrom(goalInstance, iTween.Hash(
                "scale", Vector3.zero,
                "delay", drawGoalDelay,
                "time", drawGoalTime,
                "easetype", drawGoaleaseType));
        }
    }

    public void InitBoard()
    {
        if(m_playerNode)
            m_playerNode.InitNode();
    }

    //--------------------------------------
    #endregion
}
