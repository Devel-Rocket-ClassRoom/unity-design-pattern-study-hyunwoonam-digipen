using DesignPatterns.SRP;
using UnityEngine;

namespace DesignPatterns.StatePattern
{

    public class SprintState : IState
    {
        public Color meshColor = Color.yellow;
        public Color MeshColor { get => meshColor; set => meshColor = value; }
        
        private PlayerController player;

        public SprintState(PlayerController player)
        {
            this.player = player;
        }
        public void Enter()
        {
            // code that runs when we first enter the state
        }

        public void Execute()
        {
            if (!player.IsGrounded)
            {
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.jumpState);
            }

            if (Mathf.Abs(player.CharController.velocity.x) < 0.1f && Mathf.Abs(player.CharController.velocity.z) < 0.1f)
            {
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.idleState);
            }

            if (Mathf.Abs(player.CharController.velocity.x) > 0.1f || Mathf.Abs(player.CharController.velocity.z) > 0.1f)
            {
                if (!Input.GetKey(KeyCode.LeftShift))
                {
                    player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
                }
            }
        }

        public void Exit()
        {
            // code that runs when we exit the state
        }
    }
}