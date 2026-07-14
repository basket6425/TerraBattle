using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;

    [SerializeField] private CreditsUI creditsUI;

    private void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            // Effacer la clé "CoordonneesChoisies" de PlayerPrefs
            PlayerPrefs.DeleteKey("CoordonneesChoisies");
            Loader.Load(Loader.Scene.LobbyScene); 
        });

        creditsButton.onClick.AddListener(() => {
            creditsUI.Show();
        });

        quitButton.onClick.AddListener(() => { 
            Application.Quit(); 
        });

    }


}
