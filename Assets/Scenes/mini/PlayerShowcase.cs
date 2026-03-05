using UnityEngine;

public class PlayerShowcase : MonoBehaviour
{
    private Animator anim;

    // Tối ưu hóa: Dùng StringToHash để xử lý parameter nhanh hơn
    private readonly int speedHash = Animator.StringToHash("Speed");
    private readonly int attackHash = Animator.StringToHash("Attack");

    // Lưu lại giá trị tốc độ khung hình trước để so sánh
    private float currentSpeed = -1f;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Lấy input trái/phải và chuyển thành số dương
        float moveInput = Mathf.Abs(Input.GetAxisRaw("Horizontal"));

        // Chỉ gửi lệnh đến Animator khi giá trị thực sự thay đổi
        if (moveInput != currentSpeed)
        {
            anim.SetFloat(speedHash, moveInput);
            currentSpeed = moveInput;
        }

        // Kích hoạt animation đánh
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger(attackHash);
        }
    }
}