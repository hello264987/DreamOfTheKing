using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class HealthBarController : MonoBehaviour
{
    private CharacterBase currentCharacter;

    [Header("Elements")]
    public Transform healthBarTransform;
    private UIDocument healthBarDocument;
    private ProgressBar healthBar;

    private VisualElement defenseElement;
    private Label defenseAmountLabel;

    private VisualElement buffElement;
    private Label buffRound;
    [Header("buff sprite")]
    public Sprite buffSprite;
    public Sprite debuffSprite;

    public Enemy enemy;
    private VisualElement intentSprite;
    private Label intentAmount;

    private void Awake()
    {
        currentCharacter = GetComponent<CharacterBase>();
        enemy = GetComponent<Enemy>();
    }

    void OnEnable()
    {
        //初始化血條
        InitHealthBar();
    }

    private void MoveToWorldPosition(VisualElement element, Vector3 worldPosition, Vector2 size)
    {
        Rect rect = RuntimePanelUtils.CameraTransformWorldToPanelRect(element.panel, worldPosition, size, Camera.main);
        element.transform.position = rect.position;
    }

    [ContextMenu("Get UI Position")]
    public void InitHealthBar()
    {
        healthBarDocument = GetComponent<UIDocument>();
        healthBar = healthBarDocument.rootVisualElement.Q<ProgressBar>(name: "HealthBar");

        healthBar.highValue = currentCharacter.MaxHp;
        MoveToWorldPosition(healthBar, healthBarTransform.position, Vector2.zero);

        defenseElement = healthBar.Q<VisualElement>(name: "Defense");
        defenseAmountLabel = defenseElement.Q<Label>(name: "DefenseAmount");
        defenseElement.style.display = DisplayStyle.None;

        buffElement = healthBar.Q<VisualElement>(name: "Buff");
        buffRound = buffElement.Q<Label>(name: "BuffRound");
        buffElement.style.display = DisplayStyle.None;

        intentSprite = healthBar.Q<VisualElement>(name: "Intent");
        intentAmount = intentSprite.Q<Label>(name: "IntentAmount");
        intentSprite.style.display = DisplayStyle.None;
    }

    private void Update()
    {
        UpdateHealthBar();
    }

    public void UpdateHealthBar()
    {
        if (currentCharacter.isDead)
        {
            healthBar.style.display = DisplayStyle.None;
            return;
        }

        if (healthBar != null)
        {
            healthBar.title = $"{currentCharacter.CurrentHp}/{currentCharacter.MaxHp}";

            healthBar.value = currentCharacter.CurrentHp;

            //??Remove?A?O??s?}?l?C???S??
            healthBar.RemoveFromClassList(className: "highHealth");
            healthBar.RemoveFromClassList(className: "mediumHealth");
            healthBar.RemoveFromClassList(className: "lowHealth");

            var percentage = (float)currentCharacter.CurrentHp / (float)currentCharacter.MaxHp;

            if (percentage < 0.3f)
            {
                healthBar.AddToClassList(className: "lowHealth");
            }
            else if (percentage < 0.6f)
            {
                healthBar.AddToClassList(className: "mediumHealth");
            }
            else
            {
                healthBar.AddToClassList(className: "highHealth");
            }
        }

        //debuff部分
        defenseElement.style.display = currentCharacter.defense.currentValue > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        defenseAmountLabel.text = currentCharacter.defense.currentValue.ToString();

        //buff部分
        buffElement.style.display = currentCharacter.buffRound.currentValue > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        buffRound.text = currentCharacter.buffRound.currentValue.ToString();
        buffElement.style.backgroundImage = currentCharacter.baseStrength > 1 ? new StyleBackground(buffSprite) : new StyleBackground(debuffSprite);
    }

    /// <summary>
    /// 設置
    /// </summary>
    public void SetIntentElement()
    {
        intentSprite.style.display = DisplayStyle.Flex;
        intentSprite.style.backgroundImage = new StyleBackground(enemy.currentAction.intentSprite);

        //力量控制
        var value = enemy.currentAction.effect.value;
        if (enemy.currentAction.effect.GetType() == typeof(DamageEffect))
        {
            //是math不是mathf
            value = (int)math.round(enemy.currentAction.effect.value * enemy.baseStrength);
        }

        intentAmount.text = value.ToString();
    }

    /// <summary>
    /// 隱藏
    /// </summary>
    public void HideIntentElement()
    {
        intentSprite.style.display = DisplayStyle.None;
    }
}
