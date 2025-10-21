using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class PieceIcon : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private GameObject slotNumberImage;
    [SerializeField] private TextMeshProUGUI slotNumberText;

    public void Setup(PieceData data)
    {
        iconImage.sprite = data.pieceSprite;
    }

    public void SetSlotNumber(int number)
    {
        slotNumberText.text = "ピース" + number;
        slotNumberImage.SetActive(true);
    }

    public void ClearSlotNumber()
    {
        slotNumberText.text = "";
        slotNumberImage.SetActive(false);
    }
}
