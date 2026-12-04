using System.Collections;
using UnityEngine;

public class GuardPatrolState : GuardBaseState
{
    public GuardPatrolState(GuardController guard) : base(guard) { }
    
    public override void Enter()
    {
        Guard.MoveTo(Guard.GetCurrentWaypoint().position);
        Guard.FovRepr.ChangeMaterial(Guard.BaseLightColor);
    }

    public override void Tick()
    {
        if (Guard.CanSeeTarget())
        {
            Guard.SwitchToAlert();
        }
        if (Guard.HasReachedCurrentDestination())
        {
            Guard.AdvanceToNextWaypoint();
            Guard.SwitchToObserve();
        }
    }

    public override void Exit()
    {
        Guard.StopMoving();
    }
}
