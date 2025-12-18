using UnityEngine;
using UnityEngine.UI;

public class ScreenManagerUI : MonoBehaviour
{
    [Header("Buttons (Sidebar)")]
    public Button Btn_Projects;
    public Button Btn_Tech;
    public Button Btn_Engine;
    public Button Btn_Marketing;
    public Button Btn_Staff;
    public Button Btn_Companies;
    public Button Btn_Finance;
    public Button Btn_Calendar;
    public Button Btn_Stats;
    public Button Btn_Settings;

    [Header("Screens (MainView)")]
    public GameObject Screen_Empty;
    public GameObject Screen_Projects;
    public GameObject Screen_Tech;
    public GameObject Screen_Engine;
    public GameObject Screen_Marketing;
    public GameObject Screen_Staff;
    public GameObject Screen_Companies;
    public GameObject Screen_Finance;
    public GameObject Screen_Calendar;
    public GameObject Screen_Stats;
    public GameObject Screen_Settings;

    private GameObject[] _all;

    private void Awake()
    {
        _all = new[]
        {
            Screen_Empty,
            Screen_Projects,
            Screen_Tech,
            Screen_Engine,
            Screen_Marketing,
            Screen_Staff,
            Screen_Companies,
            Screen_Finance,
            Screen_Calendar,
            Screen_Stats,
            Screen_Settings
        };

        if (Btn_Projects != null) Btn_Projects.onClick.AddListener(() => Show(Screen_Projects));
        if (Btn_Tech != null) Btn_Tech.onClick.AddListener(() => Show(Screen_Tech));
        if (Btn_Engine != null) Btn_Engine.onClick.AddListener(() => Show(Screen_Engine));
        if (Btn_Marketing != null) Btn_Marketing.onClick.AddListener(() => Show(Screen_Marketing));
        if (Btn_Staff != null) Btn_Staff.onClick.AddListener(() => Show(Screen_Staff));
        if (Btn_Companies != null) Btn_Companies.onClick.AddListener(() => Show(Screen_Companies));
        if (Btn_Finance != null) Btn_Finance.onClick.AddListener(() => Show(Screen_Finance));
        if (Btn_Calendar != null) Btn_Calendar.onClick.AddListener(() => Show(Screen_Calendar));
        if (Btn_Stats != null) Btn_Stats.onClick.AddListener(() => Show(Screen_Stats));
        if (Btn_Settings != null) Btn_Settings.onClick.AddListener(() => Show(Screen_Settings));
    }

    private void Start()
    {
        Show(Screen_Empty);
    }

    private void Show(GameObject target)
    {
        for (int i = 0; i < _all.Length; i++)
        {
            if (_all[i] == null) continue;
            _all[i].SetActive(_all[i] == target);
        }
    }
}
