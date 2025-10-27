using UnityEngine;
using FairyGUI;

public class CompA : BasePopup
{
    GButton _close;

    public override void ConstructFromXML(FairyGUI.Utils.XML xml)
    {
        base.ConstructFromXML(xml);
        // example: wire an internal close button named "btnClose"
        _close = this.GetChild("btnClose")?.asButton;
        if (_close != null)
            _close.onClick.Add(() => { CloseNow(); });

        Debug.Log("CompA Constructed");
    }

    void CloseNow()
    {
        // stop transition and remove immediately
        var t = GetTransition("t0");
        if (t != null) t.Stop();
        if (this.parent != null) GRoot.inst.RemoveChild(this);
    }
}