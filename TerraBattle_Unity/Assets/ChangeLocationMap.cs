using Mapbox.Unity.Map;
using Mapbox.Utils;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using UnityEngine;

    /*
     * <summary>
     * This class synchronizes the coordinates for the spawn point of all clients
     * </summary>
     */
public class changeLocationMap : NetworkBehaviour
{
    [SerializeField]
    public GameObject citysimulator;

    void Start()
    {
        GameMultiplayer.Instance.SetMapCoordinates();

        float latitude = GameMultiplayer.Instance.latitude.Value;
        float longitude = GameMultiplayer.Instance.longitude.Value;

        citysimulator.GetComponent<AbstractMap>().SetCenterLatitudeLongitude(new Vector2d(latitude,longitude));
        citysimulator.SetActive(true);
    }
}

