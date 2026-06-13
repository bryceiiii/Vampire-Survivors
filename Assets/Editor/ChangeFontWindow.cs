using UnityEngine;
using System.Collections;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public class ChangeFontWindow : EditorWindow
{
    [MenuItem("Tools/换字体")]
    public static void Open()
    {
        /*第一个参数窗口类型，决定窗口操作逻辑
         * 第二个参数确定是否为浮动窗口，选择false可有停靠效果
         * 第三个参数 显示窗口的标题
         * 第四个 目前不知道什么意思
         */
        EditorWindow.GetWindow(typeof(ChangeFontWindow), true);
    }

    public TMP_FontAsset toChange;
    static TMP_FontAsset toChangeFont;

    void OnGUI()
    {
        toChange = (TMP_FontAsset)EditorGUILayout.ObjectField("选择需要更换的字体", toChange, typeof(TMP_FontAsset), true, GUILayout.MinWidth(100));
        toChangeFont = toChange;
        if (GUILayout.Button("确认更换"))
        {
            Change();
        }
    }

    public static void Change()
    {
        if (toChangeFont == null)
        {
            Debug.LogWarning("请先选择一个 TextMeshPro 字体资产。");
            return;
        }

        Object[] tmpTexts = Selection.GetFiltered(typeof(TMP_Text), SelectionMode.Deep);
        foreach (Object text in tmpTexts)
        {
            if (text)
            {
                TMP_Text tempText = (TMP_Text)text;
                Undo.RecordObject(tempText, tempText.gameObject.name);
                tempText.font = toChangeFont;
                Debug.Log(text.name + ": " + tempText.text);
                EditorUtility.SetDirty(tempText);
            }
        }

        Object[] uiTexts = Selection.GetFiltered(typeof(Text), SelectionMode.Deep);
        foreach (Object text in uiTexts)
        {
            if (text)
            {
                Text tempText = (Text)text;
                Undo.RecordObject(tempText, tempText.gameObject.name);
                if (toChangeFont.sourceFontFile != null)
                {
                    tempText.font = toChangeFont.sourceFontFile;
                    Debug.Log(text.name + ": " + tempText.text);
                    EditorUtility.SetDirty(tempText);
                }
            }
        }
    }
}