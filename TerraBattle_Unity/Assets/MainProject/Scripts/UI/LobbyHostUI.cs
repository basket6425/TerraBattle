using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyHostUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField lobbyNameInputField;
    [SerializeField] private Button hostPrivateButton;
    [SerializeField] private Button hostPublicButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button chooseMapButton;
    [SerializeField] private TextMeshProUGUI coordinateText;

    [SerializeField] private ChooseAMapAlert chooseAMapAlert;


    private void Awake()
    {
        hostPrivateButton.onClick.AddListener(() =>
        {
            if (PlayerPrefs.HasKey("CoordonneesChoisies") && PlayerPrefs.GetInt("CoordonneesChoisies") == 1)
            {
                GameLobby.Instance.CreateLobby(lobbyNameInputField.text, true);
            }
            else
            {
                chooseAMapAlert.Show();
            }
        });

        hostPublicButton.onClick.AddListener(() =>
        {
            if (PlayerPrefs.HasKey("CoordonneesChoisies") && PlayerPrefs.GetInt("CoordonneesChoisies") == 1)
            {
                GameLobby.Instance.CreateLobby(lobbyNameInputField.text, false);
            }
            else
            {
                chooseAMapAlert.Show();
            }
        });

        closeButton.onClick.AddListener(() =>
        {
            Hide();

        });
        chooseMapButton.onClick.AddListener(() =>
        {
            PlayerPrefs.DeleteKey("CoordonneesChoisies");
            PlayerPrefs.DeleteKey("Latitude");
            PlayerPrefs.DeleteKey("Longitude");
            Loader.Load(Loader.Scene.MapChoiceScene);
        });
    }

    private void Start()
    {
        // Vérifiez si les coordonnées ont été choisies
        if (PlayerPrefs.HasKey("CoordonneesChoisies") && PlayerPrefs.GetInt("CoordonneesChoisies") == 1)
        {
            // Affichez le LobbyHostUI
            Show();
            // Et les coordonées sont affichées
            coordinateText.text = "Latitude = " + PlayerPrefs.GetFloat("Latitude") + ", Longitude = " + PlayerPrefs.GetFloat("Longitude");
        }
        else
        {
            // Les coordonnées n'ont pas été choisies, le LobbyHostUI reste caché
            Hide();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }


}
