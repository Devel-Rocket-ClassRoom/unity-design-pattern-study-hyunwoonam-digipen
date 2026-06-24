using UnityEngine;

namespace DesignPatterns.StatePattern
{

    public class FallState : IState
    {
        public Color meshColor = Color.darkSeaGreen;
        public Color MeshColor { get => meshColor; set => meshColor = value; }

        private PlayerController player;

        public FallState(PlayerController player)
        {
            this.player = player;
        }
        public void Enter()
        {
            // code that runs when we first enter the state
        }

        public void Execute()
        {
            if (player.IsGrounded)
            {
                if (Mathf.Abs(player.CharController.velocity.x) > 0.1f || Mathf.Abs(player.CharController.velocity.z) > 0.1f)
                {
                    player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.idleState);
                }
                else
                {
                    if (Input.GetKey(KeyCode.LeftShift))
                    {
                        player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.sprintState);
                    }
                    else
                    {
                        player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
                    }
                }
            }
        }

        public void Exit()
        {
            // code that runs when we exit the state
        }
    }
}