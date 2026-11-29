using UnityEngine;

public class DeadState : IState
{
    private readonly EnemyController ctx;
    public DeadState(EnemyController ctx) => this.ctx = ctx;

    public void Enter()
    {
        ctx.Stop();
        ctx.Animator.SetTrigger("Die");

        ctx.Body.linearVelocity = Vector2.zero;
        ctx.Body.simulated = false;
    }

    public void Tick() { }   // кінцевий стан: виходу немає і не має бути
    public void Exit() { }
}
