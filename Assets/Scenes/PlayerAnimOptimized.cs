using UnityEngine;

public class PlayerAnimOptimized : MonoBehaviour
{
    private Animator anim;

    // BONUS: Tối ưu 1 - Dùng StringToHash để mã hóa tên Parameter thành số nguyên (int)
    private readonly int speedHash = Animator.StringToHash("Speed");
    private readonly int attackHash = Animator.StringToHash("Attack");

    // Tối ưu 2 - Biến lưu trữ giá trị cũ để tránh gán (set) liên tục
    private float currentSpeed = -1f;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Lấy input di chuyển (dùng Mathf.Abs để lấy giá trị tuyệt đối luôn dương)
        float moveInput = Mathf.Abs(Input.GetAxisRaw("Horizontal"));

        // TỐI ƯU 2: Chỉ gọi lệnh SetFloat khi giá trị thực sự thay đổi
        if (moveInput != currentSpeed)
        {
            anim.SetFloat(speedHash, moveInput);
            currentSpeed = moveInput; // Cập nhật lại giá trị cũ sau khi set
        }

        // Gọi Trigger tấn công 
        // (Trigger tự nó đã tối ưu vì chỉ chạy 1 lần khi nhấn phím, không cần tạo biến check chặn lặp)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger(attackHash);
        }
    }
}