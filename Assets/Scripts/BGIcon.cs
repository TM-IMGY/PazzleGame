using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class BGIcon : MonoBehaviour
{
    [SerializeField] private Image previewImage;
    [SerializeField] private GameObject selectedText;

    public void Setup(BackgroundData data, bool isSelected)
    {
        previewImage.sprite = data.backgroundSprite;
        selectedText.SetActive(isSelected);
    }
}
