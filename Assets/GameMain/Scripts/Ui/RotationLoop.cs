using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class RotationLoop : MonoBehaviour
{
    public float duration = 1f; // Thời gian để xoay một vòng tròn (giây)

    void Start()
    {
        // Sử dụng DOTween để xoay vòng tròn liên tục
        transform.DORotate(new Vector3(0, 0, 360), duration, RotateMode.FastBeyond360)
            .SetLoops(-1, LoopType.Restart) // Lặp lại vô hạn và khởi động lại từ đầu khi hoàn thành mỗi lần
            .SetEase(Ease.Linear); // Sử dụng giữa Linear cho chuyển động liên tục mượt mà
    }
}
