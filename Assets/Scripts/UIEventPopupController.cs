using UnityEngine;
using FairyGUI;
using System.Collections.Generic;
using System.Xml;
using System;

public class UIEventPopupController : MonoBehaviour
{
    private GComponent mainView;
    private GList buttonList;
    private List<ButtonData> buttons = new List<ButtonData>();
    private GComponent currentContent;
    private string packageName = "UIEventPopup";

    void Start()
    {
        UIPackage.AddPackage("FGUI/UIEventPopup");
        mainView = UIPackage.CreateObject("UIEventPopup", "UIEventPopup").asCom;
        GRoot.inst.AddChild(mainView);

        buttonList = mainView.GetChild("list_buttons").asList;

        LoadButtonData();
        PopulateButtons();
    }

    private void LoadButtonData()
    {
        TextAsset xmlData = Resources.Load<TextAsset>("FGUI/Data/ButtonData");

        XmlDocument doc = new XmlDocument();
        doc.LoadXml(xmlData.text);

        XmlNodeList nodeList = doc.SelectNodes("//Button");
        foreach (XmlNode node in nodeList)
        {
            ButtonData data = new ButtonData();
            data.id = node.Attributes["id"]?.Value;
            data.text = node.Attributes["text"]?.Value;
            data.componentName = node.Attributes["componentName"]?.Value;
            data.scriptName = node.Attributes["scriptName"]?.Value;
            buttons.Add(data);
        }
    }

    private void PopulateButtons()
    {
        buttonList.RemoveChildrenToPool();

        foreach (var btnData in buttons)
        {
            GButton btn = buttonList.AddItemFromPool().asButton;
            btn.title = btnData.text;
            btn.onClick.Set(() =>
            {
                OnButtonClicked(btnData);
            });
        }
    }

    private void OnButtonClicked(ButtonData data)
    {
        GComponent contentRoot = mainView.GetChild("content_root").asCom;

        if (currentContent != null)
        {
            currentContent.Dispose();
            currentContent = null;
        }

        GComponent newContent = UIPackage.CreateObject(packageName, data.componentName).asCom;

        contentRoot.AddChild(newContent);
        currentContent = newContent;
        AttachLogic(data.scriptName, newContent);
    }

    private void AttachLogic(string scriptName, GComponent component)
    {
        Type logicType = Type.GetType(scriptName);

        var logicObj = gameObject.AddComponent(logicType) as MonoBehaviour;
        var initMethod = logicType.GetMethod("Init");
        if (initMethod != null)
            initMethod.Invoke(logicObj, new object[] { component });
    }

    private class ButtonData
    {
        public string id;
        public string text;
        public string componentName;
        public string scriptName;
    }
}
