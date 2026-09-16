using UnityEngine;

public class EnemyStateMachine : MonoBehaviour
{
    public BaseStateEnemy currentState{ get; private set; }
    public void Initialize(BaseStateEnemy startingState)
    {
        currentState = startingState;
        currentState.EnterState();
    }
    public void ChangeState(BaseStateEnemy newState)
    {
        currentState.ExitState();
        currentState = newState;
        currentState.EnterState();
    }
    void Update()
    {
        currentState.StateUpdate();
    }
    private void FixedUpdate()
    {
        currentState.StateFixedUpdate();
    }
}
