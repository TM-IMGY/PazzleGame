using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [Header("設定")]
    [SerializeField] private PieceController piecePrefab;
    [SerializeField] private Transform pieceParent;
    [SerializeField] private List<Sprite> pieceSprites;
    [SerializeField] private float spawnY = 3.0f;
    [SerializeField] private float maxX = 2.2f;
    [SerializeField] private int point = 5;
    [SerializeField] private float rewardCoinRate = 0f;

    [Header("サイズ変更")]
    [SerializeField] private Vector3 baseScale = new Vector3(0.2f, 0.2f, 1f);
    [SerializeField] private float scaleStep = 0.1f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI textScore;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI textFinalScore;
    [SerializeField] private TextMeshProUGUI textCoin;
    [SerializeField] private Button retryBtn;
    [SerializeField] private Button homeReturnBtn;
    [SerializeField] private Image nextPieceImage;
    [SerializeField] private List<Image> pieceList;
    [SerializeField] private TextMeshProUGUI[] rankingTexts;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button pauseBtn;
    [SerializeField] private Button resumeBtn;
    [SerializeField] private Button settingsBtn;
    [SerializeField] private Button returnFromSettingsPanelBtn;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] private Button returnHomeBtn;
    [SerializeField] private GameObject bgObj;

    private PieceController currentPiece;
    private int nextPieceRank;
    private bool isGameOver = false;
    private int score;
    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var data = GameDataManager.Instance.CurrentPlayerData;

        // 使用ピース
        pieceSprites.Clear();
        foreach (int id in data.selectedPieceIDs)
        {
            var piece = PieceLibrary.Instance.Get(id);
            if (piece != null)
            {
                pieceSprites.Add(piece.pieceSprite);
            }
        }

        // 使用背景
        var bg = BGLibrary.Instance.Get(data.selectedBackgroundID);
        if (bg != null)
        {
            SpriteRenderer renderer = bgObj.GetComponent<SpriteRenderer>();
            renderer.sprite = bg.backgroundSprite;
        }

        isGameOver = false;
        isPaused = false;
        score = 0;
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);

        // 最初のピース生成
        nextPieceRank = GetRandomRank();
        StartCoroutine(SpawnCurrentPiece());

        // 表示の更新
        UpdateScoreUI();
        UpdateNextPieceUI();
        ShowPieceList();
        SetBtn();
        AdManager.Instance.ShowInterstitial();
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver) return;

#if UNITY_STANDALONE || UNITY_EDITOR
        HandleMouseInput();
#elif UNITY_ANDROID
    HandleTouchInput();
