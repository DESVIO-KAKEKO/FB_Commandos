using UnityEngine;

public class GuardObserveState : GuardBaseState
{
    float timer = .0f;
    private float rotationIncr = 0f;
    public GuardObserveState(GuardController guard) : base(guard) { }
    
    public override void Enter()
    {
        Guard.FovRepr.ChangeMaterial(Guard.BaseLightColor);
    }

    public override void Tick()
    {
        if (Guard.CanSeeTarget())
        {
            Guard.SwitchToAlert();
        }
        if (timer > 5.0f)
        {
            Guard.SwitchToPatrol();
        }
        else timer += Time.deltaTime;
        rotationIncr += .06f;
        Guard.transform.Rotate(new Vector3(0,1,0), Mathf.Sin(rotationIncr * Time.deltaTime));
    }

    public override void Exit()
    {
        Guard.StopMoving();
        timer = .0f;
        rotationIncr = .0f;
    }
}
