using UnityEngine;

public class GuardShootingState : GuardBaseState
{
    public GuardShootingState(GuardController guard) : base(guard) { }

    public override void Enter()
    {
        Guard.MoveTo(Guard.LastKnownPosition);
        Guard.FovRepr.ChangeMaterial(Guard.AlertLightColor);
    }

    public override void Tick()
    {
        if (Guard.CanSeeTarget() || !Guard.HasLostTargetTimeout())
        {
            Guard.FaceTarget();
            Guard.MoveTo(Guard.Target.position);
            if (Guard.IsTargetInAttackRange())
            {
                Guard.ExecuteShoot();
            }
        }
        else Guard.SwitchToPatrol();
    }

    public override void Exit()
    {
        
    }
}
