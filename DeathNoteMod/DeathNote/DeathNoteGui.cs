using System;
using UnityEngine;

namespace DeathNoteMod.DeathNote;

/// <summary>
/// Draws the open Death Note over most of Kira's screen. Kira can still walk around while it's open.
/// Left page: pick a color. Right page: pick a name. Then press WRITE.
/// </summary>
public class DeathNoteGui(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private static readonly Color Ink = new(0.08f, 0.07f, 0.07f, 1f);
    private static readonly Color Blood = new(0.62f, 0.05f, 0.08f, 1f);

    private GUIStyle? _title;
    private GUIStyle? _header;
    private GUIStyle? _name;
    private GUIStyle? _nameSelected;
    private GUIStyle? _swatchLabel;
    private GUIStyle? _swatchSelected;
    private GUIStyle? _invisible;
    private GUIStyle? _bigButton;
    private int _styleFontBase;
    private bool _loggedFirstDraw;

    private void OnGUI()
    {
        if (!DeathNoteState.IsOpen)
        {
            return;
        }

        try
        {
            if (!_loggedFirstDraw)
            {
                _loggedFirstDraw = true;
                DnLog.Info("Drawing the Death Note on screen.");
            }

            Draw();
        }
        catch (Exception e)
        {
            DnLog.Error("Death Note screen error: " + e);
            DeathNoteState.Close();
        }
    }

    private void Draw()
    {
        // Size the notebook to cover most of the screen.
        var w = Mathf.Min(Screen.width * 0.78f, Screen.height * 1.35f);
        var h = w * 0.7f;
        var area = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f - (Screen.height * 0.03f), w, h);
        BuildStyles(Mathf.RoundToInt(h / 26f));

        var page = DeathNoteAssets.NotebookPage.LoadAsset();
        GUI.DrawTexture(area, page.texture);

        var padX = w * 0.055f;
        var top = area.y + (h * 0.06f);
        var pageW = (w / 2f) - (padX * 1.6f);
        var left = new Rect(area.x + padX, top, pageW, h * 0.78f);
        var right = new Rect(area.x + (w / 2f) + (padX * 0.6f), top, pageW, h * 0.78f);
        var headerH = h * 0.08f;

        GUI.Label(new Rect(area.x, area.y - (h * 0.075f), w, h * 0.07f), "DEATH NOTE", _title);

        // ----- Left page: colors -----
        GUI.Label(new Rect(left.x, left.y, left.width, headerH), "1. Choose their color", _header);
        var colors = DeathNoteState.Colors;
        const int colorCols = 3;
        var colorRows = Mathf.Max(1, Mathf.CeilToInt(colors.Count / (float)colorCols));
        var cellW = left.width / colorCols;
        var cellH = Mathf.Min((left.height - headerH) / colorRows, cellW * 0.8f);

        for (var i = 0; i < colors.Count; i++)
        {
            var col = i % colorCols;
            var row = i / colorCols;
            var cell = new Rect(left.x + (col * cellW), left.y + headerH + (row * cellH), cellW, cellH);
            var swatchSize = Mathf.Min(cell.width * 0.5f, cell.height * 0.6f);
            var swatch = new Rect(cell.center.x - (swatchSize / 2f), cell.y + (cell.height * 0.06f), swatchSize, swatchSize);

            var selected = DeathNoteState.SelectedColor == i;
            var border = selected ? swatchSize * 0.14f : swatchSize * 0.05f;
            DrawRect(new Rect(swatch.x - border, swatch.y - border, swatch.width + (border * 2f), swatch.height + (border * 2f)), selected ? Blood : Ink);
            DrawRect(swatch, colors[i].Color);

            GUI.Label(new Rect(cell.x, swatch.yMax + (cell.height * 0.02f), cell.width, cell.height * 0.3f), colors[i].ColorName, selected ? _swatchSelected : _swatchLabel);

            if (GUI.Button(cell, string.Empty, _invisible))
            {
                DeathNoteState.SelectedColor = selected ? -1 : i;
            }
        }

        // ----- Right page: names -----
        GUI.Label(new Rect(right.x, right.y, right.width, headerH), "2. Write their name", _header);
        var names = DeathNoteState.Names;
        var nameCols = names.Count > 8 ? 2 : 1;
        var nameRows = Mathf.Max(1, Mathf.CeilToInt(names.Count / (float)nameCols));
        var nameW = right.width / nameCols;
        var nameH = Mathf.Min((right.height - headerH) / nameRows, h * 0.075f);

        for (var i = 0; i < names.Count; i++)
        {
            var col = i / nameRows;
            var row = i % nameRows;
            var r = new Rect(right.x + (col * nameW), right.y + headerH + (row * nameH), nameW, nameH);
            var selected = DeathNoteState.SelectedName == i;
            var text = selected ? "> " + names[i].Name : names[i].Name;

            if (GUI.Button(r, text, selected ? _nameSelected : _name))
            {
                DeathNoteState.SelectedName = selected ? -1 : i;
            }
        }

        if (colors.Count == 0)
        {
            GUI.Label(new Rect(left.x, left.y + headerH, left.width, headerH), "No one left to write.", _swatchLabel);
        }

        // ----- Bottom buttons -----
        var btnW = w * 0.18f;
        var btnH = h * 0.075f;
        var btnY = area.yMax - (btnH * 1.45f);

        var wasEnabled = GUI.enabled;
        GUI.enabled = DeathNoteState.CanWrite;
        if (GUI.Button(new Rect(area.center.x - btnW - (w * 0.02f), btnY, btnW, btnH), "WRITE", _bigButton))
        {
            DeathNoteState.Write();
        }

        GUI.enabled = wasEnabled;
        if (GUI.Button(new Rect(area.center.x + (w * 0.02f), btnY, btnW, btnH), "CLOSE", _bigButton))
        {
            DeathNoteState.Close();
        }
    }

    private static void DrawRect(Rect rect, Color color)
    {
        var old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }

    private void BuildStyles(int fontBase)
    {
        fontBase = Mathf.Max(10, fontBase);
        if (_title != null && fontBase == _styleFontBase)
        {
            return;
        }

        _styleFontBase = fontBase;

        _title = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.RoundToInt(fontBase * 1.6f),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
        };
        _title.normal.textColor = Color.white;

        _header = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.RoundToInt(fontBase * 1.1f),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
        };
        _header.normal.textColor = Ink;

        _name = new GUIStyle(GUI.skin.label)
        {
            fontSize = fontBase,
            alignment = TextAnchor.MiddleLeft,
            richText = false,
        };
        _name.normal.textColor = Ink;
        _name.hover.textColor = Blood;

        _nameSelected = new GUIStyle(_name)
        {
            fontStyle = FontStyle.Bold,
        };
        _nameSelected.normal.textColor = Blood;
        _nameSelected.hover.textColor = Blood;

        _swatchLabel = new GUIStyle(_name)
        {
            alignment = TextAnchor.UpperCenter,
            fontSize = Mathf.RoundToInt(fontBase * 0.85f),
        };
        _swatchSelected = new GUIStyle(_swatchLabel)
        {
            fontStyle = FontStyle.Bold,
        };
        _swatchSelected.normal.textColor = Blood;

        _invisible = new GUIStyle();

        _bigButton = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.RoundToInt(fontBase * 1.1f),
            fontStyle = FontStyle.Bold,
        };
    }
}
