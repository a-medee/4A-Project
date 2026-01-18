using UnityEngine;
using UnityEngine.XR; 
using System.Collections.Generic;

public class AutoDesactiverSimulateur : MonoBehaviour
{
    void Awake()
    {
        
        if (IsHeadsetPresent())
        {
            Debug.Log("Casque VR détecté.");
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("Aucun casque détecté.");
        }
    }

    bool IsHeadsetPresent()
    {
        // On cherche un appareil de type "HeadMounted"
        var inputDevices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HeadMounted, inputDevices);

        // Si la liste contient au moins un appareil, c'est qu'il y a un casque
        return inputDevices.Count > 0;
    }
}