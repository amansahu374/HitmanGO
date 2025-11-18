using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Linq;

[System.Serializable]
public enum Turn
{
    Player, 
    Enemy
} 

public class GameManager : MonoBehaviour
{
    #region Script's Summary
    //This script is 
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    Board m_board;
    PlayerManager m_player;

    List<EnemyManager> m_allEnemies;
    Turn m_currentTurn = Turn.Player;
    public Turn CurrentTurn { get { return m_currentTurn; } }

    private bool m_hasLevelFinished;
    private bool m_isGameOver;
    private bool m_isGamePlaying;
    private bool m_hasLevelStarted;

    public bool HasLevelStarted { get => m_hasLevelStarted; set => m_hasLevelStarted = value; }
    public bool IsGamePlaying { get => m_isGamePlaying; set => m_isGamePlaying = value; }
    public bool IsGameOver { get => m_isGameOver; set => m_isGameOver = value; }
    public bool HasLevelFinished { get => m_hasLevelFinished; set => m_hasLevelFinished = value; }

    public float delay = 1f;

    public UnityEvent setupEvent;
    public UnityEvent startLevelEvent;
    public UnityEvent playLevelEvent;
    public UnityEvent endLevelEvent;
    public UnityEvent loseLevelEvent;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    private void Awake()
    {
        m_board = FindObjectOfType<Board>();
        m_player = FindObjectOfType<PlayerManager>();
        EnemyManager[] enemies = FindObjectsOfType<EnemyManager>();
        m_allEnemies = enemies.ToList();
    }

    void Start()
    {
        StartCoroutine(RunGameLoop());
    }

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    IEnumerator RunGameLoop()
    {
        yield return StartCoroutine(StartLevelRoutine());
        yield return StartCoroutine(PlayLevelRoutine());
        yield return StartCoroutine(EndLevelRoutine());
    }

    IEnumerator StartLevelRoutine()
    {
        if (setupEvent != null)
            setupEvent.Invoke();

        m_player.playerInput.InputEnabled = false;

        while (!m_hasLevelStarted)
        {
            yield return null;
        }
        
        if (startLevelEvent != null)
            startLevelEvent.Invoke();
    }

    IEnumerator PlayLevelRoutine()
    {
        m_player.playerInput.InputEnabled = true;
        m_isGamePlaying = true;
        yield return new WaitForSeconds(delay);
        
        if (playLevelEvent != null)
            playLevelEvent.Invoke();

        while (!m_isGameOver)
        {
            yield return null;
            m_isGameOver = IsWinner();
        }
    }

    IEnumerator EndLevelRoutine()
    {
        m_player.playerInput.InputEnabled = false;
        m_isGamePlaying = true;
        yield return new WaitForSeconds(delay);

        if (endLevelEvent != null)
            endLevelEvent.Invoke();

        while (!m_hasLevelFinished)
        {
            yield return null;
        }

        RestartLevel();
    }

    public void LoseLevel()
    {
        StartCoroutine(LoseLevelRoutine());
    }

    IEnumerator LoseLevelRoutine()
    {
        m_isGameOver = true;

        loseLevelEvent.Invoke();

        yield return new WaitForSeconds(2f);

        RestartLevel();
    }

    public void RestartLevel()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void PlayLevel()
    {
        m_hasLevelStarted = true;
    }

    bool IsWinner()
    {
        if(m_board.PlayerNode)
            return m_board.PlayerNode == m_board.GoalNode;

        return false;
    }

    void PlayPlayerTurn()
    {
        m_currentTurn = Turn.Player;
        m_player.IsTurnComplete = false;
    }

    void PlayEnemyTurn()
    {
        m_currentTurn = Turn.Enemy;

        foreach (var enemy in m_allEnemies)
        {
            if (!enemy.IsDead)
            {
                enemy.IsTurnComplete = false;
                enemy.PlayTurn();
            }
        }
    }

    bool IsEnemyTurnComplete()
    {
        foreach (var enemy in m_allEnemies)
        {
            if (enemy.IsDead)
                continue;

            if (!enemy.IsTurnComplete)
                return false;
        }
        return true;
    }

    bool AreAllEnemiesDead()
    {
        foreach (var enemy in m_allEnemies)
        {
            if (!enemy.IsDead)
                return false;
        }

        return true;
    }

    public void UpdateTurn()
    {
        if (m_currentTurn == Turn.Player)
        {
            if (m_player.IsTurnComplete && !AreAllEnemiesDead())
            {
                PlayEnemyTurn();
            }
        }
        else if(m_currentTurn == Turn.Enemy)
        {
            if (IsEnemyTurnComplete())
            {
                PlayPlayerTurn();
            }
        }
    }

    //----------------------------------------------------------------------

    #endregion
}
