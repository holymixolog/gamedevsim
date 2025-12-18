using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TopBarUI : MonoBehaviour
{
    [Header("UI (перетащи сюда из Hierarchy)")]
    public TMP_Text TextDate;
    public TMP_Text TextMoney;
    public TMP_Text TextResearch;

    public Button BtnPause;
    public Button BtnX1;
    public Button BtnX2;
    public Button BtnX5;

    [Header("Системы (перетащи объект Systems)")]
    public GameTimeSystem TimeSystem;
    public EconomySystem Economy;
    public ResearchSystem Research;

    [Header("Настройки отображения")]
    public string MoneyPrefix = "$";

    private void Awake()
    {
        if (BtnPause != null) BtnPause.onClick.AddListener(() => { if (TimeSystem != null) TimeSystem.PauseToggle(); });
        if (BtnX1 != null) BtnX1.onClick.AddListener(() => { if (TimeSystem != null) TimeSystem.SetSpeed(1f); });
        if (BtnX2 != null) BtnX2.onClick.AddListener(() => { if (TimeSystem != null) TimeSystem.SetSpeed(2f); });
        if (BtnX5 != null) BtnX5.onClick.AddListener(() => { if (TimeSystem != null) TimeSystem.SetSpeed(5f); });
    }

    private void OnEnable()
    {
        if (TimeSystem != null)
        {
            TimeSystem.OnDateChanged += Refresh;
            TimeSystem.OnSpeedChanged += Refresh;
        }

        if (Economy != null) Economy.OnMoneyChanged += Refresh;
        if (Research != null) Research.OnResearchChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (TimeSystem != null)
        {
            TimeSystem.OnDateChanged -= Refresh;
            TimeSystem.OnSpeedChanged -= Refresh;
        }

        if (Economy != null) Economy.OnMoneyChanged -= Refresh;
        if (Research != null) Research.OnResearchChanged -= Refresh;
    }

    public void Refresh()
    {
        if (TextDate != null && TimeSystem != null)
            TextDate.text = TimeSystem.GetDateString();

        if (TextMoney != null && Economy != null)
            TextMoney.text = Economy.GetMoneyString(MoneyPrefix);

        if (TextResearch != null && Research != null)
            TextResearch.text = Research.GetResearchString();
    }
}
