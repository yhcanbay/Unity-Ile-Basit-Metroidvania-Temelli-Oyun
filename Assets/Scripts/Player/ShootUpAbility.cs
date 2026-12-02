using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShootUpAbility : BaseAbility
{
    public InputActionReference shootUpRef;

    public Weapon currentWeapon;
    private bool shootUpActivated;
    public float airspeed;

    private string ShootUpParameterName = "ShootUp";
    private int ShootUpParamaterInt;

    void OnEnable()
    {
        shootUpRef.action.performed += TryShootUp;
        shootUpRef.action.canceled += StopShootUp;
    }

    protected override void Initialization()
    {
        base.Initialization();
        currentWeapon = player.currentWeaponPrefab.GetComponent<Weapon>();
        ShootUpParamaterInt = Animator.StringToHash(ShootUpParameterName);
    }

    void OnDisable()
    {    
        shootUpRef.action.performed -= TryShootUp;
        shootUpRef.action.canceled -= StopShootUp;
    }

    public override void EnterAbility()
    {
        currentWeapon = player.currentWeaponPrefab.GetComponent<Weapon>();
        player.SetShootUpShootPosition();

    }
 
    public override void ExitAbility()
    {
        shootUpActivated = false;
        player.SetStandShootPosition();
    }

    public override void ProcessFixedAbility()
    {
        if(linkedPhysicsControl.grounded == false)
        {
            linkedPhysicsControl.rb.linearVelocity = new Vector2(airspeed * linkedInput.horizontalInput, linkedPhysicsControl.rb.linearVelocityY);
        }
        else
        {
            linkedPhysicsControl.ResetVelocity();
        }
    }

    private void TryShootUp(InputAction.CallbackContext context)
    {
        if(!isPermitted || currentWeapon == null)
            return;
        if(linkedStateMachine.currentState == PlayerStates.State.Ladders
            || linkedStateMachine.currentState == PlayerStates.State.Dash
            || linkedStateMachine.currentState == PlayerStates.State.WallJump
            || linkedStateMachine.currentState == PlayerStates.State.WallSlide
            || linkedStateMachine.currentState == PlayerStates.State.Crouch
            || linkedStateMachine.currentState == PlayerStates.State.Reload
            || linkedStateMachine.currentState == PlayerStates.State.Knockback
        )
            return;
        linkedStateMachine.ChangeState(PlayerStates.State.ShootUp);
        shootUpActivated=true;
        if(linkedPhysicsControl.grounded)
            linkedPhysicsControl.ResetVelocity();
    }

    private void StopShootUp(InputAction.CallbackContext context)
    {
        if(shootUpActivated == false)
            return;
        if (linkedPhysicsControl.grounded)
        {
            if(linkedInput.horizontalInput != 0)
                linkedStateMachine.ChangeState(PlayerStates.State.Run);
            else
                linkedStateMachine.ChangeState(PlayerStates.State.Idle);
        }
        else
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Jump);
        }
        shootUpActivated = false;
    }

    public override void UpdateAnimator()
    {
        linkedAnimator.SetBool(ShootUpParamaterInt, linkedStateMachine.currentState == PlayerStates.State.ShootUp);
    }
}
