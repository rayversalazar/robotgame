using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class EnemyStateMachine : MonoBehaviour
{
    public BaseStateEnemy currentState{ get; private set; }
    public void Initialize(BaseStateEnemy startingState)
    {
        currentState = startingState;
        Debug.Log("enemy is in " + startingState);
        currentState.EnterState();
    }
    public void ChangeState(BaseStateEnemy newState)
    {
        currentState.ExitState();
        currentState = newState;
        currentState.EnterState();
        Debug.Log("enemy is in " + newState);
    }
    void Update()
    {
        if (currentState == null) return;
        currentState.StateUpdate();
    }
    private void FixedUpdate()
    {
        if (currentState == null) return;
        currentState.StateFixedUpdate();
    }
}
