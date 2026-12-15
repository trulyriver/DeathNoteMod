using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace DeathNoteMod.DeathNote;

/// <summary>
/// The open Death Note covering most of Kira's screen, built from normal game objects
/// (sprites, text and clickable colliders) like Among Us's own menus. Kira can keep walking while it's open.
/// Left page: pick a color. Right page: pick a name. Then press WRITE.
/// </summary>
public static class NotebookUi
{
    private static readonly Color Ink = new(0.08f, 0.07f, 0.07f, 1f);
    private static readonly Color Blood = new(0.70f, 0.05f, 0.08f, 1f);
    private static readonly Color ButtonOff = new(0.45f, 0.45f, 0.45f, 1f);

    // Page layout, in game units (the visible screen is about 10.7 x 6 units).
    private const float PageScale = 0.78f;
    private const float PageCenterX = 1.92f;
    private const float PageWidth = 3.2f;
    private const float HeaderY = 2.2f;
    private const float ContentTop = 1.8f;
    private const float ContentBottom = -1.75f;
    private const float ButtonY = -2.25f;

    private static readonly List<SpriteRenderer> SwatchFrames = new();
    private static readonly List<TextMeshPro> ColorLabels = new();
    private static readonly List<TextMeshPro> NameLabels = new();

    private static GameObject? _root;
    private static SpriteRenderer? _writeBg;

    public static void Show()
    {
        Hide();

        var cam = Camera.main;
        if (cam == null || !HudManager.InstanceExists)
        {
            DnLog.Error("Can't show the Death Note: no camera or HUD yet.");
            return;
        }

        _root = new GameObject("DeathNoteScreen");
        _root.layer = UiLayer;
        _root.transform.SetParent(cam.transform, false);
        _root.transform.localPosition = new Vector3(0f, 0f, -40f);

        // The open notebook.
        var page = MakeObject("Pages", _root.transform, new Vector3(0f, 0f, 0f));
        var pageRenderer = page.AddComponent<SpriteRenderer>();
        pageRenderer.sprite = DeathNoteAssets.NotebookPage.LoadAsset();
        page.transform.localScale = new Vector3(PageScale, PageScale, 1f);

        BuildColorPage();
        BuildNamePage();
        BuildButtons();

        Refresh();
        DnLog.Info("Death Note screen shown.");
    }

    public static void Hide()
    {
        if (_root != null)
        {
            Object.Destroy(_root);
        }

        _root = null;
        _writeBg = null;
        SwatchFrames.Clear();
        ColorLabels.Clear();
        NameLabels.Clear();
    }

    /// <summary>Updates highlights after a selection changes.</summary>
    public static void Refresh()
    {
        if (_root == null)
        {
            return;
        }

        for (var i = 0; i < SwatchFrames.Count; i++)
        {
            var selected = DeathNoteState.SelectedColor == i;
            SwatchFrames[i].color = selected ? Blood : Ink;
            SwatchFrames[i].transform.localScale = selected ? new Vector3(1.3f, 1.3f, 1f) : new Vector3(1.1f, 1.1f, 1f);
            ColorLabels[i].color = selected ? Blood : Ink;
            ColorLabels[i].fontStyle = selected ? FontStyles.Bold : FontStyles.Normal;
        }

        var names = DeathNoteState.Names;
        for (var i = 0; i < NameLabels.Count && i < names.Count; i++)
        {
            var selected = DeathNoteState.SelectedName == i;
            NameLabels[i].text = selected ? "> " + names[i].Name : names[i].Name;
            NameLabels[i].color = selected ? Blood : Ink;
            NameLabels[i].fontStyle = selected ? FontStyles.Bold : FontStyles.Normal;
        }

        if (_writeBg != null)
        {
            _writeBg.color = DeathNoteState.CanWrite ? Blood : ButtonOff;
        }
    }

    private static int UiLayer => LayerMask.NameToLayer("UI");

    private static void BuildColorPage()
    {
        var x0 = -PageCenterX;
        MakeText("ColorHeader", _root!.transform, new Vector3(x0, HeaderY, -1f), "1. Choose their color", 2.3f, Ink, TextAlignmentOptions.Center, PageWidth, FontStyles.Bold);

        var colors = DeathNoteState.Colors;
        if (colors.Count == 0)
        {
            MakeText("Empty", _root.transform, new Vector3(x0, 1.2f, -1f), "No one left to write.", 1.8f, Ink, TextAlignmentOptions.Center, PageWidth);
            return;
        }

        const int cols = 3;
        var rows = Mathf.CeilToInt(colors.Count / (float)cols);
        var cellW = PageWidth / cols;
        var cellH = Mathf.Min(0.8f, (ContentTop - ContentBottom) / rows);
        var swatch = Mathf.Min(0.5f, cellH * 0.55f);

        for (var i = 0; i < colors.Count; i++)
        {
            var index = i;
            var cx = x0 - (PageWidth / 2f) + (cellW * ((i % cols) + 0.5f));
            var cy = ContentTop - (cellH * ((i / cols) + 0.5f));

            var cell = MakeObject("Color" + i, _root.transform, new Vector3(cx, cy, -2f));
            MakeClickable(cell, new Vector2(cellW * 0.95f, cellH * 0.95f), () => DeathNoteState.ToggleColor(index));

            var top = cellH * 0.12f;
            var frameHolder = MakeObject("FrameHolder", cell.transform, new Vector3(0f, top, 0.2f));
            frameHolder.transform.localScale = new Vector3(swatch, swatch, 1f);
            var frame = MakeSquare("Frame", frameHolder.transform, Vector3.zero, Vector2.one, Ink);
            SwatchFrames.Add(frame);

            MakeSquare("Swatch", cell.transform, new Vector3(0f, top, 0.1f), new Vector2(swatch, swatch), colors[i].Color);

            var label = MakeText("Label", cell.transform, new Vector3(0f, top - (swatch * 0.5f) - 0.17f, 0f), colors[i].ColorName, 1.6f, Ink, TextAlignmentOptions.Center, cellW);
            ColorLabels.Add(label);
        }
    }

