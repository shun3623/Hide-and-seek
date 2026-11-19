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
    [SerializeField] private float catchDistance = 1f;
    [SerializeField] private float searchTime = 3.0f;

    [Header("音設定")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip chaseSEClip;

    private int currentPatrolIndex = 0;
    private NavMeshAgent agent;
    private Animator animator;

    // 敵の状態
    private enum EnemyState { Patrolling, Investigating, ChasingPlayer }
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

        // 逃走中効果音の初期設定
        if(audioSource != null && chaseSEClip != null)
        {
            audioSource.clip = chaseSEClip;
            audioSource.loop = true;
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

            // プレイヤーとの距離が3m以内のときはプレイヤーを追いかける
            if (distanceToPlayer <= 3f) currentState = EnemyState.ChasingPlayer;

            
        }

        // 状態ごとの挙動制御
        switch(currentState)
        {
            case EnemyState.Patrolling:
                // 目的地に十分近づいたら、次の目的地を設定する
                if(!agent.pathPending && agent.remainingDistance < 1.0f)
                {
                    SetNextPatrolDestination();
                }
                break;

            case EnemyState.Investigating:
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
                break;

            case EnemyState.ChasingPlayer:
                // 毎フレーム、プレイヤーの現在地を目的地に更新し続ける
                agent.SetDestination(playerTransform.position);

                if (audioSource != null && chaseSEClip != null && !audioSource.isPlaying) audioSource.Play();

                // プレイヤーが一定距離離れればパトロールに戻る
                float dist = Vector3.Distance(transform.position, playerTransform.position);
                if(dist > 6f)
                {
                    if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
                    currentState = EnemyState.Patrolling;
                    SetNextPatrolDestination();
                }
                break;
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
        // 既にプレイヤーを直接追跡中は、他の音に反応させない
        if (currentState == EnemyState.ChasingPlayer) return;

        // 追跡状態に切り替え、音のなった位置へ向かわせる
        currentState = EnemyState.Investigating;
        searchTimer = 0f;
        agent.SetDestination(soundPos);
    }

    // プレイヤーを捕まえたときの処理
    private void CatchPlayer()
    {
        // Enemy自身の移動とAI(ナビメッシュ)思考を停止
        if (agent != null)
            agent.isStopped = true;
        // EnemyPatrolのUpdate実行をストップ
        this.enabled = false;

        // プレイヤーの移動を止める
        if (playerTransform != null && playerTransform.TryGetComponent(out PlayerController playerCtrl))
            playerCtrl.enabled = false;

        // カメラのジャンプスケア演出を呼ぶ
        if (playerTransform != null && playerTransform.TryGetComponent(out CameraController camCtrl))
            camCtrl.PlayCaughtSequence(transform);
    }
}
