using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class GachaLogic : MonoBehaviour
{
    public static List<GachaResult> GachaResultGenerator(int count)
    {
        var data = GameDataManager.Instance.CurrentPlayerData;

        // 未所持のピ＝スIDだけリスト化
        var availablePieces = PieceLibrary.Instance.GetAll()
            .Where(p => !data.ownedPieces.Any(x => x.id == p.Id))
            .Select(p => p.Id)
            .ToList();

        // 未所持の背景IDだけリスト化
        var availableBackgrounds = BGLibrary.Instance.GetAll()
            .Where(b => !data.ownedBackground.Any(x => x.id == b.Id))
            .Select(b => b.Id)
            .ToList();

        List<GachaResult> results = new();

        // 抽選処理
        for (int i = 0; i < count; i++)
        {
            float roll = Random.Range(0f, 100f);
            float cursor = 0f;

            // ピースの抽選、全て持っている場合は0%
            cursor += availablePieces.Count > 0 ? 20f : 0f;
            if (roll < cursor)
            {
                int id = availablePieces[Random.Range(0, availablePieces.Count)];
                availablePieces.Remove(id);
                results.Add(new GachaResult { type = GachaResult.ItemType.Piece, id = id });
                data.ownedPieces.Add(new GameDataManager.PieceInstanceData { id = id });
                continue;
            }

            // 背景の抽選、全て持っている場合は0%
            cursor += availableBackgrounds.Count > 0 ? 10f : 0f;
            if (roll < cursor)
            {
                int id = availableBackgrounds[Random.Range(0, availableBackgrounds.Count)];
                availableBackgrounds.Remove(id);
                results.Add(new GachaResult { type = GachaResult.ItemType.Background, id = id });
                data.ownedBackground.Add(new GameDataManager.BackgroundInstanceData { id = id });
                continue;
            }

            // 残りはコイン
            int amount = Random.Range(50, 250);
            results.Add(new GachaResult { type = GachaResult.ItemType.Coin, amount = amount });
            data.coin += amount;
        }

        GameDataManager.Instance.Save();
        return results;
    }
}

public class GachaResult
{
    public enum ItemType { Piece, Background, Coin }
    public ItemType type;
    public int id;
    public int amount;
    public Sprite iconSprite;

    public static Sprite GetIconSprite(GachaResult result, Sprite coinSprite)
    {
        switch (result.type)
        {
            case ItemType.Piece:
                return PieceLibrary.Instance.Get(result.id).pieceSprite;

            case ItemType.Background:
                return BGLibrary.Instance.Get(result.id).backgroundSprite;

            case ItemType.Coin:
                return coinSprite;

            default:
                return null;
        }
    }
}
