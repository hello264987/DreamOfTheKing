using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class CardManager : MonoBehaviour
{
    public PoolTool poolTool;
    public List<CardDataSO> cardDataList; //遊戲中所有可能出現的卡牌
    [Header(header: "卡牌庫")]
    public CardLibrarySO newGameCardLibrary; //新遊戲時初始化的卡牌庫
    public CardLibrarySO currentLibrary; //當前玩家開牌庫

    private int previousIndex;

    private void Awake()
    {
        InitializeCardDataList();

        foreach (var item in newGameCardLibrary.CardLibraryList)
        {
            currentLibrary.CardLibraryList.Add(item);
        }
    }
    private void OnDisable()
    {
        currentLibrary.CardLibraryList.Clear();
    }

    #region 獲取項目卡牌
    /// <summary>
    /// 初始化獲得所有項目卡牌資源
    /// </summary>
    private void InitializeCardDataList()
    {
        //key 關鍵字
        Addressables.LoadAssetsAsync<CardDataSO>(key: "CardData", callback: null).Completed += OnCardDataLoaded;
    }

    /// <summary>
    /// 回調函數
    /// </summary>
    /// <param name="handle"></param>
    private void OnCardDataLoaded(AsyncOperationHandle<IList<CardDataSO>> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            cardDataList = new List<CardDataSO>(handle.Result);
        }
        else
        {
            Debug.LogError(message: "No CardData Found");
        }
    }
    #endregion

    /// <summary>
    /// 抽卡時調用的函數或的卡牌GameObject
    /// </summary>
    /// <returns></returns>
    public GameObject GetCardObject()
    {
        var cardObj = poolTool.GetObjectFromPool();
        cardObj.transform.localScale = Vector3.zero;
        return cardObj;
    }

    public void DiscardCard(GameObject cardObj)
    {
        poolTool.ReturnObjectToPool(cardObj);
    }

    public CardDataSO GetNewCardData()
    {
        var randomIndex = 0;
        do
        {
            randomIndex = Random.Range(minInclusive: 0, cardDataList.Count);
        } while (previousIndex == randomIndex);
        previousIndex = randomIndex;
        return cardDataList[randomIndex];
    }

    /// <summary>
    /// 解鎖添加新卡牌
    /// </summary>
    /// <param name="newCardData"></param>
    public void UnLockCard(CardDataSO newCardData)
    {
        var newCard = new CardLibraryEntry
        {
            cardData = newCardData,
            amount = 1,
        };

        if (currentLibrary.CardLibraryList.Contains(newCard))
        {
            var target = currentLibrary.CardLibraryList.Find(t => t.cardData == newCardData);
            target.amount++;
        }
        else
        {
            currentLibrary.CardLibraryList.Add(newCard);
        }
    }
}
