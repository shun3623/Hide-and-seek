using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EnemyPatrol : MonoBehaviour
{
    [Header("スポーン設定")]
    public Transform[] spawnPoints;

    [Header("パトロール設定")]
    public Transform[] patrolPoints;

    [Header("追跡・索敵設定")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float catchDistance = 0.5f;
    [SerializeField] private float searchTime = 3.0f;

    private int currentPatrolIndex = 0;
    private NavMeshAgent agent;
    private Animator animator;

    // 敵の状態
    private enum EnemyState { Patrolling, Chasing }
    private EnemyState currentState = EnemyState.Patrolling;
    private float searchTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        // 2つのスポーンポイントのどちらかにランダムで移動させる
        if(spawnPoints != null && spawnPoints.Length > 0)
        {
            int randomIndex = Random.Range(0, spawnPoints.Length);
            agent.Warp(spawnPoints[randomIndex].position);
        }

        // 最初のパトロール目標を設定する
        SetNextPatrolDestination();
    }

    void Update()
    {
        // 毎フレームAgentの移動速度をAnimatorのSpeedパラメータに伝える
        float speed = agent.velocity.magnitude;
        animator.SetFloat("Speed", speed);

        // プレイヤーとの距離を常時チェック
        if(playerTransform != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            if (distanceToPlayer <= catchDistance) CatchPlayer();
        }

        // 状態ごとの挙動制御
        if(currentState == EnemyState.Chasing)
        {
            // 音のなった目的地に十分近づいたかチェック
            if(!agent.pathPending && agent.remainingDistance < 1.0f)
            {
                searchTimer += Time.deltaTime;
                if(searchTimer >= searchTime)
                {
                    currentState = EnemyState.Patrolling;
                    searchTimer = 0f;
                    SetNextPatrolDestination();
                }
            }
        }
        else
        {
            // 目的地に十分近づいたら、次の目的地を設定する
            if(!agent.pathPending && agent.remainingDistance < 1.0f)
            {
                SetNextPatrolDestination();
            }
        }
    }

    void SetNextPatrolDestination()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        // 現在のインデックスのポイントへ向かう
        agent.SetDestination(patrolPoints[currentPatrolIndex].position);

        // 次のポイント番号へ進める
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    // SoundManager から呼ばれる音の検知管数
    public void OnHearSound(Vector3 soundPos)
    {
        // 追跡状態に切り替え、音のなった位置へ向かわせる
        currentState = EnemyState.Chasing;
        searchTimer = 0f;
        agent.SetDestination(soundPos);
    }

    // プレイヤーを捕まえたときの処理
    private void CatchPlayer()
    {

    }
}
