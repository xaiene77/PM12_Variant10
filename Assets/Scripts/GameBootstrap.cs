using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (SceneManager.GetActiveScene().name == "Main" && !Object.FindAnyObjectByType<GameManager>())
            new GameObject("Robot Lab").AddComponent<GameManager>();
    }
}
