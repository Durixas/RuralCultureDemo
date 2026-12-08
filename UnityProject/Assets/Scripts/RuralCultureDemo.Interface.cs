using System.Collections.Generic;
using UnityEngine;

public sealed partial class RuralCultureDemo
{
    private static readonly Color Ink = new Color32(31, 49, 45, 255);
    private static readonly Color Deep = new Color32(34, 66, 58, 255);
    private static readonly Color DeepHover = new Color32(49, 86, 75, 255);
    private static readonly Color Cream = new Color32(251, 247, 231, 255);
    private static readonly Color Paper = new Color32(244, 238, 214, 255);
    private static readonly Color Warm = new Color32(228, 215, 176, 255);
    private static readonly Color Muted = new Color32(78, 95, 84, 255);
    private static readonly Color Line = new Color32(192, 184, 151, 255);
    private static readonly Color White = new Color32(255, 253, 245, 255);
    private static readonly Color Shade = new Color32(15, 37, 30, 88);
    private const int SiteColumns = 2;
    private const float FirstSiteRow = 88f;
    private const float SiteRowStride = 58f;
    private const float SiteColumnGap = 10f;
    private static int SiteRows => (Landmarks.Length + SiteColumns - 1) / SiteColumns;

    private readonly Dictionary<Color, Texture2D> backgroundTextures = new Dictionary<Color, Texture2D>();
    private readonly Dictionary<(int, Color, TextAnchor, bool, bool, bool), GUIStyle> labels =
        new Dictionary<(int, Color, TextAnchor, bool, bool, bool), GUIStyle>();
    private readonly Dictionary<(int, Color, Color, Color, TextAnchor), GUIStyle> buttons =
        new Dictionary<(int, Color, Color, Color, TextAnchor), GUIStyle>();

    private Font chineseFont;
    private Font brushFont;
    private float UxScale => Mathf.Clamp(Mathf.Min(Screen.width / 1440f, Screen.height / 900f), 0.25f, 1.5f);
    private float CanvasWidth => Screen.width / UxScale;
    private float CanvasHeight => Screen.height / UxScale;

    private void LoadPresentationFonts()
    {
        brushFont = Resources.Load<Font>("RuralTypography/MaShanZheng-Regular");
        chineseFont = Resources.Load<Font>("RuralTypography/LXGWWenKaiGBLite-Regular");
    }

