using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Modified from:
// https://github.com/dbrizov/NaughtyAttributes/blob/master/Assets/NaughtyAttributes/Scripts/Editor/DecoratorDrawers/InfoBoxDecoratorDrawer.cs

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
public class HelpBoxAttribute : PropertyAttribute
{
    public enum HelpBoxType
    {
        Info,
        Warning,
        Error
    }

    public string Text { get; private set; }
    public HelpBoxType Type { get; private set; }

    public HelpBoxAttribute(string text, HelpBoxType type = HelpBoxType.Info)
    {
        Text = text;
        Type = type;
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(HelpBoxAttribute))]
public class InfoBoxDecoratorDrawer : DecoratorDrawer
{
    private float height;
    public override float GetHeight()
    {
        return height;
    }

    public override void OnGUI(Rect rect)
    {
        HelpBoxAttribute infoBoxAttribute = (HelpBoxAttribute)attribute;

        float indentLength = GetIndentLength(rect);
        Rect infoBoxRect = new Rect(
            rect.x + indentLength,
            rect.y,
            rect.width - indentLength,
            GetHelpBoxHeight());

        DrawInfoBox(infoBoxRect, infoBoxAttribute.Text, infoBoxAttribute.Type);
    }

    private float GetHelpBoxHeight()
    {
        HelpBoxAttribute infoBoxAttribute = (HelpBoxAttribute)attribute;
        float minHeight = EditorGUIUtility.singleLineHeight * 1.5f;
        float desiredHeight = GUI.skin.box.CalcHeight(new GUIContent(infoBoxAttribute.Text), EditorGUIUtility.currentViewWidth);
        height = Mathf.Max(minHeight, desiredHeight);

        return height;
    }

    private void DrawInfoBox(Rect rect, string infoText, HelpBoxAttribute.HelpBoxType infoBoxType)
    {
        MessageType messageType = MessageType.None;
        switch (infoBoxType)
        {
            case HelpBoxAttribute.HelpBoxType.Info:
                messageType = MessageType.Info;
                break;

            case HelpBoxAttribute.HelpBoxType.Warning:
                messageType = MessageType.Warning;
                break;

            case HelpBoxAttribute.HelpBoxType.Error:
                messageType = MessageType.Error;
                break;
        }

        EditorGUI.HelpBox(rect, infoText, messageType);
    }

    public static float GetIndentLength(Rect sourceRect)
    {
        Rect indentRect = EditorGUI.IndentedRect(sourceRect);
        float indentLength = indentRect.x - sourceRect.x;

        return indentLength;
    }
}
#endif
