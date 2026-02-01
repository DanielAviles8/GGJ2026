using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class NPCInteraction : MonoBehaviour
{
    [SerializeField] private InputActionsHolder _inputActionsHolder;
    [SerializeField] private GameObject dialogueCanvas;

    private GameInputActions _gameInputActions;
    private bool canInteract = false;

    void Start()
    {
        _gameInputActions = _inputActionsHolder._GameInputActions;
        _gameInputActions.Player.Interact.performed += ctx =>
        {
            if (canInteract && dialogueCanvas != null)
            {
                dialogueCanvas.SetActive(true);
                Debug.Log("NPC dialogue opened");
                
            }
        };

        if (dialogueCanvas != null) dialogueCanvas.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) canInteract = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) canInteract = false;
    }

    private void InteractWithNpc(InputAction.CallbackContext ctx)
    {
        if (canInteract)
        {
            Debug.Log("Interaccion");
            
        }
    }

    void OnDestroy()
    {
        if (_gameInputActions != null)
            _gameInputActions.Player.Interact.performed -= InteractWithNpc;
    }
}
