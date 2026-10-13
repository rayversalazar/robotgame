using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    public BaseStatePlayer currentState { get; private set ; }

    public void Initialize(BaseStatePlayer startingState)
    {
        currentState = startingState;
        currentState.EnterState();
    }
    public void ChangeState(BaseStatePlayer newState)
    {
        if (newState.CanEnter() == false) {
            return;
        }
        currentState.ExitState();
        currentState = newState;
        currentState.EnterState();
        Debug.Log("changed into: " + currentState);
    }
    private void Update()
    {
        currentState.StateUpdate();
    }

    private void FixedUpdate()
    {
        currentState.StateFixedUpdate();
    }

}
