using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrol : MonoBehaviour
{
    [Header("スポーン設定")]
    public Transform[] spawnPoints;

    [Header("パトロール設定")]
    public Transform[] patrolPoints;

    private int currentPatrolIndex = 0;
    private NavMeshAgent agent;
    private Animator animator;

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

        // 目的地に十分近づいたら、次の目的地を設定する
        if(!agent.pathPending && agent.remainingDistance < 1.0f)
        {
            SetNextPatrolDestination();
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

}