    private void OnGUI()
    {
        if (sceneCamera == null)
            return;

        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(UxScale, UxScale, 1f));
        switch (currentView)
        {
            case View.Map:
                DrawMap();
                break;
            case View.Walk:
                DrawWalk(true);
                break;
            case View.Detail:
                DrawWalk(false);
                DrawDetail();
                break;
        }
        GUI.matrix = previousMatrix;
    }

    private Rect MapPanel()
    {
        float width = Mathf.Clamp(CanvasWidth * .30f, 382f, 450f);
        float height = FirstSiteRow + SiteRows * SiteRowStride + 165f;
        return new Rect(CanvasWidth - width - 30f, Mathf.Max(98f, (CanvasHeight - height) / 2f), width, height);
    }

    private bool CanOperateMap(Vector2 mouse)
    {
        Vector2 guiMouse = new Vector2(mouse.x, Screen.height - mouse.y) / UxScale;
        return guiMouse.y > 86 && guiMouse.y < CanvasHeight - 65 && !MapPanel().Contains(guiMouse);
    }

    private static Rect SiteCard(Rect panel, int index)
    {
        float innerWidth = panel.width - 44f;
        float columnWidth = (innerWidth - SiteColumnGap * (SiteColumns - 1)) / SiteColumns;
        float x = panel.x + 22f + (index % SiteColumns) * (columnWidth + SiteColumnGap);
        float y = panel.y + FirstSiteRow + SiteRowStride * (index / SiteColumns);
        return new Rect(x, y, columnWidth, 50f);
    }

    private bool MapSiteCardsFit()
    {
        Rect panel = MapPanel();
        if (panel.xMin < 0f || panel.yMax > CanvasHeight - 65f)
            return false;
        for (int i = 0; i < Landmarks.Length; i++)
        {
            Rect card = SiteCard(panel, i);
            if (card.xMin < panel.xMin || card.xMax > panel.xMax || card.yMax > panel.yMax - 165f)
                return false;
        }
        return true;
    }

    private void DrawMap()
    {
        float w = CanvasWidth;
        float h = CanvasHeight;
        Solid(new Rect(0, 0, w, 84), Cream);
        Solid(new Rect(0, 84, w, 1), Line);
        Solid(new Rect(30, 21, 3, 41), Deep);
        Label(new Rect(45, 12, 340, 34), "溪桥古镇", 30, Ink, display: true);
        Label(new Rect(46, 47, 400, 20), "乡村文化数字展  /  三维沙盘", 13, Muted);
        Label(new Rect(w - 310, 21, 280, 40), "参观进度  " + VisitedCount() + " / " + Landmarks.Length,
            15, Deep, TextAnchor.MiddleRight, true);

        DrawMapPins();
        DrawMapPlayerLabel();
        DrawMapPanel();
        Solid(new Rect(0, h - 63, w, 63), Cream);
        Solid(new Rect(0, h - 63, w, 1), Line);
        string mapControls = $"右键拖动沙盘    ·    滚轮缩放    ·    1–{Landmarks.Length} 选择地标    ·    Enter 进入    ·    B 配乐";
        if (hasWalkPosition)
            mapControls += "    ·    M 继续漫游";
        Label(new Rect(30, h - 62, w - 210, 62), mapControls, 14, Muted);
        if (Button(new Rect(w - 144, h - 50, 114, 36), "重置视角", 14, Paper, Warm, Deep))
            ResetMapFraming();

        Rect compass = new Rect(26, h - 128, 42, 42);
        Solid(compass, Cream);
        Vector3 cameraNorth = sceneCamera.transform.InverseTransformDirection(Vector3.forward);
        float northAngle = Mathf.Atan2(cameraNorth.x, cameraNorth.y) * Mathf.Rad2Deg;
        Matrix4x4 beforeCompass = GUI.matrix;
        Vector3 pivot = compass.center;
        GUI.matrix = beforeCompass * Matrix4x4.TRS(pivot, Quaternion.Euler(0f, 0f, northAngle), Vector3.one)
            * Matrix4x4.Translate(-pivot);
        Label(compass, "↑", 25, Deep, TextAnchor.MiddleCenter, true);
        GUI.matrix = beforeCompass;
        Label(new Rect(27, h - 83, 40, 17), "北", 11, Ink, TextAnchor.MiddleCenter, true);
    }

    private void DrawMapPins()
    {
        Rect panel = MapPanel();
        for (int i = 0; i < Landmarks.Length; ++i)
        {
            Vector3 projected = sceneCamera.WorldToScreenPoint(Landmarks[i].Focal);
            if (projected.z <= 0f)
                continue;

            float x = projected.x / UxScale;
            float y = (Screen.height - projected.y) / UxScale;
            Rect pin = new Rect(x - 42, y - 47, 84, 37);
            if (pin.xMin < 12 || pin.xMax > CanvasWidth - 12 || pin.yMin < 89 ||
                pin.yMax > CanvasHeight - 69 || pin.Overlaps(panel))
                continue;

            Solid(new Rect(x - 1, pin.yMax, 2, 10), i == selection ? Deep : Cream);
            if (Button(pin, Landmarks[i].Name, 14, i == selection ? Deep : Cream,
                i == selection ? DeepHover : Warm, i == selection ? White : Deep))
                SelectLandmark(i, false);
        }
    }

    private void DrawMapPlayerLabel()
    {
        if (mapPlayerMarker == null || !mapPlayerMarker.enabled || !TryGetVisibleMapPlayer(out Vector2 marker))
            return;

        var caption = new Rect(marker.x - 31f, marker.y + 22f, 62f, 21f);
        Solid(caption, Cream);
        Label(caption, "当前位置", 12, Ink, TextAnchor.MiddleCenter, true);
    }

    private void DrawMapPanel()
    {
        Rect p = MapPanel();
        Solid(new Rect(p.x + 3, p.y + 5, p.width, p.height), Shade);
        Solid(p, Cream);
        Solid(new Rect(p.x, p.y, 3, p.height), Deep);
        float x = p.x + 22;
        float inner = p.width - 44;
        Label(new Rect(x, p.y + 15, inner, 40), "参观导览", 27, Ink, display: true);
        Label(new Rect(x, p.y + 54, inner, 25), "选择一处地标，进入村落实景", 13, Muted);
        for (int i = 0; i < Landmarks.Length; ++i)
        {
            Landmark site = Landmarks[i];
            Rect row = SiteCard(p, i);
            bool active = i == selection;
            if (Button(row, "", 15, active ? Deep : Paper, active ? DeepHover : Warm, active ? White : Ink))
                SelectLandmark(i, true);
            Rect symbol = new Rect(row.x + 7, row.y + 9, 31, 31);
            Solid(symbol, active ? DeepHover : Warm);
            Label(symbol, site.Symbol, 18,
                active ? White : Deep, TextAnchor.MiddleCenter, display: true);
            Label(new Rect(row.x + 46, row.y + 4, row.width - 77, 23), site.Name, 16,
                active ? White : Ink, TextAnchor.MiddleLeft, true);
            Label(new Rect(row.x + 46, row.y + 26, row.width - 77, 19), site.Category, 12,
                active ? Paper : Muted);
            Label(new Rect(row.xMax - 32, row.y + 10, 25, 31), visited[i] ? "已访" : (i + 1).ToString(), 11,
                active ? Paper : Deep, TextAnchor.MiddleRight);
        }

        float summary = p.y + FirstSiteRow + SiteRows * SiteRowStride + 9f;
        Label(new Rect(x, summary, inner, 23), Landmarks[selection].Name + " · " + Landmarks[selection].Category,
            14, Deep, TextAnchor.MiddleLeft, true);
        Label(new Rect(x, summary + 28f, inner, 55), Landmarks[selection].Summary, 15, Muted, TextAnchor.UpperLeft, false, true);
        if (Button(new Rect(x, p.yMax - 68f, inner, 47), "进入漫游   →", 16, Deep, DeepHover, White))
            EnterLandmark();
    }

    private void DrawWalk(bool showControls)
    {
        float w = CanvasWidth;
        float h = CanvasHeight;
        Solid(new Rect(24, 23, 235, 72), Cream);
        Solid(new Rect(24, 23, 3, 72), Deep);
        Label(new Rect(42, 30, 200, 33), "溪桥古镇", 25, Ink, display: true);
        int nearby = NearbyLandmark();
        string currentPlace = player.transform.position.z >= NorthStreetGateZ ? "北街漫游" : "村巷漫游";
        if (nearby >= 0)
            currentPlace = Landmarks[nearby].Name + "附近";
        Label(new Rect(42, 64, 200, 19), currentPlace, 13, Muted);

        if (!showControls)
            return;

        if (mouseCaptured)
        {
            Solid(new Rect(w * .5f - 6f, h * .5f - 1f, 12f, 2f), White);
            Solid(new Rect(w * .5f - 1f, h * .5f - 6f, 2f, 12f), White);
        }

        if (nearby >= 0 && mouseCaptured)
        {
            Rect tip = new Rect((w - 280) / 2, h - 150, 280, 47);
            Solid(tip, Deep);
            Label(tip, "E  查看 " + Landmarks[nearby].Name + " 讲解", 16, White, TextAnchor.MiddleCenter, true);
        }

        var bar = new Rect((w - 626) / 2, h - 59, 626, 37);
        Solid(bar, Cream);
        Label(bar, "WASD 移动    ·    鼠标观察    ·    M 返回沙盘    ·    Esc 释放鼠标    ·    B 配乐",
            13, Deep, TextAnchor.MiddleCenter);

        if (mouseCaptured)
            return;

        Solid(new Rect(0, 0, w, h), Shade);
        Rect card = new Rect((w - 328) / 2, (h - 188) / 2, 328, 188);
        Solid(card, Cream);
        Label(new Rect(card.x + 22, card.y + 19, 284, 41), "漫游已暂停", 25, Ink, TextAnchor.MiddleCenter, display: true);
        if (Button(new Rect(card.x + 25, card.y + 91, 133, 48), "继续漫游", 15, Deep, DeepHover, White))
            SetMouseCapture(true);
        if (Button(new Rect(card.x + 170, card.y + 91, 133, 48), "返回沙盘", 15, Paper, Warm, Deep))
            ReturnToMap();
    }

    private void DrawDetail()
    {
        float w = CanvasWidth;
        float h = CanvasHeight;
        Solid(new Rect(0, 0, w, h), Shade);

        Landmark site = Landmarks[detailIndex];
        float width = Mathf.Clamp(w * 0.45f, 440f, 550f);
        Rect card = new Rect(w - width - 31, (h - 425) / 2, width, 425);
        Solid(new Rect(card.x + 4, card.y + 4, card.width, card.height), Shade);
        Solid(card, Cream);
        Solid(new Rect(card.x, card.y, 4, card.height), Deep);

        float x = card.x + 28;
        float inner = card.width - 56;
        Label(new Rect(x, card.y + 21, inner, 23), site.Category, 13, Muted, TextAnchor.MiddleLeft, true);
        Label(new Rect(x, card.y + 51, inner, 52), site.Name, 40, Ink, display: true);
        Solid(new Rect(x, card.y + 117, inner, 1), Line);
        Label(new Rect(x, card.y + 136, inner, 104), site.Story, 17, Ink, TextAnchor.UpperLeft, false, true);

        Solid(new Rect(x, card.y + 247, inner, 77), Paper);
        Label(new Rect(x + 12, card.y + 253, inner - 24, 20), "现场观察", 12, Deep, TextAnchor.MiddleLeft, true);
        Label(new Rect(x + 12, card.y + 279, inner - 24, 39), site.Highlight, 13, Muted, TextAnchor.UpperLeft, false, true);

        if (Button(new Rect(x, card.y + 352, 142, 44), "继续漫游", 15, Deep, DeepHover, White))
            CloseDetail();
        if (Button(new Rect(x + 153, card.y + 352, 112, 44), "返回沙盘", 15, Paper, Warm, Deep))
            ReturnToMap();
    }

    private int VisitedCount()
    {
        int count = 0;
        foreach (bool siteVisited in visited)
            if (siteVisited) ++count;
        return count;
    }

    private void Solid(Rect area, Color color)
    {
        GUI.DrawTexture(area, TextureFor(color), ScaleMode.StretchToFill, true);
    }

    private Texture2D TextureFor(Color color)
    {
        if (backgroundTextures.TryGetValue(color, out Texture2D texture))
            return texture;
        texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
        texture.SetPixel(0, 0, color);
        texture.Apply(false, true);
        backgroundTextures.Add(color, texture);
        return texture;
    }

    private void Label(Rect area, string value, int size, Color color, TextAnchor alignment = TextAnchor.MiddleLeft,
        bool bold = false, bool wrapped = false, bool display = false)
    {
        var key = (size, color, alignment, bold, wrapped, display);
        if (!labels.TryGetValue(key, out GUIStyle style))
        {
            style = new GUIStyle(GUI.skin.label)
            {
                font = display ? brushFont : chineseFont,
                fontSize = size,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                alignment = alignment,
                wordWrap = wrapped,
                padding = new RectOffset(0, 0, 0, 0)
            };
            style.normal.textColor = color;
            labels.Add(key, style);
        }
        GUI.Label(area, value, style);
    }

    private bool Button(Rect area, string value, int size, Color background, Color hover, Color text,
        TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        var key = (size, background, hover, text, alignment);
        if (!buttons.TryGetValue(key, out GUIStyle style))
        {
            style = new GUIStyle
            {
                font = chineseFont,
                fontSize = size,
                fontStyle = FontStyle.Bold,
                alignment = alignment,
                padding = new RectOffset(4, 4, 2, 2)
            };
            style.normal.background = TextureFor(background);
            style.hover.background = TextureFor(hover);
            style.active.background = TextureFor(hover);
            style.focused.background = TextureFor(hover);
            style.normal.textColor = text;
            style.hover.textColor = text;
            style.active.textColor = text;
            style.focused.textColor = text;
            buttons.Add(key, style);
        }
        return GUI.Button(area, value, style);
    }

    private void ReleaseInterface()
    {
        foreach (Texture2D texture in backgroundTextures.Values)
            Destroy(texture);
    }
}
