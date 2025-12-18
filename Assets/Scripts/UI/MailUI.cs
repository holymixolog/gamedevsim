using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MailUI : MonoBehaviour
{
    [Header("UI")]
    public Button MailButton;
    public GameObject MailWindow;
    public Button CloseButton;

    [Header("Badge")]
    public GameObject BadgeRoot;
    public TMP_Text BadgeText;

    [Header("Temp")]
    public int UnreadCount = 3;

    private void Awake()
    {
        if (MailButton != null) MailButton.onClick.AddListener(ToggleWindow);
        if (CloseButton != null) CloseButton.onClick.AddListener(CloseWindow);
    }

    private void Start()
    {
        RefreshBadge();
    }

    private void ToggleWindow()
    {
        if (MailWindow == null) return;

        bool next = !MailWindow.activeSelf;
        MailWindow.SetActive(next);

        // ѕока так: открыл окно = считаем прочитанным
        if (next)
        {
            UnreadCount = 0;
            RefreshBadge();
        }
    }

    private void CloseWindow()
    {
        if (MailWindow == null) return;
        MailWindow.SetActive(false);
    }

    private void RefreshBadge()
    {
        if (BadgeText != null) BadgeText.text = UnreadCount.ToString();
        if (BadgeRoot != null) BadgeRoot.SetActive(UnreadCount > 0);
    }
}
