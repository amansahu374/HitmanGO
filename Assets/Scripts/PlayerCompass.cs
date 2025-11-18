using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCompass : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public GameObject arrowPrefab;
    public float scale = 1f;
    public float startDistance = 0.25f;
    public float endDistance = 0.5f;

    public float moveTime = 1f;
    public float delay = 0f;
    public iTween.EaseType easeType = iTween.EaseType.easeOutExpo;
    public iTween.LoopType loopType = iTween.LoopType.loop;

    Board m_board;
    List<GameObject> m_arrow = new List<GameObject>();

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    private void Awake()
    {
        m_board = FindObjectOfType<Board>();
    }

    void Start()
    {
        SetupArrows();
    }

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    void SetupArrows()
    {
        foreach (var dir in Board.directions)
        {
            Vector3 direction = new Vector3(dir.normalized.x, 0, dir.normalized.y);
            Quaternion rotation = Quaternion.LookRotation(direction);

            GameObject arrowInstance = Instantiate(
                arrowPrefab, transform.position + direction * startDistance, rotation);

            arrowInstance.transform.parent = transform;
            arrowInstance.transform.localScale = new Vector3(scale, scale, scale);

            m_arrow.Add(arrowInstance);
        }
    }

    void MoveArrow(GameObject arrow)
    {
        iTween.MoveBy(arrow, iTween.Hash(
            "z", endDistance - startDistance,
            "time", moveTime,
            "easetype", easeType,
            "looptype", loopType,
            "delay", delay));
    }

    void MoveArrows()
    {
        foreach (var arrow in m_arrow)
        {
            MoveArrow(arrow);
        }
    }

    public void ShowArrows(bool state)
    {
        if (m_board.PlayerNode == null)
            return;

        for (int i = 0; i < Board.directions.Length; i++)
        {
            Node neighbour = m_board.PlayerNode.FindNeighbourAt(Board.directions[i]);

            if (neighbour == null || !state)
            {
                m_arrow[i].SetActive(false);
            }
            else
            {
                bool activeState = m_board.PlayerNode.linkedNode.Contains(neighbour);
                m_arrow[i].SetActive(activeState);
            }
        }
        ResetArrows();
        MoveArrows();
    }

    public void ResetArrows()
    {
        for (int i = 0; i < Board.directions.Length; i++)
        {
            iTween.Stop(m_arrow[i]);

            Vector3 direction = new Vector3(
                Board.directions[i].normalized.x, 0, Board.directions[i].normalized.y);

            m_arrow[i].transform.position = transform.position + direction * startDistance;
        }
    }

    //--------------------------------------
    #endregion
}
