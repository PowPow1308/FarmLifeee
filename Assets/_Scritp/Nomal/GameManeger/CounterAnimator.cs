using UnityEngine;
using System.Collections;
using TMPro;

public class CounterAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    public float punchScale = 1.4f;      // Phóng to lên bao nhiêu
    public float duration = 0.3f;         // Thời gian animation
    
    private Vector3 originalScale;
    private Coroutine currentAnim;
    
    void Awake()
    {
        originalScale = transform.localScale;
    }

    // Gọi hàm này khi số lượng thay đổi
    public void PlayPunch(bool isIncrease = true)
    {
        if (currentAnim != null) StopCoroutine(currentAnim);
        currentAnim = StartCoroutine(PunchAnim(isIncrease));
    }

    IEnumerator PunchAnim(bool isIncrease)
    {
        float targetScale = isIncrease ? punchScale : 0.7f; // Tăng = to ra, giảm = nhỏ lại
        float half = duration * 0.5f;
        float t = 0f;

        // Phase 1: Scale lên/xuống
        while (t < half)
        {
            t += Time.deltaTime;
            float lerp = t / half;
            float scale = Mathf.Lerp(1f, targetScale, EaseOut(lerp));
            transform.localScale = originalScale * scale;
            yield return null;
        }

        // Phase 2: Trở về original
        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float lerp = t / half;
            float scale = Mathf.Lerp(targetScale, 1f, EaseOut(lerp));
            transform.localScale = originalScale * scale;
            yield return null;
        }

        transform.localScale = originalScale;
    }

    float EaseOut(float t) => 1f - (1f - t) * (1f - t);
}