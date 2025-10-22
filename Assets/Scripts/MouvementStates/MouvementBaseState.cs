using UnityEngine;

public abstract class MouvementBaseState
{
    public abstract void EnterState(MouvementStateManager mouvement);
    public abstract void UpdateState(MouvementStateManager mouvement);
    public abstract void ExitState(MouvementStateManager mouvement);
}
