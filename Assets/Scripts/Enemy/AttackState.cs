using UnityEngine;

public class AttackState : EnemyBaseState
{
    private float shootTimer;

    public AttackState(Enemy enemy) : base(enemy) { }

    public override void EnterState() => shootTimer = 0;

    public override void UpdateState()
    {
        float distance = Vector2.Distance(enemy.transform.position, enemy.player.position);

        // If player runs away, go back to chase
        if (distance > enemy.stoppingDistance)
        {
            enemy.SwitchState(enemy.chaseState);
            return;
        }

        shootTimer += Time.deltaTime;
        if (shootTimer >= enemy.shootInterval)
        {
            enemy.Shoot();
            shootTimer = 0;
        }
    }

    public override void FixedUpdateState() => enemy.rb.linearVelocity = Vector2.zero;

    public override void ExitState() { }
}