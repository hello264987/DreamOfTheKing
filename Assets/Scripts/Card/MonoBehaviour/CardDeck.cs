using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class CardDeck : MonoBehaviour
{
    public CardManager cardManager;
    public CardLayoutManager layoutManager;
    public Vector3 deckPosition;
    private List<CardDataSO> drawDeck = new(); //抽牌堆
    private List<CardDataSO> discardDeck = new(); //棄牌堆
    private List<Card> handCardObjectList = new(); //當前手牌(每回合)

    [Header(header: "事件廣播")]
    public IntEventSO drawCountEvent;
    public IntEventSO discardCountEvent;

    //todo:測試用
    void Start()
    {
        InitializeDeck();
    }

    public void InitializeDeck()
    {
        drawDeck.Clear();
        foreach (var entry in cardManager.currentLibrary.CardLibraryList)
        {
            for (int i = 0; i < entry.amount; i++)
            {
                drawDeck.Add(entry.cardData);
            }
        }

        //TODO: 洗牌/更新抽牌堆or棄牌堆顯示數字
        ShuffleDeck();
    }

    [ContextMenu("測試抽牌")]
    public void TestDrawCard()
    {
        DrawCard(1);
    }

    /// <summary>
    /// 事件監聽函數
    /// </summary>
    public void NewTurnDrawCards()
    {
        DrawCard(amount: 4);
    }

    public void DrawCard(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (drawDeck.Count == 0)
            {
                //TODO: 洗牌/更新抽牌堆or棄牌堆顯示數字
                foreach (var item in discardDeck)
                {
                    drawDeck.Add(item);
                }
                ShuffleDeck();
            }
            CardDataSO currentCardData = drawDeck[0];
            drawDeck.RemoveAt(index: 0);

            //更新UI數字
            drawCountEvent.RaisEvent(drawDeck.Count, this);

            var card = cardManager.GetCardObject().GetComponent<Card>();
            //初始化
            card.Init(currentCardData);
            card.transform.position = deckPosition;

            handCardObjectList.Add(card);
            var delay = i * 0.2f;
            SetCardLayout(delay);
        }
    }

    /// <summary>
    /// 設置卡牌布局，抽排跟打牌都用的到，可以用來判斷牌的費用是否可打
    /// </summary>
    /// <param name="delay"></param>
    private void SetCardLayout(float delay)
    {
        for (int i = 0; i < handCardObjectList.Count; i++)
        {
            Card currentCard = handCardObjectList[i];

            CardTransform cardTransform = layoutManager.GetCardTransform(i, handCardObjectList.Count);

            //currentCard.transform.SetPositionAndRotation(cardTransform.pos, cardTransform.rotation);

            //卡牌能量判斷
            currentCard.UpdateCardState();

            currentCard.isAnimating = true;

            currentCard.transform.DOScale(Vector3.one, duration: 0.2f).SetDelay(delay).onComplete = () =>
            {
                currentCard.transform.DOMove(cardTransform.pos, duration: 0.5f).onComplete = () => currentCard.isAnimating = false;
                currentCard.transform.DORotateQuaternion(cardTransform.rotation, duration: 0.5f);
            };

            //設置卡牌排序
            currentCard.GetComponent<SortingGroup>().sortingOrder = i;
            currentCard.UpdatePositionRotation(cardTransform.pos, cardTransform.rotation);
        }
    }

    /// <summary>
    /// 洗牌
    /// </summary>
    private void ShuffleDeck()
    {
        discardDeck.Clear();
        //TODO: 更新UI顯示數量
        drawCountEvent.RaisEvent(drawDeck.Count, this);
        discardCountEvent.RaisEvent(discardDeck.Count, this);


        for (int i = 0; i < drawDeck.Count; i++)
        {
            CardDataSO temp = drawDeck[i];
            int randomIndex = Random.Range(i, drawDeck.Count);
            drawDeck[i] = drawDeck[randomIndex];
            drawDeck[randomIndex] = temp;
        }
    }

    /// <summary>
    /// 棄牌邏輯，事件函數
    /// </summary>
    /// <param name="card"></param>
    public void DiscardCard(object obj)
    {
        Card card = obj as Card;

        discardDeck.Add(card.cardData);
        handCardObjectList.Remove(card);

        cardManager.DiscardCard(card.gameObject);

        discardCountEvent.RaisEvent(discardDeck.Count, this);
        SetCardLayout(0f);
    }

    /// <summary>
    /// 事件監聽函數
    /// </summary>
    public void OnPlayerTurnEnd()
    {
        for (int i = 0; i < handCardObjectList.Count; i++)
        {
            //DiscardCard(handCardObjectList[i]); 不能直接用，因為SetCardLayout會用手上的排去排序
            discardDeck.Add(handCardObjectList[i].cardData);
            cardManager.DiscardCard(handCardObjectList[i].gameObject);
        }

        handCardObjectList.Clear();
        discardCountEvent.RaisEvent(discardDeck.Count, this);
    }


    public void ReleaseAllCards(object obj)
    {
        foreach (var card in handCardObjectList)
        {
            cardManager.DiscardCard(card.gameObject);
        }

        handCardObjectList.Clear();
        InitializeDeck();
    }
}