    private static void BuildNamePage()
    {
        var x0 = PageCenterX;
        MakeText("NameHeader", _root!.transform, new Vector3(x0, HeaderY, -1f), "2. Write their name", 2.3f, Ink, TextAlignmentOptions.Center, PageWidth, FontStyles.Bold);

        var names = DeathNoteState.Names;
        var cols = names.Count > 7 ? 2 : 1;
        var rows = Math.Max(1, Mathf.CeilToInt(names.Count / (float)cols));
        var colW = PageWidth / cols;
        var rowH = Mathf.Min(0.48f, (ContentTop - ContentBottom) / rows);
        var fontSize = cols == 1 ? 1.9f : 1.55f;

        for (var i = 0; i < names.Count; i++)
        {
            var index = i;
            var col = i / rows;
            var row = i % rows;
            var cx = x0 - (PageWidth / 2f) + (colW * (col + 0.5f));
            var cy = ContentTop - (rowH * (row + 0.5f));

            var cell = MakeObject("Name" + i, _root.transform, new Vector3(cx, cy, -2f));
            MakeClickable(cell, new Vector2(colW * 0.95f, rowH * 0.95f), () => DeathNoteState.ToggleName(index));

            var label = MakeText("Label", cell.transform, new Vector3(0.1f, 0f, 0f), names[i].Name, fontSize, Ink, TextAlignmentOptions.Left, colW - 0.2f);
            NameLabels.Add(label);
        }
    }

    private static void BuildButtons()
    {
        // CLOSE on the left page, WRITE on the right page.
        var close = MakeObject("CloseButton", _root!.transform, new Vector3(-PageCenterX, ButtonY, -2f));
        MakeSquare("Bg", close.transform, new Vector3(0f, 0f, 0.1f), new Vector2(1.5f, 0.42f), Ink);
        MakeText("Text", close.transform, Vector3.zero, "CLOSE", 2f, Color.white, TextAlignmentOptions.Center, 1.5f, FontStyles.Bold);
        MakeClickable(close, new Vector2(1.5f, 0.42f), DeathNoteState.Close);

        var write = MakeObject("WriteButton", _root.transform, new Vector3(PageCenterX, ButtonY, -2f));
        _writeBg = MakeSquare("Bg", write.transform, new Vector3(0f, 0f, 0.1f), new Vector2(1.5f, 0.42f), ButtonOff);
        MakeText("Text", write.transform, Vector3.zero, "WRITE", 2f, Color.white, TextAlignmentOptions.Center, 1.5f, FontStyles.Bold);
        MakeClickable(write, new Vector2(1.5f, 0.42f), DeathNoteState.Write);
    }

    private static GameObject MakeObject(string name, Transform parent, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.layer = UiLayer;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        return go;
    }

    private static SpriteRenderer MakeSquare(string name, Transform parent, Vector3 localPos, Vector2 size, Color color)
    {
        var go = MakeObject(name, parent, localPos);
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = DeathNoteAssets.White.LoadAsset();
        renderer.color = color;
        return renderer;
    }

    private static TextMeshPro MakeText(
        string name,
        Transform parent,
        Vector3 localPos,
        string text,
        float fontSize,
        Color color,
        TextAlignmentOptions alignment,
        float width,
        FontStyles style = FontStyles.Normal)
    {
        var go = MakeObject(name, parent, localPos);
        var tmp = go.AddComponent<TextMeshPro>();
        var template = HudManager.Instance.TaskPanel.taskText;
        tmp.font = template.font;
        tmp.fontSharedMaterial = template.font.material;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.richText = false;
        tmp.rectTransform.sizeDelta = new Vector2(width, 0.5f);
        tmp.text = text;

        // Clean "ink on paper" letters: no game-style outline or drop shadow.
        try
        {
            tmp.outlineWidth = 0f;
            var mat = tmp.fontMaterial;
            mat.DisableKeyword("OUTLINE_ON");
            mat.DisableKeyword("UNDERLAY_ON");
            mat.DisableKeyword("UNDERLAY_INNER");
        }
        catch (Exception e)
        {
            DnLog.Error("Couldn't remove the text outline: " + e.Message);
        }

        return tmp;
    }

    private static void MakeClickable(GameObject go, Vector2 size, Action onClick)
    {
        var collider = go.AddComponent<BoxCollider2D>();
        collider.size = size;

        var button = go.AddComponent<PassiveButton>();
        button.Colliders = new Collider2D[] { collider };
        button.OnClick = new Button.ButtonClickedEvent();
        button.OnClick.AddListener((UnityAction)(() =>
        {
            try
            {
                onClick();
            }
            catch (Exception e)
            {
                DnLog.Error("Death Note click failed: " + e);
            }
        }));
        button.OnMouseOver = new UnityEvent();
        button.OnMouseOut = new UnityEvent();
        if (HudManager.InstanceExists && HudManager.Instance.MapButton != null)
        {
            button.ClickSound = HudManager.Instance.MapButton.ClickSound;
        }
    }
}
