using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovementController : MonoBehaviour
{

    [SerializeField] private InputActionsHolder inputActionsHolder;

    private GameInputActions _inputActions;
    private CharacterController _characterController;

    [Header("Movement Options")]
    [SerializeField] private float _moveSpeed = 5f;
    
    private Vector2 _inputVector;
    private Vector3 _mouseDirection;

    private void OnEnable()
    {
        Prepare();
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }


    // Update is called once per frame
    void Update()
    {
        _inputVector = _inputActions.Player.Movement.ReadValue<Vector2>();
        _mouseDirection = _inputActions.Player.FaceTo.ReadValue<Vector2>();

        MovePLayer();
    }

    void FixedUpdate()
    {
        PlayerFacingTo();
    }
    private void Prepare()
    {
        _characterController = GetComponent<CharacterController>();
        _inputActions = inputActionsHolder._GameInputActions;
        _inputActions.Enable();
    }
    //Metodo con el que se mueve el player, aqui poner la animacion del jugador, puede ser ccuando cambie el inputVector (osea cuando se presione wasd) cambie de 0 a 1
    private void MovePLayer()
    {
        Vector3 horizontalVelocity =
        (Vector3.right * _inputVector.x + Vector3.forward * _inputVector.y) * _moveSpeed;

        Vector3 gravity = Vector3.down * 2f;

        _characterController.Move((horizontalVelocity + gravity) * Time.deltaTime);
    }
    //Aqui se setea el cursor del Mouse como el punto al cual el objeto player volteara
    void PlayerFacingTo()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        float rayDistance;

        if (groundPlane.Raycast(ray, out rayDistance))
        {
            Vector3 point = ray.GetPoint(rayDistance);
            LookAt(point);
        }
    }
    //Aqui el objeto player voltea al punto donde este el mouse
    void LookAt(Vector3 lookPoint)
    {
        Vector3 heightCorrectoPoint = new Vector3(lookPoint.x, transform.position.y, lookPoint.z);
        transform.LookAt(heightCorrectoPoint);
    }
}
