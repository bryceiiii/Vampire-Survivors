// 把 pixelfx 导出的「哈气」雪碧图切成序列帧，生成 AnimationClip 与可直接拖进场景的 prefab。
// 菜单：Tools / 耄耋 / 导入哈气特效
//
// 只做三件事：配 TextureImporter、切网格、生成 clip + prefab。不碰任何已有场景或预制体。
// 重复执行安全（会覆盖自己生成的 .anim / .controller / .prefab）。

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class HissFxImporter
{
    const string SheetPath = "Assets/Art/Fx/Hiss/HissBreath.png";
    const string ClipDir = "Assets/Animations/Fx";
    const string ClipPath = ClipDir + "/HissBreath.anim";
    const string CtrlPath = ClipDir + "/HissBreath.controller";
    const string PrefabPath = "Assets/Prefabs/Effects/HissBreath.prefab";

    // 以下数值取自 HissBreath.json 的 meta.pixelfx，改图后同步改这里
    const int FrameW = 184;      // frameSize[0]
    const int FrameH = 104;      // frameSize[1]
    const int FrameCount = 36;   // frames
    const int Columns = 5;       // columns
    const int Fps = 30;          // fps
    const float PivotPxX = 12f;  // pivot[0]，左上原点
    const float PivotPxY = 50f;  // pivot[1]，左上原点
    const float Ppu = 32f;       // 与项目像素风基准一致
    const float PrefabScale = 0.5f; // 32 PPU 下，184px 宽约 2.9 世界单位

    [MenuItem("Tools/耄耋/导入哈气特效")]
    public static void Import()
    {
        var ti = AssetImporter.GetAtPath(SheetPath) as TextureImporter;
        if (ti == null)
        {
            Debug.LogError($"[哈气] 找不到贴图：{SheetPath}，先确认 PNG 已放进项目。");
            return;
        }

        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath);
        if (tex == null)
        {
            Debug.LogError($"[哈气] 贴图读不出来：{SheetPath}");
            return;
        }
        int sheetH = tex.height;

        // 1) 导入参数：像素风必须 Point + 不压缩，否则边缘会被糊掉
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.maxTextureSize = 2048;
        ti.spritePixelsPerUnit = Ppu;

        // 2) 按网格切图，pivot 换成 Unity 的左下原点
        var pivot = new Vector2(PivotPxX / FrameW, 1f - PivotPxY / FrameH);
        var metas = new SpriteMetaData[FrameCount];
        for (int i = 0; i < FrameCount; i++)
        {
            int col = i % Columns;
            int row = i / Columns;
            metas[i] = new SpriteMetaData
            {
                name = $"HissBreath_{i:00}",
                rect = new Rect(col * FrameW, sheetH - (row + 1) * FrameH, FrameW, FrameH),
                alignment = (int)SpriteAlignment.Custom,
                pivot = pivot,
            };
        }
        ti.spritesheet = metas;
        ti.SaveAndReimport();

        var frames = AssetDatabase.LoadAllAssetsAtPath(SheetPath)
            .OfType<Sprite>()
            .OrderBy(s => s.name)
            .ToArray();

        if (frames.Length != FrameCount)
        {
            Debug.LogError($"[哈气] 切出 {frames.Length} 帧，期望 {FrameCount} 帧。检查贴图尺寸是否被改过。");
            return;
        }

        EnsureFolder(ClipDir);

        // 3) 序列帧动画
        AssetDatabase.DeleteAsset(ClipPath);
        var clip = new AnimationClip { name = "HissBreath", frameRate = Fps, wrapMode = WrapMode.Loop };
        var binding = new EditorCurveBinding
        {
            path = string.Empty,
            type = typeof(SpriteRenderer),
            propertyName = "m_Sprite",
        };
        var keys = new ObjectReferenceKeyframe[FrameCount + 1];
        for (int i = 0; i < FrameCount; i++)
        {
            keys[i] = new ObjectReferenceKeyframe { time = i / (float)Fps, value = frames[i] };
        }
        // 末尾补一帧回绕，循环才不抖
        keys[FrameCount] = new ObjectReferenceKeyframe { time = FrameCount / (float)Fps, value = frames[0] };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, ClipPath);

        // 4) Animator：默认状态直接播这一条
        AssetDatabase.DeleteAsset(CtrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(CtrlPath);
        var state = ctrl.layers[0].stateMachine.AddState("HissBreath");
        state.motion = clip;
        ctrl.layers[0].stateMachine.defaultState = state;

        // 5) prefab：0 缩放占位，摆到猫嘴前面即可
        AssetDatabase.DeleteAsset(PrefabPath);
        var go = new GameObject("HissBreath");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = frames[0];
        sr.sortingOrder = 10;
        var anim = go.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        anim.applyRootMotion = false;
        go.transform.localScale = Vector3.one * PrefabScale;

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
        Object.DestroyImmediate(go);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = prefab;
        EditorGUIUtility.PingObject(prefab);
        Debug.Log($"[哈气] 完成：{FrameCount} 帧 / {Fps}fps / {FrameW}x{FrameH}，pivot=({pivot.x:F4}, {pivot.y:F4})，prefab 在 {PrefabPath}");
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        var parts = path.Split('/');
        var cur = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            var next = cur + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
            cur = next;
        }
    }
}
