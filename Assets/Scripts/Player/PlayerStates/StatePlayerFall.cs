using UnityEngine;

public class StatePlayerFall : BaseStatePlayer
{
    public StatePlayerFall(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void EnterState()
    {
        player.anim.Play(player.fallAnim); 
        player.physics.JumpCutOff();

        // If stepping off a ledge (without jumping), start the coyote jump window
        if (!player.physics.hasJumped)
        {
            player.physics.SetCoyoteJumpTimer();
        }
    }

    public override void StateUpdate()
    {
        // 1. GROUND LANDING & BUFFERED LANDING JUMP
        if (player.physics.OnGround()) 
        {
            player.physics.hasJumped = false; 

            // If player buffered a jump right before touching down, jump immediately
            if (player.control.ConsumeJumpBuffer())
            {
                stateMachine.ChangeState(player.Jump);
                return;
            }

            // Route ground state based on terrain and movement input
            if (player.physics.IsOnSlipperyGround()) 
            {
                stateMachine.ChangeState(player.Slippery);
            }
            else if (player.control.horizontalInput != 0) 
            {
                stateMachine.ChangeState(player.Run); 
            }
            else
            {
                stateMachine.ChangeState(player.Idle); 
            }
            return;
        }

        // 2. COYOTE JUMP (Stepped off ledge, jumped within grace window)
        if (!player.physics.hasJumped && player.physics.currentCoyoteJump > 0)
        {
            if (player.control.ConsumeJumpBuffer())
            {
                player.physics.hasJumped = true;
                stateMachine.ChangeState(player.Jump);
                return;
            }
        }

        // 3. MID-AIR / DOUBLE JUMP
        if (player.control.ConsumeJumpBuffer())
        {
            if (player.CanDoubleJump && player.physics.currentAdditionalJump > 0) 
            {
                player.physics.ResetMomentum(); 
                player.physics.currentAdditionalJump--; 
                stateMachine.ChangeState(player.Jump); 
                return;
            }
        }

        // 4. DOWN DASH ABILITY
        if (player.CanDownDash && player.control.ShiftAndSPerformed()) 
        {
            stateMachine.ChangeState(player.DownDash); 
            return;
        }

        // 5. HOVER ABILITY
        if (player.CanHover && player.control.verticalInput == 1f) 
        {
            stateMachine.ChangeState(player.Hover); 
            return;
        }

        // 6. WALL CLIMB / SLIDE
        if (player.physics.WallSensor() && player.physics.CanExecuteWallClimb) 
        {
            stateMachine.ChangeState(player.WallClimb); 
            return;
        }
    }

    public override void StateFixedUpdate()
    {
        player.physics.Walk(); 
    }

    public override void ExitState()
    {
        // Clean exit - buffer consumption handles single-frame input reset
    }
}