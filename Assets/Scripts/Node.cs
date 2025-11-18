using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public GameObject geometry;
    public GameObject linkPrefab;
    public float iTweenDelay = 0.25f;
    public float scaleTime = 1f;
    public iTween.EaseType iTweenEase = iTween.EaseType.easeOutExpo;

    public LayerMask layer;

    List<Node> m_neighbourNode = new List<Node>();
    public List<Node> neighbourNode { get { return m_neighbourNode; } }

    List<Node> m_linkedNode = new List<Node>();
    public List<Node> linkedNode { get { return m_linkedNode; } }

    Vector2 m_Coordinate;
    public Vector2 Coordinate { get { return m_Coordinate; } }

    public float delay = 1f;
    public bool isLevelGoal = false;

    Board m_board;
    bool m_initialized = false;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    private void Awake()
    {
        m_board = FindObjectOfType<Board>();
        m_Coordinate = new Vector2(transform.position.x, transform.position.z);
    }

    void Start()
    {
        if (geometry)
        {
            geometry.transform.localScale = Vector3.zero;

            m_neighbourNode = FindNeighbourNode(m_board.AllNodes);
        }
    }

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void ShowGeometry()
    {
        iTween.ScaleTo(geometry, iTween.Hash(
            "time", scaleTime,
            "scale", Vector3.one,
            "delay", iTweenDelay,
            "easetype", iTweenEase));
    }
    
    public List<Node> FindNeighbourNode(List<Node> nodes)
    {
        List<Node> nList = new List<Node>();
        
        foreach (var dir in Board.directions)
        {
            Node foundNode = FindNeighbourAt(nodes, dir);

            if (foundNode && !nList.Contains(foundNode))
            {
                nList.Add(foundNode);
            }
        }

        return nList;
    }

    public Node FindNeighbourAt(List<Node> nodes, Vector2 dir)
    {
        return nodes.Find(n => n.Coordinate == m_Coordinate + dir);
    }

    public Node FindNeighbourAt(Vector2 dir)
    {
        return FindNeighbourAt(neighbourNode, dir);
    }

    public void InitNode()
    {
        if (!m_initialized)
        {
            ShowGeometry();
            InitNeighbour();
            m_initialized = true;
        }
    }

    public void InitNeighbour()
    {
        StartCoroutine(InitNeighbourRoutine());
    }

    IEnumerator InitNeighbourRoutine()
    {
        yield return new WaitForSeconds(delay);

        foreach (var node in m_neighbourNode)
        {
            if (!m_linkedNode.Contains(node) && !FindObstacle(node))
            {
                LinkNode(node);
                node.InitNode();
            }
        }
    }

    void LinkNode(Node targetnode)
    {
        if (linkPrefab)
        {
            GameObject linkInstance = Instantiate(linkPrefab, transform);
            Link link = linkInstance.GetComponent<Link>();

            if (link)
            {
                link.DrawLink(transform.position, targetnode.transform.position);
            }

            if (!m_linkedNode.Contains(targetnode))
                m_linkedNode.Add(targetnode);

            if (!targetnode.linkedNode.Contains(this))
                targetnode.linkedNode.Add(this);
        }
    }

    bool FindObstacle(Node targetNode)
    {
        Vector3 direction = targetNode.transform.position - transform.position;

        RaycastHit hit;

        if(Physics.Raycast(new Ray(transform.position, direction), out hit, Board.spacing, layer))
        {
            return true;
        }

        return false;
    }

    //--------------------------------------
    #endregion
}
