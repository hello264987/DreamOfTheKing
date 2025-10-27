using System.Collections.Generic;
using UnityEngine;

public class CardLayoutManager : MonoBehaviour
{
    public bool isHoriziontal;
    public float maxWidth = 7f;
    public float cardSpacing = 2f;
    [Header(header: "弧形參數")]
    public float angleBetweenCards = 7f;
    public float radisu = 17f;
    public Vector3 centerPoint;

    private void Awake()
    {
        centerPoint = isHoriziontal ? Vector3.up * -4.5f : Vector3.up * -21.5f;
    }

    [SerializeField] private List<Vector3> cardPositions = new();
    private List<Quaternion> cardRotations = new();

    public CardTransform GetCardTransform(int index, int totalCards)
    {
        CalculatePosition(totalCards, isHoriziontal);

        return new CardTransform(cardPositions[index], cardRotations[index]);
    }

    private void CalculatePosition(int numberOfCards, bool horizontal)
    {
        cardPositions.Clear();
        cardRotations.Clear();
        if (horizontal)
        {
            float currentWidth = cardSpacing * (numberOfCards - 1);
            float totalWidth = Mathf.Min(currentWidth, maxWidth);

            float currentSpacing = totalWidth > 0 ? totalWidth / (numberOfCards - 1) : 0;

            for (int i = 0; i < numberOfCards; i++)
            {
                float xPos = 0 - (totalWidth / 2) + (i * currentSpacing);

                var pos = new Vector3(xPos, centerPoint.y, z: 0);
                var rotation = Quaternion.identity;

                cardPositions.Add(pos);
                cardRotations.Add(rotation);
            }
        }
        else
        {
            //起始點
            float cardAngle = (numberOfCards - 1) * angleBetweenCards / 2;
            //有個最低起點，這邊預設5張
            float lastCardAngle = 15f;
            cardAngle = Mathf.Min(cardAngle, lastCardAngle);
            //間格點
            if (numberOfCards >= 5)
            {
                angleBetweenCards = 30 / numberOfCards;
            }
            else
            {
                angleBetweenCards = 7f;
            }

            for (int i = 0; i < numberOfCards; i++)
            {
                var pos = FanCardPosition(cardAngle - i * angleBetweenCards);

                var rotation = Quaternion.Euler(x: 0, y: 0, cardAngle - i * angleBetweenCards);
                cardPositions.Add(pos);
                cardRotations.Add(rotation);
            }
        }
    }

    private Vector3 FanCardPosition(float angle)
    {
        return new Vector3(
            centerPoint.x - Mathf.Sin(Mathf.Deg2Rad * angle) * radisu,
            centerPoint.y + Mathf.Cos(Mathf.Deg2Rad * angle) * radisu,
            z: 0
        );
    }
}
