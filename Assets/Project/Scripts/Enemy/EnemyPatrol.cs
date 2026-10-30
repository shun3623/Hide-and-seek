using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrol : MonoBehaviour
{
    [Header("スポーン設定")]
    public Transform[] spawnPoints;

    [Header("パトロール設定")]
    public Transform[] patrolPoints;

    [Header("ドア検知")]
    public Transform rayOrigin;             // レイを飛ばす起点
    public float rayDistance = 2.0f;        // 届く距離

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

        // ドアの開閉
        CheckAndOpenDoor();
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

    void CheckAndOpenDoor()
    {
        if (rayOrigin == null) return;

        Debug.DrawRay(rayOrigin.position, rayOrigin.forward * rayDistance, Color.red);

        RaycastHit hit;
        if(Physics.Raycast(rayOrigin.position, rayOrigin.forward, out hit, rayDistance))
        {
            Debug.Log("レイが当たったもの: " + hit.collider.gameObject.name);

            // hitしたオブジェクトからIInteractableを取得する
            IDoor door = hit.collider.GetComponent<IDoor>();

            if(door == null)
            {
                door = hit.collider.GetComponentInParent<IDoor>();
            }

            if(door != null)
            {
                Debug.Log("IDoorを発見しました！ 状態(IsOpen):" + door.IsOpen);

                // 閉まっているときのみ開けるアクションを実行する
                if(!door.IsOpen)
                {
                    Debug.Log("ドアを開けます");
                    door.Open();
                }
            }
            else
            {
                Debug.Log("当ったものにIDoorがついてません");
            }
        }
    }
}
