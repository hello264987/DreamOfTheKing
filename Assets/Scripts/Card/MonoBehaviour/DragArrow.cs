using UnityEngine;

public class DragArrow : MonoBehaviour
{
    private LineRenderer lineRenderer;
    //用到貝賽爾曲線
    public int pointsCount;
    public float arcModifier;
    private Vector3 mousePos;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, z: 10.0f));
        //lineRenderer.SetPosition(index: 0, transform.position);
        //lineRenderer.SetPosition(index: 1, mousePos);

        SetArrowPosition();
    }

    public void SetArrowPosition()
    {
        Vector3 cardPosition = transform.position; //卡牌位置
        Vector3 direction = mousePos - cardPosition; //從卡牌指向鼠標的方向
        Vector3 normalizedDirection = direction.normalized; //歸一化方向

        // 計算垂直于卡牌到鼠標方向的向量
        Vector3 perpendicular = new(-normalizedDirection.y, normalizedDirection.x, normalizedDirection.z);

        // 設置控制點的偏移量
        Vector3 offset = perpendicular * arcModifier; // 你可以調整這個值來改變曲線的形狀

        Vector3 controlPoint = (cardPosition + mousePos) / 2 + offset; // 控制點


        lineRenderer.positionCount = pointsCount; // 設置 LineRenderer 的點的數量

        for (int i = 0; i < pointsCount; i++)
        {
            float t = i / (float)(pointsCount - 1);
            Vector3 point = CalculateQuadraticBezierPoint(t, cardPosition, controlPoint, mousePos);
            lineRenderer.SetPosition(i, point);
        }
    }

    //計算二次貝塞爾曲線點
    Vector3 CalculateQuadraticBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        Vector3 p = uu * p0; // 第一項
        p += 2 * u * t * p1; // 第二項
        p += tt * p2; // 第三項

        return p;
    }

}
