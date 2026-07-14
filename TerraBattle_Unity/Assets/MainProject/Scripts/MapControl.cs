using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System;



public class MapControl : MonoBehaviour
{
    public string accessToken;
    public double centerLongitude = 151;
    public double centerLatitude = -33;

    public enum style { Light, Dark, Streets, Outdoors, Satellite, SatelliteStreets};
    public style mapStyle = style.Streets;

    public enum resolution{ low=1, high=2};
    public resolution mapResolution = resolution.low;

    private double[] boundingBox;
    private string[] styleStr = new string[] { "light-v10", "dark-v10", "streets-v11", "outdoors-v11", "satellite-v9", "satellite-streets-v11" };
    private string url = "";
    private bool updateMap =true;
    private bool ResetMap = false;
    private Material mapMaterial;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
