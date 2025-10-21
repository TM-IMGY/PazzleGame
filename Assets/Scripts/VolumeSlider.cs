using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider seSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float master = PlayerPrefs.GetFloat("Volume_Master", 1f);
        float bgm = PlayerPrefs.GetFloat("Volume_BGM", 1f);
        float se = PlayerPrefs.GetFloat("Volume_SE", 1f);

        // 初期化
        // スライダー位置変更
        masterSlider.value = master;
        bgmSlider.value = bgm;
        seSlider.value = se;

        // mixer値変更
        SettingsManager.Instance.SetVolume("Master", master);
        SettingsManager.Instance.SetVolume("BGM", bgm);
        SettingsManager.Instance.SetVolume("SE", se);

        // スライダーへの処理追加
        // 変更時にSettingsManagerへ通知
        masterSlider.onValueChanged.AddListener(v => SettingsManager.Instance.SetVolume("Master", v));
        bgmSlider.onValueChanged.AddListener(v => SettingsManager.Instance.SetVolume("BGM", v));
        seSlider.onValueChanged.AddListener(v => SettingsManager.Instance.SetVolume("SE", v));
    }
}
