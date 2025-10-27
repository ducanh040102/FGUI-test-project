using UnityEngine;
using FairyGUI;

public class UIEventComposeLogic : MonoBehaviour
{
    private GComponent ui;

    public void Init(GComponent component)
    {
        ui = component;
        Debug.Log("UIEventComposeLogic initialized");
    }
}