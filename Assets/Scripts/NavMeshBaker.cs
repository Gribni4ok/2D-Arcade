using FoxAndChiks.Game;
using NavMeshPlus.Components;
using System.Collections;
using UnityEngine;

public class MavMeshBaker : MonoBehaviour
{
    [SerializeField]
    private NavMeshSurface navMeshSurface;
    [SerializeField]
    private GameObject creatures;
    void Start()
    {
        if(navMeshSurface != null)
            StartCoroutine(BakeNavMesh());
    }

    IEnumerator BakeNavMesh()
    {
        Physics2D.SyncTransforms();
        navMeshSurface.BuildNavMesh();
        creatures.SetActive(true);
        yield return new WaitForSeconds(0.02f);
        GameStateManager.Instance.SetGameState(GameState.Init);
    }
}
