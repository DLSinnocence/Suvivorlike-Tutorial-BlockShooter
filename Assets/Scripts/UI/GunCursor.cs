using UnityEngine;

public class GunCursor : MonoBehaviour
{
    private float pressedTime = 0f; // 按下时间
    void Update()
    {
        // 获取鼠标位置
        Vector2 mousePosition = Input.mousePosition;
        // 转换为画布坐标
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            transform.parent.GetComponent<RectTransform>(),
            mousePosition,
            Camera.main,
            out Vector2 localPoint
        );
        // 设置光标位置
        transform.localPosition = localPoint;
        if (Input.GetMouseButton(0))
        {
            pressedTime += Time.deltaTime; // 增加按下时间
        }
        else
        {
            pressedTime -= Time.deltaTime;
        }

        pressedTime = Mathf.Clamp(pressedTime, 0, 0.5f);
        transform.localScale = Mathf.Lerp(1, 1.2f, pressedTime * 2) * Vector3.one;
    }
}