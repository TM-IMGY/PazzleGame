using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    [Header("パネル")]
    [SerializeField] private GameObject homePanel;
    [SerializeField] private GameObject setupPanel;
    [SerializeField] private GameObject gachaPanel;
    [SerializeField] private GameObject pieceSelectPanel;
    [SerializeField] private GameObject backgroundSelectPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject gachaResultPanel;

    [Header("ボタン")]
    [SerializeField] private Button playBtn;
    [SerializeField] private Button setupBtn;
    [SerializeField] private Button gachaBtn;
    [SerializeField] private Button returnFromSetupPanelBtn;
    [SerializeField] private Button returnFromGachaPanelBtn;
    [SerializeField] private Button pieceBtn;
    [SerializeField] private Button backgroundBtn;
    [SerializeField] private Button settingsBtn;
    [SerializeField] private Button returnFromSettingsPanelBtn;
    [SerializeField] private Button gacha1rollBtn;
    [SerializeField] private Button gacha10rollBtn;
    [SerializeField] private Button returnFromGachaResultBtn;
    [SerializeField] private Button retryGachaBtn;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private Transform pieceGridParent;
    [SerializeField] private GameObject pieceIconPrefab;
    [SerializeField] private Image[] selectedPieceSlot;
    [SerializeField] private Sprite emptySlotSprite;
    [SerializeField] private ScrollRect slotScrollRect;

    [SerializeField] private int gachaCost;

    [SerializeField] private Transform backgroundGridParent;
    [SerializeField] private GameObject backgroundIconPrefab;
    [SerializeField] private Image previewBackground;

    [Header("ガチャ演出")]
    public GachaEffectController effectController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // タイトル画面のボタン
        playBtn.onClick.AddListener(OnPlayClicked);
        setupBtn.onClick.AddListener(() => { SEManager.Instance.PlayButtonClick(); FadeBetweenPanels(homePanel, setupPanel); });
        gachaBtn.onClick.AddListener(() => { SEManager.Instance.PlayButtonClick(); FadeBetweenPanels(homePanel, gachaPanel); });
        settingsBtn.onClick.AddListener(() => { SEManager.Instance.PlayButtonClick(); FadeBetweenPanels(homePanel, settingsPanel); });

        // セットアップ画面のボタン
        returnFromSetupPanelBtn.onClick.AddListener(OnReturnFromSetupPanelClicked);
        returnFromGachaPanelBtn.onClick.AddListener(() => { SEManager.Instance.PlayButtonClick(); FadeBetweenPanels(gachaPanel, homePanel); });

        pieceBtn.onClick.AddListener(() =>
        {
            OpenOnlyThisPanel(pieceSelectPanel);
            UpdateGrid(true);
            UpdateSlots();
        });
        backgroundBtn.onClick.AddListener(() =>
        {
            OpenOnlyThisPanel(backgroundSelectPanel);
            UpdateGrid(false);
            UpdatePreviewBackground();
        });

        // 設定画面のボタン
        returnFromSettingsPanelBtn.onClick.AddListener(() => { SEManager.Instance.PlayButtonClick(); FadeBetweenPanels(settingsPanel, homePanel); });

        // ガチャパネル内
        gacha1rollBtn.onClick.AddListener(() => TryExecuteGacha(1));
        gacha10rollBtn.onClick.AddListener(() => TryExecuteGacha(10));
        returnFromGachaResultBtn.onClick.AddListener(() =>
        {
            SEManager.Instance.PlayButtonClick();
            gachaResultPanel.SetActive(false);
        });

        effectController.onRetryRequested = (count) =>
        {
            SEManager.Instance.PlayButtonClick();
            TryExecuteGacha(count);
        };

        // 初期化
        setupPanel.SetActive(false);
        gachaPanel.SetActive(false);
        pieceSelectPanel.SetActive(false);
        backgroundSelectPanel.SetActive(false);
        settingsPanel.SetActive(false);
        UpdateCoinUI();
    }

    void OnPlayClicked()
    {
        SEManager.Instance.PlayButtonClick();
        SceneManager.LoadScene("GameScene");
    }

    public void UpdateCoinUI()
    {
        int coin = GameDataManager.Instance.CurrentPlayerData.coin;
        coinText.text = coin.ToString();
    }

    void UpdateGrid(bool isPiece)
    {
        // Transform gridParent = pieceGridParent;
        Transform gridParent = isPiece ? pieceGridParent : backgroundGridParent;

        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }

        var playerData = GameDataManager.Instance.CurrentPlayerData;

        if (isPiece)
        {
            foreach (var piece in playerData.ownedPieces)
            {
                var data = PieceLibrary.Instance.Get(piece.id);
                if (data == null) continue;

                GameObject iconObj = Instantiate(pieceIconPrefab, gridParent);
                var icon = iconObj.GetComponent<PieceIcon>();
                icon.Setup(data);

                int slotIndex = System.Array.IndexOf(playerData.selectedPieceIDs, piece.id);
                if (slotIndex >= 0)
                {
                    icon.SetSlotNumber(slotIndex + 1);
                }
                else
                {
                    icon.ClearSlotNumber();
                }

                iconObj.GetComponent<Button>().onClick.AddListener(() => OnPieceClicked(piece.id));
            }
        }
        else
        {
            foreach (var bg in playerData.ownedBackground)
            {
                var data = BGLibrary.Instance.Get(bg.id);
                if (data == null) continue;

                GameObject iconObj = Instantiate(backgroundIconPrefab, gridParent);
                var icon = iconObj.GetComponent<BGIcon>();

                bool isSelected = (playerData.selectedBackgroundID == bg.id);
                icon.Setup(data, isSelected);

                iconObj.GetComponent<Button>().onClick.AddListener(() => OnBackgroundClicked(bg.id));
            }
        }

    }

    void OnPieceClicked(int id)
    {
        var data = GameDataManager.Instance.CurrentPlayerData;

        // すでに選択されている場合→解除（スロットを空きにする）
        int index = System.Array.IndexOf(data.selectedPieceIDs, id);
        if (index >= 0)
        {
            data.selectedPieceIDs[index] = -1;
            ScrollToSlot(index);
            SEManager.Instance.PlayButtonClick();
        }
        else
        {
            int emptySlot = GetFirstEmptySlotIndex(data.selectedPieceIDs);
            if (emptySlot != -1)
            {
                SEManager.Instance.PlayButtonClick();
                data.selectedPieceIDs[emptySlot] = id;

                ScrollToSlot(emptySlot);
            }
            // 9個以上のピースを選択した場合
            else
            {
                SEManager.Instance.PlayError();
            }
        }

        UpdateSlots();
        GameDataManager.Instance.Save();
        UpdateGrid(true);
    }

    void UpdateSlots()
    {
        var selectedIDs = GameDataManager.Instance.CurrentPlayerData.selectedPieceIDs;

        for (int i = 0; i < selectedPieceSlot.Length; i++)
        {
            if (i < selectedIDs.Length && selectedIDs[i] != -1)
            {
                var data = PieceLibrary.Instance.Get(selectedIDs[i]);
                if (data != null)
                {
                    selectedPieceSlot[i].sprite = data.pieceSprite;
                }
            }
            else
            {
                selectedPieceSlot[i].sprite = emptySlotSprite;
            }
        }
    }

    int GetFirstEmptySlotIndex(int[] selectedIDs)
    {
        for (int i = 0; i < selectedIDs.Length; i++)
        {
            if (selectedIDs[i] == -1)
            {
                return i;
            }
        }
        return -1;
    }

    private void ScrollToSlot(int index)
    {
        if (index < 0 || index >= selectedPieceSlot.Length) return;

        RectTransform target = selectedPieceSlot[index].GetComponent<RectTransform>();

        float normalizedPosition = (float)index / (selectedPieceSlot.Length - 1);

        slotScrollRect.horizontalNormalizedPosition = normalizedPosition;
    }

    void OnBackgroundClicked(int id)
    {
        var playerData = GameDataManager.Instance.CurrentPlayerData;
        playerData.selectedBackgroundID = id;
        GameDataManager.Instance.Save();
        UpdatePreviewBackground();
        UpdateGrid(false);
        SEManager.Instance.PlayButtonClick();
    }

    void UpdatePreviewBackground()
    {
        int id = GameDataManager.Instance.CurrentPlayerData.selectedBackgroundID;
        var data = BGLibrary.Instance.Get(id);
        if (data != null && data.backgroundSprite != null)
        {
            previewBackground.sprite = data.backgroundSprite;
        }
        else
        {
            previewBackground.sprite = null;
        }
    }

    void FadeBetweenPanels(GameObject from, GameObject to)
    {
        from.GetComponent<CanvasGroup>().DOFade(0, 0.5f).OnComplete(() =>
        {
            from.SetActive(false);
            to.SetActive(true);
            to.GetComponent<CanvasGroup>().alpha = 0;
            to.GetComponent<CanvasGroup>().DOFade(1, 0.5f);
        });
    }

    void OnReturnFromSetupPanelClicked()
    {
        var data = GameDataManager.Instance.CurrentPlayerData;
        if (!GameDataManager.PlayerDataValidator.HasEnoughPieces(data))
        {
            SEManager.Instance.PlayError();
            return;
        }

        SEManager.Instance.PlayButtonClick();
        FadeBetweenPanels(setupPanel, homePanel);
        pieceSelectPanel.SetActive(false);
        backgroundSelectPanel.SetActive(false);
    }

    void OpenOnlyThisPanel(GameObject panelToOpen)
    {
        SEManager.Instance.PlayButtonClick();

        pieceSelectPanel.SetActive(false);
        backgroundSelectPanel.SetActive(false);

        panelToOpen.SetActive(true);
    }

    public void TryExecuteGacha(int count)
    {
        var player = GameDataManager.Instance.CurrentPlayerData;
        int cost = gachaCost * count;

        if (player.coin < cost)
        {
            SEManager.Instance.PlayError();
            return;
        }

        SEManager.Instance.PlayError();

        player.coin -= cost;

        UpdateCoinUI();

        var results = GachaLogic.GachaResultGenerator(count);
        effectController.PlayEffect(results, count);
    }
}
