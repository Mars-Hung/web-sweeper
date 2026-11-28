using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Silkspan.UI
{
    public static class UiFactory
    {
        public static readonly Color Ink = new Color(0.07f, 0.09f, 0.13f, 0.88f);
        public static readonly Color Teal = new Color(0.12f, 0.42f, 0.4f, 0.96f);
        public static readonly Color Amber = new Color(0.93f, 0.62f, 0.22f, 1f);
        public static readonly Color Paper = new Color(0.96f, 0.94f, 0.88f, 1f);

        static Font _font;

        public static Font Font
        {
            get
            {
                if (_font != null)
                {
                    return _font;
                }

                _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (_font == null)
                {
                    _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }

                return _font;
            }
        }

        public static Canvas CreateCanvas(string name)
        {
            var host = new GameObject(name);
            var canvas = host.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = host.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            host.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            var host = new GameObject("EventSystem");
            host.AddComponent<EventSystem>();
            host.AddComponent<StandaloneInputModule>();
        }

        public static Image CreatePanel(Transform parent, Color color)
        {
            var host = new GameObject("Panel");
            host.transform.SetParent(parent, false);
            var image = host.AddComponent<Image>();
            image.color = color;
            return image;
        }

        public static Text CreateText(Transform parent, string content, int size, FontStyle style, Color color, TextAnchor anchor)
        {
            var host = new GameObject("Text");
            host.transform.SetParent(parent, false);
            var text = host.AddComponent<Text>();
            text.font = Font;
            text.text = content;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            var shadow = host.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(1.4f, -1.4f);
            return text;
        }

        public static Button CreateButton(Transform parent, string label, UnityAction onClick)
        {
            var host = new GameObject(label);
            host.transform.SetParent(parent, false);
            var image = host.AddComponent<Image>();
            image.color = Teal;
            var button = host.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = Amber;
            colors.pressedColor = new Color(0.75f, 0.42f, 0.12f, 1f);
            colors.selectedColor = Amber;
            button.colors = colors;
            button.onClick.AddListener(onClick);
            Text text = CreateText(host.transform, label, 26, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return button;
        }

        public static Image CreateBar(Transform parent, Color fillColor, out Image fill)
        {
            Image background = CreatePanel(parent, new Color(0f, 0f, 0f, 0.45f));
            fill = CreatePanel(background.transform, fillColor);
            Stretch(fill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            fill.rectTransform.pivot = new Vector2(0f, 0.5f);
            return background;
        }

        public static void SetBar(Image fill, float fraction)
        {
            fraction = Mathf.Clamp01(fraction);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(fraction, 1f);
            fill.rectTransform.offsetMin = Vector2.zero;
            fill.rectTransform.offsetMax = Vector2.zero;
        }

        public static void Place(RectTransform rect, Vector2 anchor, Vector2 size, Vector2 anchoredPosition)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;
        }

        public static void Stretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}
