using System;
using UnityEngine;
using FairyGUI;

public class BasePopup : GComponent
{
    // Called by UIObjectFactory when the package item is created (after XML is parsed)
    public override void ConstructFromXML(FairyGUI.Utils.XML xml)
    {
        base.ConstructFromXML(xml);
        // common initialization if needed
    }

    // Show this popup on GRoot and play its "t0" transition if present.
    public virtual void ShowPopup(Action onComplete = null)
    {
        GRoot.inst.AddChild(this);
        var t = this.GetTransition("t0");
        if (t != null)
        {
            t.Play(() =>
            {
                onComplete?.Invoke();
                GRoot.inst.RemoveChild(this);
            });
        }
        else
        {
            // no transition: immediately call complete (you might want to remove manually)
            onComplete?.Invoke();
        }
    }
}