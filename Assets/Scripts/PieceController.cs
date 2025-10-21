using System.Collections.Generic;
using UnityEngine;

public class PieceController : MonoBehaviour
{
    private GameSceneManager sceneManager;
    public int rank;
    public bool isMerge;

    // 初期化
    public void Init(GameSceneManager mgr, int i)
    {
        sceneManager = mgr;
        rank = i;
        isMerge = false;
    }

    // このピースが、他のオブジェクトとぶつかったら呼ばれる処理
    private void OnCollisionEnter2D(Collision2D collision)
    {
        PieceController other = collision.gameObject.GetComponent<PieceController>();
        if (!other) return;

        sceneManager.MergePiece(this, other, rank);
    }
}
