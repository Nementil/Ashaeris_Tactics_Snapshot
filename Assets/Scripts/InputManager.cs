using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class InputManager : MonoBehaviour
{
    [SerializeField] public InputActions inputActions;
    [SerializeField] SO_Inputs inputs;
    
    private PlayerInput playerInput;
    private InputAction ClickAction;
    private InputAction PauseAction;

    public static event System.Action<bool> OnMouseClicked;
    
    private void Awake() 
    {
        playerInput=GetComponent<PlayerInput>();
        ClickAction=playerInput.actions["Click"];
        PauseAction=playerInput.actions["Pause"];

        inputActions=new InputActions();
        
        inputActions.Gameplay.Enable();
        inputs.clickLeft = false;
        inputs.pause = false;
    }

    private void LateUpdate() 
    {
        if(inputs.clickLeft) inputs.clickLeft = false;//SHIT SOLUTION
        if(inputs.pause) inputs.pause = false; //SHIT SOLUTION AGAIN A MONTH LATER
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            OnMouseClicked?.Invoke(ClickAction.ReadValue<float>()!=0);
        }
        
        inputs.clickLeft = ClickAction.ReadValue<float>()!=0;
        
    }
    
    public void OnHover(InputAction.CallbackContext context)
    {
        if(!context.started) return;
        inputs.mousePos = Mouse.current.position.ReadValue();
    }

    public void OnPause(InputAction.CallbackContext context)
    {   
        if(context.performed)
        {
            inputs.pause = PauseAction.ReadValue<float>()!=0;
            Debug.Log("escape pressed!");
        }
    }
}
