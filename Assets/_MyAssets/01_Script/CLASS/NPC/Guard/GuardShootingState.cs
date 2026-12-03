using UnityEngine;

public class GuardShootingState : GuardBaseState
{
    public GuardShootingState(GuardController guard) : base(guard) { }

    public override void Enter()
    {
        Guard.MoveTo(Guard.LastKnownPosition);
        Guard.FovLight.color = Guard.AlertLightColor;
    }

    public override void Tick()
    {
        if(Guard.HasReachedCurrentDestination())
        {
            if (Guard.CanSeeTarget())
            {
                Guard.FaceTarget();
                Guard.MoveTo(Guard.LastKnownPosition);
            }
            else Guard.SwitchToPatrol();
        }
    }

    public override void Exit()
    {
        
    }
}
