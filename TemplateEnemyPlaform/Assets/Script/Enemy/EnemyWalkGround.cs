using UnityEngine;

public class EnemyWalkGround : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField]
    private EnemyController enemyController;
    [SerializeField]
    private Transform groundCheck;

    [Header("Movimentação")]
    [SerializeField, Min(0f)]
    private float speed = 2f;
    [SerializeField]
    private bool startFacingRight = true;

    [Header("Chão")]
    [SerializeField]
    private LayerMask groundLayer;
    [SerializeField, Min(0f)]
    private float circleRadius = 0.1f;

    private float direction = 1f;
    private bool isGround;

    void Awake()
    {
        if (enemyController == null)
            enemyController = GetComponent<EnemyController>();

        if (!startFacingRight)
            direction = -1f;

        enemyController.Flip(direction);
        SetGroundCheckSide();
    }

    void FixedUpdate()
    {
        // Durante o ataque, quem manda é a habilidade
        if (enemyController.State == EnemyState.Attack)
            return;

        CheckGround();

        if (!isGround)
            Turn();

        enemyController.rb.linearVelocity = new Vector2(direction * speed, enemyController.rb.linearVelocity.y);
        enemyController.SetState(EnemyState.Walk);
    }

    void CheckGround()
    {
        isGround = Physics2D.OverlapCircle(groundCheck.position, circleRadius, groundLayer);
    }

    void Turn()
    {
        direction = -direction;
        enemyController.Flip(direction);
        SetGroundCheckSide();
    }

    // Define o lado do groundCheck pela direção (não inverte, só posiciona)
    void SetGroundCheckSide()
    {
        Vector3 pos = groundCheck.localPosition;
        pos.x = Mathf.Abs(pos.x) * direction;
        groundCheck.localPosition = pos;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(groundCheck.position, circleRadius);
    }
}