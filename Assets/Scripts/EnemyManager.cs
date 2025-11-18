using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(EnemyMover))]
[RequireComponent(typeof(EnemySensor))]
[RequireComponent(typeof(EnemyAttack))]
public class EnemyManager : TurnManager 
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    EnemyMover m_enemyMover;
    EnemySensor m_enemySensor;
    EnemyAttack m_enemyAttack;

    bool m_isdead = false;
    public bool IsDead { get { return m_isdead;}}

    public UnityEvent deathEvent;

    Board m_board;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    protected override void Awake()
	{
        base.Awake();

        m_enemyMover = GetComponent<EnemyMover>();
        m_enemySensor= GetComponent<EnemySensor>();
        m_enemyAttack = GetComponent<EnemyAttack>();
        m_board = FindObjectOfType<Board>();
    }

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------
     
    public void PlayTurn()
    {
        if(m_isdead)
        {
            FinishTurn();
            return;
        }
        StartCoroutine(PlayTurnRoutine());
    }

    IEnumerator PlayTurnRoutine()
    {
        if (m_gameManager && !m_gameManager.IsGameOver)
        {
            m_enemySensor.UpdateSensor(m_enemyMover.CurrentNode);

            if (m_enemySensor.FoundPlayer)
            {
                Vector3 playerPosition = new Vector3(m_board.PlayerNode.Coordinate.x, 0, m_board.PlayerNode.Coordinate.y);
                m_enemyMover.Move(playerPosition);

                while (m_enemyMover.isMoving)
                    yield return null;

                m_enemyAttack.Attack();

                yield return new WaitForSeconds(1.5f);

                m_gameManager.LoseLevel();
            }
            else
            {
                m_enemyMover.MoveOneTurn();
            }
            yield return null;
        }
    }

    public void Die()
    {
        if (m_isdead)
            return;

        m_isdead = true;

        if (deathEvent != null)
        {
            deathEvent.Invoke();
        }
    }

    //----------------------------------------------------------------------

    #endregion
}
