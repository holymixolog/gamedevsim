using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SidebarUI : MonoBehaviour
{
    [Header("Links")]
    public RectTransform Sidebar;
    public Button HandleButton;
    public RectTransform HandleRect;
    public TMP_Text HandleText;

    [Header("State")]
    public bool StartOpen = true;

    [Header("Animation")]
    public float SmoothTime = 0.08f;

    private bool _isOpen;
    private float _targetX;
    private float _velX;

    private float _sidebarWidth;
    private float _handleWidth;
    private float _closedX;

    private void Awake()
    {
        if (HandleButton != null)
            HandleButton.onClick.AddListener(Toggle);
    }

    private void Start()
    {
        if (Sidebar == null) return;

        if (HandleRect == null && HandleButton != null)
            HandleRect = HandleButton.GetComponent<RectTransform>();

        Canvas.ForceUpdateCanvases();

        _sidebarWidth = Sidebar.rect.width;
        if (_sidebarWidth <= 1f) _sidebarWidth = 380f;

        _handleWidth = (HandleRect != null) ? HandleRect.rect.width : 44f;
        if (_handleWidth <= 1f) _handleWidth = 44f;

        // Закрыто: оставляем ручку торчать
        _closedX = -(_sidebarWidth - _handleWidth);

        _isOpen = StartOpen;
        _targetX = _isOpen ? 0f : _closedX;

        var p = Sidebar.anchoredPosition;
        p.x = _targetX;
        Sidebar.anchoredPosition = p;

        RefreshHandleText();
    }

    private void Update()
    {
        if (Sidebar == null) return;

        var p = Sidebar.anchoredPosition;
        p.x = Mathf.SmoothDamp(p.x, _targetX, ref _velX, SmoothTime);
        Sidebar.anchoredPosition = p;
    }

    public void Toggle()
    {
        if (Sidebar == null) return;

        _isOpen = !_isOpen;
        _targetX = _isOpen ? 0f : _closedX;

        RefreshHandleText();
    }

    private void RefreshHandleText()
    {
        if (HandleText == null) return;
        HandleText.text = _isOpen ? "<" : ">";
    }
}