#endif
    }

    int GetRandomRank()
    {
        return Random.Range(0, pieceSprites.Count / 2);
    }

    IEnumerator SpawnCurrentPiece()
    {
        yield return new WaitForSeconds(1f);

        if (isGameOver) yield break;

        // 新しいピースを生成して、落ちないようにする
        currentPiece = Instantiate(piecePrefab, new Vector2(0, spawnY), Quaternion.identity, pieceParent);
        currentPiece.GetComponent<Rigidbody2D>().gravityScale = 0;

        // 画像設定
        SpriteRenderer sr = currentPiece.GetComponent<SpriteRenderer>();
        sr.sprite = pieceSprites[nextPieceRank];

        // スケール設定
        float scaleOffset = scaleStep * nextPieceRank;
        currentPiece.transform.localScale = baseScale + new Vector3(scaleOffset, scaleOffset, 0f);

        // ピース初期化
        var controller = currentPiece.GetComponent<PieceController>();
        controller.Init(this, nextPieceRank);

        // 次のピースを決定
        nextPieceRank = GetRandomRank();
        UpdateNextPieceUI();
    }

    void HandleMouseInput()
    {
        if (currentPiece == null) return;

        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
        currentPiece.transform.position = new Vector2(pos.x, spawnY);

        if (Input.GetMouseButtonUp(0))
        {
            SEManager.Instance.PlayDrop();
            currentPiece.GetComponent<Rigidbody2D>().gravityScale = 1;
            currentPiece = null;
            StartCoroutine(SpawnCurrentPiece());
        }
    }

    void HandleTouchInput()
    {
        if (currentPiece == null) return;

        // タッチが1本以上あるかチェック
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0); // 1本目の指

            // タッチ位置をワールド座標に変換
            Vector2 pos = Camera.main.ScreenToWorldPoint(touch.position);
            pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
            currentPiece.transform.position = new Vector2(pos.x, spawnY);

            // 指を離したとき
            if (touch.phase == TouchPhase.Ended)
            {
                SEManager.Instance.PlayDrop();
                currentPiece.GetComponent<Rigidbody2D>().gravityScale = 1;
                currentPiece = null;
                StartCoroutine(SpawnCurrentPiece());
            }
        }
    }

    public void MergePiece(PieceController a, PieceController b, int rank)
    {
        if (isGameOver) return;

        // ゲームオーバー処理
        if (currentPiece == a || currentPiece == b)
        {
            isGameOver = true;
            SaveScoreToRanking(score);
            ShowResultUI();

            return;
        }

        if (a.isMerge || b.isMerge) return;
        if (a.rank != b.rank) return;

        SEManager.Instance.PlayMerge();

        if (rank + 1 < pieceSprites.Count)
        {
            Vector3 mergePos = (a.transform.position + b.transform.position) / 2f;
            PieceController newPiece = Instantiate(piecePrefab, mergePos, Quaternion.identity, pieceParent);

            // マージしたピースの画像設定
            SpriteRenderer sr = newPiece.GetComponent<SpriteRenderer>();
            sr.sprite = pieceSprites[rank + 1];

            // マージしたピースのスケール設定
            float scaleOffset = scaleStep * (rank + 1);
            newPiece.transform.localScale = baseScale + new Vector3(scaleOffset, scaleOffset, 0f);

            // マージしたピースの初期化
            newPiece.GetComponent<PieceController>().Init(this, rank + 1);

            score += (rank + 1) * point;
        }
        else
        {
            score += 1000;
        }

        a.isMerge = true;
        b.isMerge = true;

        Destroy(a.gameObject);
        Destroy(b.gameObject);

        UpdateScoreUI();
    }

    // ボタンに処理を追加
    void SetBtn()
    {
        retryBtn.onClick.RemoveAllListeners();
        homeReturnBtn.onClick.RemoveAllListeners();

        // リトライボタンの処理追加
        retryBtn.onClick.AddListener(() =>
        {
            SEManager.Instance.PlayButtonClick();
            isGameOver = false;
            score = 0;
            UpdateScoreUI();

            // ゲームオーバーパネルを閉じる
            if (resultPanel != null)
            {
                resultPanel.SetActive(false);
            }

            // 既存のピースをすべて削除
            foreach (Transform child in pieceParent)
            {
                Destroy(child.gameObject);
            }

            // ピースを再生成
            nextPieceRank = GetRandomRank();
        });

        // ホームリターンボタンの処理追加
        homeReturnBtn.onClick.AddListener(() =>
        {
            SEManager.Instance.PlayButtonClick();
            SceneManager.LoadScene("HomeScene");
        });

        // ゲームを停止して、ポーズパネルを表示する処理
        pauseBtn.onClick.AddListener(() =>
        {
            SEManager.Instance.PlayButtonClick();
            isPaused = true;
            Time.timeScale = 0f;
            pausePanel.SetActive(true);
        });

        // ゲームを再開し、ポーズパネルを非表示にする処理
        resumeBtn.onClick.AddListener(() =>
        {
            SEManager.Instance.PlayButtonClick();
            isPaused = false;
            Time.timeScale = 1f;
            pausePanel.SetActive(false);
        });

        // ホームシーンに戻る処理
        returnHomeBtn.onClick.AddListener(() =>
        {
            SEManager.Instance.PlayButtonClick();
            Time.timeScale = 1f;
            SceneManager.LoadScene("HomeScene");
        });

        settingsBtn.onClick.AddListener(() =>
        {
            SEManager.Instance.PlayButtonClick();
            settingsPanel.SetActive(true);
            pausePanel.SetActive(false);
        });

        returnFromSettingsPanelBtn.onClick.AddListener(() =>
        {
            SEManager.Instance.PlayButtonClick();
            pausePanel.SetActive(true);
            settingsPanel.SetActive(false);
        });
    }

    void ShowResultUI()
    {
        int earnedCoin = Mathf.FloorToInt(score * rewardCoinRate);

        resultPanel.SetActive(true);
        textFinalScore.text = score.ToString();
        textCoin.text = earnedCoin.ToString();

        var ranking = GameDataManager.Instance.CurrentPlayerData.scoreRanking;
        for (int i = 0; i < rankingTexts.Length; i++)
        {
            rankingTexts[i].text = $"{ranking[i]}";
        }

        GameDataManager.Instance.CurrentPlayerData.coin += earnedCoin;
        GameDataManager.Instance.Save();
    }

    void SaveScoreToRanking(int score)
    {
        var ranking = GameDataManager.Instance.CurrentPlayerData.scoreRanking;

        ranking.Add(score);
        // 降順に並び替え
        ranking.Sort((a, b) => b.CompareTo(a));
        if (ranking.Count > 5)
        {
            // 上位5件に制限
            ranking.RemoveAt(ranking.Count - 1);
        }

        GameDataManager.Instance.Save();
    }

    // スコア更新
    void UpdateScoreUI()
    {
        if (textScore != null)
        {
            textScore.text = score.ToString();
        }
    }

    // 次のピースの画像更新
    void UpdateNextPieceUI()
    {
        if (nextPieceImage != null && pieceSprites.Count > 0)
        {
            nextPieceImage.sprite = pieceSprites[nextPieceRank];
        }
    }

    // ピースリストの更新
    void ShowPieceList()
    {
        if (pieceSprites.Count != pieceList.Count) return;

        for (int i = 0; i < pieceSprites.Count; i++)
        {
            pieceList[i].sprite = pieceSprites[i];
        }
    }
}
