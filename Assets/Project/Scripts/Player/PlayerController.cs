using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private CharacterController characterController;
    private Vector2 moveInput;
    private bool isCrouch;
    private float stepTimer = 0f;

    [Header("移動設定")]
    private float currentMoveSpeed;                     // 現在の移動スピード
    [SerializeField] private float defaultMoveSpeed;    // 標準の移動スピード
    [SerializeField] private float gravity;             // 重力

    [Header("しゃがみ設定")]
    [SerializeField] private float CrouchedSpeed;       // しゃがみ移動スピード
    [SerializeField] private float defaultControllerHeight;
    [SerializeField] private float crouchControllerHeight;
    [SerializeField] private Transform playerCameraTransform;
    [SerializeField] private float cameraDefaultY;
    [SerializeField] private float cameraCrouchY;

    [Header("参照設定")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] AudioSource audioSource;

    [Header("足音・ステルス設定")]
    [SerializeField] private AudioClip footstepClip;
    [SerializeField] private float walkStepInterval = 0.5f;     // 歩行時の足音の間隔
    [SerializeField] private float walkSoundRange = 10f;        // 歩行時に手kに聞こえる範囲

    private Vector3 velocity;

    void Start()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();

        // 足音用のAudioSource初期設定
        if(audioSource != null && footstepClip != null)
        {
            audioSource.clip = footstepClip;
            audioSource.loop = true;
        }
    }

    void Update()
    {
        if(Keyboard.current != null)
        {
            isCrouch = Keyboard.current.spaceKey.isPressed;
        }

        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        if(animator != null)
        {
            // Animatorのパラメータを更新
            animator.SetBool("isWalking", isMoving);

            animator.SetBool("isCrouching", isCrouch);

        }

        // しゃがみに応じて移動速度を切り替え
        if (isCrouch == true)
            currentMoveSpeed = CrouchedSpeed;
        else
            currentMoveSpeed = defaultMoveSpeed;

        // 毎フレームしゃがみに応じてコライダーの高さ、カメラの高さを変化させる
        float targetHeight = isCrouch ? crouchControllerHeight : defaultControllerHeight;

        // 高さに合わせて中心のY座標を変更
        float targetCenterY = targetHeight / 2f;
        float targetCameraY = isCrouch ? cameraCrouchY : cameraDefaultY;

        // スムーズに高さを変える
        characterController.height = Mathf.Lerp(characterController.height, targetHeight, Time.deltaTime * 10f);

        // コライダーの中心も移動
        Vector3 currentCenter = characterController.center;
        currentCenter.y = Mathf.Lerp(currentCenter.y, targetCenterY, Time.deltaTime * 10f);
        characterController.center = currentCenter;

        // カメラのY座標を変化させる
        if(playerCameraTransform != null)
        {
            Vector3 localPos = playerCameraTransform.localPosition;
            localPos.y = Mathf.Lerp(localPos.y, targetCameraY, Time.deltaTime * 10f);
            playerCameraTransform.localPosition = localPos;
        }

        Move();
        HandleFootsteps(isMoving);
    }

    void OnMove(InputValue value)
    {
        // 入力値を取得
        moveInput = value.Get<Vector2>();
    }

    void Move()
    {
        // 入力がない場合は何もしない
        if (moveInput.sqrMagnitude < 0.01f || cameraController == null) return;
        
        // 地面についていたらY方向の速度をリセット
        if(characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // CameraControllerから水平方向の前・右ベクトルを取得
        Vector3 forward = cameraController.GetForwardDirection();
        Vector3 right = cameraController.GetRightDirection();

        // WASD入力に応じた移動ベクトルを計算
        Vector3 moveDirection = (forward * moveInput.y) + (right * moveInput.x);

        // CharacterControllerを使って移動
        characterController.Move(moveDirection * currentMoveSpeed * Time.deltaTime);

        // 重力の適用
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    // 足音を制御する関数
    private void HandleFootsteps(bool isMoving)
    {
        // 動いていない場合またはしゃがみ中はタイマーをリセット
        if (!isMoving || !characterController.isGrounded || isCrouch)
        {    
            stepTimer = 0f;

            // 足音を止める
            if (audioSource != null && audioSource.isPlaying)
                audioSource.Stop();

            return;
        }

        // 歩いている間、まだ音が鳴っていなければ足音再生
        if (audioSource != null && footstepClip != null && !audioSource.isPlaying)
            audioSource.Play();

        // 動いている間はタイマーを進める
        stepTimer += Time.deltaTime;

        if(stepTimer >= walkStepInterval)
        {
            stepTimer = 0f;

            // 敵に音の位置と範囲を伝える
            SoundManager.EmitSound(transform.position, walkSoundRange);
        }
    }
}
