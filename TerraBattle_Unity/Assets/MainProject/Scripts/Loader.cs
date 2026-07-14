using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

/*
 * <summary>
 * This class allows a smooth handling of scenes transition.
 * Contains all scene.
 * </summary>
*/
public static class Loader
{
    public enum Scene
    {
        MainMenuScene,
        LobbyScene,
        MapChoiceScene,
        WaitingRoomScene,
        GameScene,
    }

    private static Scene targetScene;

    public static void Load(Scene targetScene)
    {
        Loader.targetScene = targetScene;
        SceneManager.LoadScene(Loader.targetScene.ToString());
    }

    /*
     * <summary>
     * Makes sure that all connected clients load the same scene at the same time
     * </summary>
     */
    public static void LoadNetwork(Scene targetScene)
    {
        NetworkManager.Singleton.SceneManager.LoadScene(targetScene.ToString(), LoadSceneMode.Single);
    }
}
