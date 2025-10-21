using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using DG.Tweening;
using System.Drawing;
using TMPro;

public class GachaEffectController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject gachaResultPanel;
    [SerializeField] GameObject returnBtn;
    [SerializeField] Button allRevealBtn;
    [SerializeField] Button retryBtn;
    [SerializeField] Image[] gachaPoints;
    [SerializeField] Image[] pointSingle;
    [SerializeField] Sprite coinSprite;
    [SerializeField] UIManager uimanager;

    [Header("SE")]
    [SerializeField] AudioClip itemPopSE;
    [SerializeField] AudioClip itemTapSE;

    [SerializeField] GameObject iconImagePrefab;

    private List<GachaResult> currentResults;
    private int retryCount;
    private HashSet<int> revealedIndices = new();

    public System.Action<int> onRetryRequested;

    public void PlayEffect(List<GachaResult> results, int count)
    {
        currentResults = results;
        retryCount = count;
        revealedIndices.Clear();

        gachaResultPanel.SetActive(false);
        allRevealBtn.gameObject.SetActive(false);
        retryBtn.gameObject.SetActive(false);
        returnBtn.SetActive(false);

        for (int i = 0; i < pointSingle.Length; i++)
        {
            pointSingle[i].gameObject.SetActive(false);
            foreach (Transform child in pointSingle[i].transform) Destroy(child.gameObject);
        }

        for (int i = 0; i < gachaPoints.Length; i++)
        {
            gachaPoints[i].gameObject.SetActive(false);
            foreach (Transform child in gachaPoints[i].transform) Destroy(child.gameObject);
        }

        StartCoroutine(PopBoxes());
    }

    IEnumerator PopBoxes()
    {
        // ガチャリザルトパネルをフェードイン
        gachaResultPanel.SetActive(true);
        CanvasGroup resultCanvasGroup = gachaResultPanel.GetComponent<CanvasGroup>();
        resultCanvasGroup.alpha = 0;
        resultCanvasGroup.DOFade(1f, 0.5f);
        yield return new WaitForSeconds(0.5f);

        Image[] targetPoints = currentResults.Count == 1 ? pointSingle : gachaPoints;

        for (int i = 0; i < currentResults.Count; i++)
        {
            var result = currentResults[i];
            var box = targetPoints[i];

            // bubbleImageを表示するが、一旦スケールを0にして見えなくする
            box.gameObject.SetActive(true);
            box.transform.localScale = Vector3.zero;

            // DOTweenを使ってポップ演出を行う
            SEManager.Instance.PlaySE(itemPopSE);
            box.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack);

            int index = i;
            box.GetComponent<Button>().onClick.RemoveAllListeners();
            box.GetComponent<Button>().onClick.AddListener(() =>
            {
                RevealItem(box.transform, currentResults[index]);
                revealedIndices.Add(index);
                CheckRevealCompletion();
            });

            yield return new WaitForSeconds(0.5f);
        }

        allRevealBtn.gameObject.SetActive(true);
        allRevealBtn.onClick.RemoveAllListeners();
        allRevealBtn.onClick.AddListener(RevealAllItems);
    }

    // タップされたboxのアイテムだけ表示
    void RevealItem(Transform parent, GachaResult result)
    {
        if (result.iconSprite == null) result.iconSprite = GachaResult.GetIconSprite(result, coinSprite);

        GameObject itemIcon = Instantiate(iconImagePrefab, parent);
        Transform imgChild = itemIcon.transform.GetChild(0);
        Image img = imgChild.GetComponent<Image>();
        img.sprite = result.iconSprite;
        RectTransform rect = img.GetComponent<RectTransform>();

        // 背景の場合、画像を縦長にする
        if (result.type == GachaResult.ItemType.Background)
        {
            rect.sizeDelta = new Vector2(130, 260);
        }
        // コインの場合、数量を表示する
        else if (result.type == GachaResult.ItemType.Coin)
        {
            GameObject textChild = itemIcon.transform.GetChild(1).gameObject;
            textChild.SetActive(true);
            TextMeshProUGUI text = textChild.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            text.text = result.amount.ToString();
        }

        itemIcon.transform.localPosition = Vector3.zero;
        itemIcon.transform.localScale = Vector3.zero;
        SEManager.Instance.PlaySE(itemTapSE);
        itemIcon.transform.DOScale(1.0f, 0.5f).SetEase(Ease.OutBack);
    }

    // 全てのアイテム表示
    void RevealAllItems()
    {
        Image[] targetPoints = currentResults.Count == 1 ? pointSingle : gachaPoints;

        for (int i = 0; i < currentResults.Count; i++)
        {
            RevealItem(targetPoints[i].transform, currentResults[i]);
            revealedIndices.Add(i);
        }

        SEManager.Instance.PlaySE(itemTapSE);
        allRevealBtn.gameObject.SetActive(false);
        retryBtn.gameObject.SetActive(true);
        returnBtn.SetActive(true);

        retryBtn.onClick.RemoveAllListeners();
        retryBtn.onClick.AddListener(() => onRetryRequested?.Invoke(retryCount));
        uimanager.UpdateCoinUI();
    }

    // どこまでのアイテムが表示されたか確認
    void CheckRevealCompletion()
    {
        if (revealedIndices.Count == currentResults.Count)
        {
            allRevealBtn.gameObject.SetActive(false);
            retryBtn.gameObject.SetActive(true);
            returnBtn.SetActive(true);
            uimanager.UpdateCoinUI();

            retryBtn.onClick.RemoveAllListeners();
            retryBtn.onClick.AddListener(() => onRetryRequested?.Invoke(retryCount));
        }
    }
}