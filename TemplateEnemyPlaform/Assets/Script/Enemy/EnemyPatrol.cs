using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField]
    private EnemyController enemyController;

    [Header("Trajeto")]
    [Tooltip("Quanto ele anda para cada lado a partir de onde nasce")]
    [SerializeField, Min(0f)]
    private float patrolDistance = 1.5f;
    [Tooltip("Marcado: sorteia um ponto qualquer do trajeto. Desmarcado: vai de uma ponta à outra.")]
    [SerializeField]
    private bool randomTarget = false;

    [Header("Movimentação")]
    [SerializeField, Min(0f)]
    private float speed = 2f;
    [SerializeField, Min(0f)]
    private float arriveDistance = 0.1f;
    [SerializeField, Min(0f)]
    private float waitTime = 1f;

    private float leftX;
    private float rightX;
    private float targetX;
    private float waitTimer;
    private bool waiting;

    void Awake()
    {
        if (enemyController == null)
            enemyController = GetComponent<EnemyController>();

        CalculateLimits();
        targetX = rightX;

        if (randomTarget)
            ChooseNextTarget();
    }

    // Guarda os limites em valores fixos a partir de onde o inimigo nasce
    void CalculateLimits()
    {
        float x = transform.position.x;

        leftX = x - patrolDistance;
        rightX = x + patrolDistance;
    }

    void FixedUpdate()
    {
        // Durante o ataque, quem manda é a habilidade
        if (enemyController.State == EnemyState.Attack)
            return;

        if (waiting)
        {
            Stop();
            enemyController.SetState(EnemyState.Idle);

            waitTimer -= Time.fixedDeltaTime;

            if (waitTimer <= 0f)
            {
                waiting = false;
                ChooseNextTarget();
            }

            return;
        }

        float distance = targetX - transform.position.x;

        // Garante que, com velocidade alta, ele não passe direto do ponto
        float stopDistance = Mathf.Max(arriveDistance, speed * Time.fixedDeltaTime);

        if (Mathf.Abs(distance) <= stopDistance)
        {
            waiting = true;
            waitTimer = waitTime;
            Stop();
            enemyController.SetState(EnemyState.Idle);
            return;
        }

        float dir = Mathf.Sign(distance);

        enemyController.rb.linearVelocity = new Vector2(dir * speed, enemyController.rb.linearVelocity.y);
        enemyController.Flip(dir);
        enemyController.SetState(EnemyState.Walk);
    }

    void ChooseNextTarget()
    {
        if (randomTarget)
        {
            targetX = Random.Range(leftX, rightX);
            return;
        }

        // Vai para a ponta oposta à que está mais perto
        float middle = (leftX + rightX) * 0.5f;

        if (transform.position.x < middle)
            targetX = rightX;
        else
            targetX = leftX;
    }

    void Stop()
    {
        enemyController.rb.linearVelocity = new Vector2(0f, enemyController.rb.linearVelocity.y);
    }

    private void OnDrawGizmosSelected()
    {
        // Fora do play, recalcula para o Gizmo acompanhar o que você muda no Inspector
        if (!Application.isPlaying)
            CalculateLimits();

        float y = transform.position.y;

        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(new Vector3(leftX, y, 0f), new Vector3(rightX, y, 0f));
        Gizmos.DrawWireSphere(new Vector3(leftX, y, 0f), 0.15f);
        Gizmos.DrawWireSphere(new Vector3(rightX, y, 0f), 0.15f);

        // Destino atual (só durante o play)
        if (Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(new Vector3(targetX, y, 0f), 0.1f);
        }
    }
}