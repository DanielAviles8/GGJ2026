using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;


public class NonStopEnemy : MonoBehaviour
{
    public StateMachine stateMachine;
    public float Health;
    public static bool Death;

    public float RandomMovementRange = 5f;

    private Vector3 _targetPos;
    private Vector3 playerPosition; 

    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private GameObject _player;

    [SerializeField] private float _chaseTimer;

    private bool hasFoundPlayer = false;  // NEW: Tracks if player has been detected once

    private bool isPlayerDetected;

    private Collider _enemyCollider;

    [SerializeField] private Transform enemyVisual;

    void Start()
    {
        _enemyCollider = GetComponent<Collider>();
        _player = GameObject.FindGameObjectWithTag("Player");
        
    }

    private void Update()
    {
        if (hasFoundPlayer)
        {
            ChasePlayer();
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hasFoundPlayer = true;
        }
    }

    private void ChasePlayer()
    {
        _agent.SetDestination(_player.transform.position);
    }

}
