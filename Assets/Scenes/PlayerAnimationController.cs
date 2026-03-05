using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        // Lấy component Animator đang gắn trên Player
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Đọc input di chuyển trái/phải (phím A/D hoặc Mũi tên)
        float moveInput = Input.GetAxisRaw("Horizontal");

        // Dùng Mathf.Abs để lấy giá trị tuyệt đối (luôn dương) vì di chuyển sang trái sẽ ra số âm
        float speed = Mathf.Abs(moveInput);

        // Gán giá trị speed vào Parameter "Speed" trong Animator
        anim.SetFloat("Speed", speed);

        // 2. Đọc input Tấn công (Bấm phím Space)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Kích hoạt Parameter Trigger "Attack"
            anim.SetTrigger("Attack");
        }
    }
}