using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using Unity.AI.Navigation;
public class PropInteraction : MonoBehaviour
{
    [SerializeField] private InputActionsHolder _inputActionsHolder;
    private GameInputActions _gameInputActions;

    private bool _interact;
    private Animator _animator;
    [SerializeField] private NavMeshSurface _navMeshSurface;

    private void OnDestroy()
    {
        _gameInputActions.Player.Interact.performed -= InteractWithProp;
    }
    private void Prepare()
    {
        _gameInputActions = _inputActionsHolder._GameInputActions;
        _gameInputActions.Player.Interact.performed += InteractWithProp;
    }
    // Start is called before the first frame update
    void Start()
    {
        Prepare();
        _interact = false;
        _animator = GetComponent<Animator>();
    }
    //Si el jugador esta cerca del prop(OnTriggerEnter) al presionar E el prop realiza la animacion y empieza la corrutina que hace que cambie el NavMesh
    private void InteractWithProp(InputAction.CallbackContext ctx)
    {
        if(_interact )
        {
            Debug.Log("Interaccion");
            _animator.SetBool("Move", true);
            StartCoroutine(UpdateNavMesh());
        }
    }
    //El prop tiene dos colliders, el Trigger tiene que ser mas grande porque es con el que interactuara el player
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _interact = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _interact = false;
        }
    }
    private IEnumerator UpdateNavMesh()
    {
        yield return new WaitForSeconds(1.5f);
        _navMeshSurface.BuildNavMesh();
    }
}
