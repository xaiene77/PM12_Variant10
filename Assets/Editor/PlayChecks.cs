using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System;
public static class PlayChecks
{
    public static void AfterImport()
    {
        double ready=EditorApplication.timeSinceStartup + 15;
        void WaitForEditor()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.timeSinceStartup < ready) return;
            EditorApplication.update-=WaitForEditor;
            Begin();
        }
        EditorApplication.update+=WaitForEditor;
    }
    [MenuItem("PM12/Проверить Main в Game View")]
    public static void Begin()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        Directory.CreateDirectory("Evidence");
        File.WriteAllText("Evidence/log.txt","Unity "+Application.unityVersion+" | "+DateTime.Now+" | Main\n");
        var win=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
        win.Show(); win.Focus();
        SessionState.SetBool("PM12.Run",true);
        EditorApplication.EnterPlaymode();
    }
    [InitializeOnLoadMethod]
    static void Listen()
    {
        EditorApplication.playModeStateChanged+=state=>{
            if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("PM12.Run",false))return;
            SessionState.SetBool("PM12.Run",false);
            EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
            new GameObject("PM12 validation").AddComponent<GameViewRunner>();
        };
    }
}

