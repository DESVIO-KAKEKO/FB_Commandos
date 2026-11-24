using UnityEngine;

public class GuardShootingState : GuardBaseState
{
    float timer = .0f;
    public GuardShootingState(GuardController guard) : base(guard) { }

    public override void Enter()
    {
        Guard.MoveTo(Guard.LastKnownPosition);
    }

    public override void Tick()
    {
        if(Guard.HasReachedCurrentDestination())
        {
            if (Guard.CanSeeTarget())
            {
                Guard.FaceTarget();
                if (timer >= 3f)
                {
                }
                else timer += Time.deltaTime;
            }
            else Guard.SwitchToPatrol();
        }
    }

    public override void Exit()
    {
        
    }
}
