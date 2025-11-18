using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(PlayerMover))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerDeath))]
public class PlayerManager : TurnManager     
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    [HideInInspector]
    public PlayerMover playerMoverScript;
    [HideInInspector]
    public PlayerInput playerInput;

    public UnityEvent playerDeathEvent;

    Board m_board;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    protected override void Awake()
    {
        base.Awake();
        playerMoverScript = GetComponent<PlayerMover>();
        playerInput = GetComponent<PlayerInput>();
        m_board = FindObjectOfType<Board>();

        playerInput.InputEnabled = true;
    }
    
	void Update () 
	{
        if (playerMoverScript.isMoving || m_gameManager.CurrentTurn != Turn.Player)
            return;

        playerInput.GetKeyInput();

        if (playerInput.V == 0)
        {
            if (playerInput.H < 0)
                playerMoverScript.MoveLeft();
            else if (playerInput.H > 0)
                playerMoverScript.MoveRight();
        }
        else if (playerInput.H == 0)
        {
            if (playerInput.V < 0)
                playerMoverScript.MoveBackward();
            else if (playerInput.V > 0)
                playerMoverScript.MoveForward();
        }
	}
	

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public void Die()
    {
        if (playerDeathEvent != null)
            playerDeathEvent.Invoke();
    }

    void CaptureEnemies()
    {
        if (m_board)
        {
            List<EnemyManager> enemies = m_board.FindEnemiesAt(m_board.PlayerNode);

            foreach (var enemy in enemies)
            {
                enemy.Die();
            }
        }
    }

    public override void FinishTurn()
    {
        CaptureEnemies();
        base.FinishTurn();
    }

    //----------------------------------------------------------------------

    #endregion
}
