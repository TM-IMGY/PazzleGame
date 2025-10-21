using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[CreateAssetMenu(fileName = "BGLibrary", menuName = "ScriptableObjects/BackgroundLibrary")]

public class BGLibrary : ScriptableObject
{
    public List<BackgroundData> datas;

    static BGLibrary instance;

    public static BGLibrary Instance
    {
        get
        {
            if (!instance)
                instance = Resources.Load<BGLibrary>(nameof(BGLibrary));
            return instance;
        }
    }

    public BackgroundData Get(int id)
    {
        return (BackgroundData)datas.Find(item => item.Id == id).GetCopy();
    }

    public List<BackgroundData> GetAll()
    {
        return datas;
    }
}

[System.Serializable]

public class BackgroundData
{
    public string Title;
    public int Id;
    public Sprite backgroundSprite;

    public BackgroundData GetCopy()
    {
        return (BackgroundData)this.MemberwiseClone();
    }
}
