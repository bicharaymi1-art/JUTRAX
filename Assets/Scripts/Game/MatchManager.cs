using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MatchState
{
    Waiting,
    Countdown,
    InProgress,
    Finished
}

[DisallowMultipleComponent]
public class MatchManager : MonoBehaviour
{
    public static MatchManager Instance { get; private set; }

    [Header("Match Settings")]
    [SerializeField] private int minimumPlayers = 2;
    [SerializeField] private float countdownDuration = 10f;

    [Header("Match State")]
    [SerializeField] private MatchState state = MatchState.Waiting;

    private readonly List<HealthController> participants =
        new List<HealthController>();

    private Coroutine countdownRoutine;

    public MatchState State => state;
    public int ParticipantCount => participants.Count;
    public IReadOnlyList<HealthController> Participants => participants;
    public int AliveCount => CountAliveParticipants;
    public float CountdownRemaining { get; private set; }
    public HealthController Winner { get; private set; }

    public event Action<MatchState> OnStateChanged;
    public event Action<int> OnAliveCountChanged;
    public event Action<float> OnCountdownTick;
    public event Action<HealthController> OnWinnerDeclared;

    private int CountAliveParticipants
    {
        get
        {
            int count = 0;

            foreach (HealthController participant in participants)
            {
                if (participant != null && !participant.IsDead)
                    count++;
            }

            return count;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Plusieurs MatchManager sont présents dans la scène.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        minimumPlayers = Mathf.Max(2, minimumPlayers);
        countdownDuration = Mathf.Max(0f, countdownDuration);
    }

    public bool RegisterParticipant(HealthController participant)
    {
        if (participant == null ||
            state == MatchState.InProgress ||
            state == MatchState.Finished ||
            participants.Contains(participant) ||
            participant.IsDead)
            return false;

        participants.Add(participant);
        participant.OnDeath += HandleParticipantDeath;

        NotifyAliveCount();
        Debug.Log("Participant enregistré : " + participant.name);
        return true;
    }

    public void UnregisterParticipant(HealthController participant)
    {
        if (participant == null || !participants.Remove(participant))
            return;

        participant.OnDeath -= HandleParticipantDeath;

        NotifyAliveCount();

        if (state == MatchState.Countdown &&
            AliveCount < minimumPlayers)
        {
            CancelCountdown();
        }
        else if (state == MatchState.InProgress)
        {
            EvaluateWinner();
        }
    }

    public bool TryStartMatch()
    {
        if (state != MatchState.Waiting)
            return false;

        if (AliveCount < minimumPlayers)
        {
            Debug.LogWarning(
                "Pas assez de participants pour démarrer la partie."
            );
            return false;
        }

        countdownRoutine = StartCoroutine(CountdownRoutine());
        return true;
    }

    private IEnumerator CountdownRoutine()
    {
        SetState(MatchState.Countdown);

        float remaining = countdownDuration;
        CountdownRemaining = remaining;
        OnCountdownTick?.Invoke(CountdownRemaining);

        while (remaining > 0f)
        {
            if (AliveCount < minimumPlayers)
            {
                CancelCountdown();
                yield break;
            }

            yield return new WaitForSeconds(1f);
            remaining = Mathf.Max(0f, remaining - 1f);
            CountdownRemaining = remaining;
            OnCountdownTick?.Invoke(CountdownRemaining);
        }

        countdownRoutine = null;

        if (AliveCount < minimumPlayers)
        {
            SetState(MatchState.Waiting);
            yield break;
        }

        CountdownRemaining = 0f;
        OnCountdownTick?.Invoke(CountdownRemaining);
        SetState(MatchState.InProgress);
        NotifyAliveCount();

        Debug.Log("JUTRAX : la partie commence !");
    }

    private void HandleParticipantDeath(HealthController participant)
    {
        if (state != MatchState.InProgress)
            return;

        Debug.Log("Participant éliminé : " + participant.name);

        NotifyAliveCount();
        EvaluateWinner();
    }

    private void EvaluateWinner()
    {
        if (state != MatchState.InProgress)
            return;

        HealthController lastSurvivor = null;
        int alive = 0;

        foreach (HealthController participant in participants)
        {
            if (participant == null || participant.IsDead)
                continue;

            alive++;
            lastSurvivor = participant;
        }

        if (alive <= 1)
            FinishMatch(alive == 1 ? lastSurvivor : null);
    }

    private void FinishMatch(HealthController winner)
    {
        if (state == MatchState.Finished)
            return;

        Winner = winner;
        SetState(MatchState.Finished);

        if (Winner != null)
        {
            Debug.Log("JUTRAX : vainqueur : " + Winner.name);
            OnWinnerDeclared?.Invoke(Winner);
            if (PlayerProfileManager.Instance != null)
            {
                bool isLocalPlayerWinner = Winner.GetComponent<PlayerController>() != null;
                PlayerProfileManager.Instance.RecordMatchResult(isLocalPlayerWinner, 0);
            }
        }
        else
        {
            Debug.Log("JUTRAX : partie terminée sans vainqueur.");
        }
    }

    private void CancelCountdown()
    {
        if (countdownRoutine != null)
        {
            StopCoroutine(countdownRoutine);
            countdownRoutine = null;
        }

        CountdownRemaining = 0f;
        OnCountdownTick?.Invoke(CountdownRemaining);
        SetState(MatchState.Waiting);
        Debug.Log("Compte à rebours annulé : participants insuffisants.");
    }

    private void NotifyAliveCount()
    {
        OnAliveCountChanged?.Invoke(AliveCount);
    }

    private void SetState(MatchState newState)
    {
        if (state == newState)
            return;

        state = newState;
        OnStateChanged?.Invoke(state);

        Debug.Log("État de la partie : " + state);
    }

    private void OnDestroy()
    {
        foreach (HealthController participant in participants)
        {
            if (participant != null)
                participant.OnDeath -= HandleParticipantDeath;
        }

        if (Instance == this)
            Instance = null;
    }
}
