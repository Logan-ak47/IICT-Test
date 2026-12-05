using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum GameState { Playing, Won, Lost }

/// <summary>
/// Single source of truth for the game: state, score and timer.
/// Other scripts ask the GameManager instead of keeping their own copies.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float timeLimit = 30f;
    [SerializeField] private PlayerController player;
    [SerializeField] private Token[] tokens;

    public GameState State { get; private set; }
    public int Score { get; private set; }
    public int TotalTokens => tokens.Length;
    public float TimeRemaining { get; private set; }

    // Events the HUD listens to, so it only updates when something changes.
    public event Action<int, int> ScoreChanged;      // (score, total)
    public event Action<GameState> StateChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Restart();
    }

    private void Update()
    {
       
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Restart();
            return;
        }

        
        if (State != GameState.Playing) return;

        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            EndGame(GameState.Lost);
        }
    }

  
    public bool TryCollect()
    {
        
        if (State != GameState.Playing) return false;

        Score++;
        ScoreChanged?.Invoke(Score, TotalTokens);

        if (Score >= TotalTokens)
        {
            EndGame(GameState.Won);
        }
        return true;
    }

    private void EndGame(GameState result)
    {
        State = result;
        player.SetCanMove(false);
        StateChanged?.Invoke(State);
    }

    
    public void Restart()
    {
        Score = 0;
        TimeRemaining = timeLimit;
        State = GameState.Playing;

        player.ResetToStart();
        foreach (Token token in tokens)
        {
            token.ResetToken();
        }

        ScoreChanged?.Invoke(Score, TotalTokens);
        StateChanged?.Invoke(State);
    }
}
