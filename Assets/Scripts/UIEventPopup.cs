// ...existing code...
using System;
using System.Collections.Generic;
using UnityEngine;
using FairyGUI;

public class UIEventPopup : MonoBehaviour
{
    GComponent _mainView;
    GGroup _btnGroup;
    GComponent _currentView;
    const string PACKAGE_PATH = "FGUI/UIEventPopup_fui"; // Resources path (without .bytes)
    const string PACKAGE_NAME = "UIEventPopup"; // change if your package name is different

    // Map button child name -> component resource name inside the package
    Dictionary<string, string> _map = new Dictionary<string, string>()
    {
        { "btn0", "UICompose" },
        { "btn1", "UISeaShell" },
        { "btn2", "UIFlowerTower" },
        { "btn3", "UIDailyRechage" },
        { "btn4", "CompE" }
    };

    void Start()
    {

        UIPackage.AddPackage(PACKAGE_PATH);

        // Register your custom component classes so UIPackage.CreateObject returns typed instances.
        // Make sure the string names match the "component name" in the FGUI package.
        UIObjectFactory.SetPackageItemExtension($"ui://{PACKAGE_NAME}/mailItem", typeof(CompA));
        UIObjectFactory.SetPackageItemExtension($"ui://{PACKAGE_NAME}/mailItem", typeof(CompB));
        UIObjectFactory.SetPackageItemExtension($"ui://{PACKAGE_NAME}/mailItem", typeof(CompC));
        UIObjectFactory.SetPackageItemExtension($"ui://{PACKAGE_NAME}/mailItem", typeof(CompD));
        UIObjectFactory.SetPackageItemExtension($"ui://{PACKAGE_NAME}/mailItem", typeof(CompE));

        _mainView = UIPackage.CreateObject(PACKAGE_NAME, "Main").asCom;
        if (_mainView == null)
        {
            Debug.LogError("Cannot create main view. Check component name 'Main' in package.");
            return;
        }

        GRoot.inst.AddChild(_mainView);

        _btnGroup = _mainView.GetChild("g0")?.asGroup;

        foreach (var kv in _map)
        {
            var btn = _mainView.GetChild(kv.Key);
            if (btn != null)
            {
                string compName = kv.Value; // capture for closure
                btn.onClick.Add(() => { ShowComponent(compName); });
            }
            else
                Debug.LogWarning("Button not found in main view: " + kv.Key);
        }
    }

    void ShowComponent(string compResName)
    {
        if (_btnGroup != null) _btnGroup.visible = false;

        // create typed popup (BasePopup subclass)
        var compObj = UIPackage.CreateObject(PACKAGE_NAME, compResName).asCom;
        var popup = compObj as BasePopup;
        if (popup == null)
        {
            // fallback: play transition without custom class
            _currentView = compObj;
            _currentView.x = (GRoot.inst.width - _currentView.width) / 2;
            _currentView.y = (GRoot.inst.height - _currentView.height) / 2;
            GRoot.inst.AddChild(_currentView);

            var t = _currentView.GetTransition("t0");
            if (t != null)
            {
                t.Play(() => { if (_btnGroup != null) _btnGroup.visible = true; GRoot.inst.RemoveChild(_currentView); _currentView = null; });
            }
            else
            {
                if (_btnGroup != null) _btnGroup.visible = true;
            }

            return;
        }

        // let the typed popup manage its own show/transition
        popup.x = (GRoot.inst.width - popup.width) / 2;
        popup.y = (GRoot.inst.height - popup.height) / 2;
        popup.ShowPopup(() =>
        {
            if (_btnGroup != null) _btnGroup.visible = true;
        });
    }

    void OnDestroy()
    {
        // optional cleanup
        // UIPackage.RemovePackage(PACKAGE_NAME);
    }
}
// ...existing code...