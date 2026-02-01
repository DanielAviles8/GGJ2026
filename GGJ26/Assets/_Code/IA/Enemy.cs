using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public StateMachine stateMachine;
    public float Health;
    public static bool Death;
    public GameObject gameOverCanvas;

    public float RandomMovementRange = 5f;

    private Vector3 _targetPos;

    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private GameObject _player;
    
    
    [SerializeField] private float _chaseTimer;

    private bool _stopChase;

    private bool isPlayerDetected;

    private Collider _enemyCollider;

    [SerializeField] private Transform enemyVisual;
    void Start()
    {
        _enemyCollider = GetComponent<Collider>();
        _player = GameObject.FindGameObjectWithTag("Player");
        SetUpStateMachine();
        Death = false;
    }
    public void Update()
    {
        stateMachine.Update();
    }
    public void EnteringWanderingState()
    {
        _targetPos = GetRandomPointInCircle();
        _agent.SetDestination(_targetPos);
    }
    public void UpdatingWanderingState()
    {
        if(!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
        {
            _targetPos = GetRandomPointInCircle();
            _agent.SetDestination(_targetPos);
        }
        if (MaskBehaviour._maskOn == true || WinCondition.AllKeysCollected == true)
        {
            isPlayerDetected = true;
        }
    }
    public void ExitingWanderingState()
    {
        isPlayerDetected = true;
    }
    public void EnteringChasingState()
    {
            _agent.speed = _agent.speed +3f;
    }
    public void UpdatingChasingState()
    {
        if(_player != null)
        {
            _agent.SetDestination(_player.transform.position);
        }

        float rotationSpeed = 20f; 
        float rotationAngle = 5f; 
        float zRotation = Mathf.Sin(Time.time * rotationSpeed) * rotationAngle;

        if (MaskBehaviour._maskOn == false && WinCondition.AllKeysCollected == false)          
        {
            StartCoroutine(StopChase());
            if(_stopChase == true)
            {
                isPlayerDetected = false;
            }
        }
    }
    public void ExitingChasingState()
    {
        isPlayerDetected = false;
    }
    public IEnumerator StopChase()
    {
        yield return new WaitForSeconds(2);
        _stopChase = true;
    }
    private Vector3 GetRandomPointInCircle()
    {
        return _agent.transform.position + (Vector3)UnityEngine.Random.insideUnitCircle * RandomMovementRange;
    }
    
    private void SetUpStateMachine()
    {
        stateMachine = new StateMachine();
        var wanderingState = new WanderingState(this);
        var chasingState = new ChasingState(this);
        stateMachine.AddTransition(wanderingState, chasingState, new FuncPredicate(() => isPlayerDetected == true));
        stateMachine.AddTransition(chasingState, wanderingState, new FuncPredicate(() => isPlayerDetected == false));
        stateMachine.SetState(wanderingState);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameOverScreen();
        }
    }

    private void GameOverScreen()
    {
        gameOverCanvas.SetActive(true);
    }
}
