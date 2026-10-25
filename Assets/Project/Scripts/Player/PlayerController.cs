using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private CharacterController characterController;
    private Vector2 moveInput;
    private bool isRunningInput;

    [Header("移動設定")]
    [SerializeField] private float moveSpeed;       // 移動スピード
    [SerializeField] private float gravity;         // 重力

    [Header("参照設定")]
    [SerializeField] private CameraCotroller cameraController;

    private Vector3 velocity;

    void Start()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        Move();

        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        if(animator != null)
        {
            // Animatorのパラメータを更新
            animator.SetBool("isWalking", isMoving);

        }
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
        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);

        // 重力の適用
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }
}
