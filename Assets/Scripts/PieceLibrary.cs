using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;

[CreateAssetMenu(fileName = "PieceLibrary", menuName = "ScriptableObjects/PieceLibrary")]

public class PieceLibrary : ScriptableObject
{
    public List<PieceData> datas;

    static PieceLibrary instance;

    public static PieceLibrary Instance
    {
        get
        {
            if (!instance)
                instance = Resources.Load<PieceLibrary>(nameof(PieceLibrary));
            return instance;
        }
    }

    public PieceData Get(int id)
    {
        return (PieceData)datas.Find(item => item.Id == id).GetCopy();
    }

    public List<PieceData> GetAll()
    {
        return datas;
    }
}

[System.Serializable]

public class PieceData
{
    public string Title;
    public int Id;
    public Sprite pieceSprite;

    public PieceData GetCopy()
    {
        return (PieceData)this.MemberwiseClone();
    }
}
