using UnityEngine;

public class ChaseState : EnemyBaseState
{
    public ChaseState(Enemy enemy) : base(enemy) { }

    public override void EnterState() { }

    public override void UpdateState()
    {
        float distance = Vector2.Distance(enemy.transform.position, enemy.player.position);
        if (distance <= enemy.stoppingDistance)
        {
            enemy.SwitchState(enemy.attackState);
        }
    }

    public override void FixedUpdateState()
    {
        if (enemy.isKnockedBack) return;
        Vector2 direction = (enemy.player.position - enemy.transform.position).normalized;
        enemy.rb.linearVelocity = direction * enemy.moveSpeed;
    }

    public override void ExitState() => enemy.rb.linearVelocity = Vector2.zero;
}