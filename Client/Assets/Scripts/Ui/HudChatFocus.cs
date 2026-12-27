using UnityEngine;
using UnityEngine.UIElements;

public static class HudChatFocus
{
    public static bool Has(TextField field)
    {
        if (field == null || field.focusController == null)
        {
            return false;
        }

        return Owns(field, field.focusController.focusedElement as VisualElement);
    }

    public static void BeginEdit(TextField field)
    {
        if (field == null)
        {
            return;
        }

        Click(field);
        if (!Has(field))
        {
            Grab(field);
        }

        PlaceCaret(field);
    }

    public static void Grab(TextField field)
    {
        if (field == null)
        {
            return;
        }

        var input = EditTarget(field);
        if (CanGrab(input))
        {
            input.Focus();
            return;
        }

        field.Focus();
    }

    public static void ReleaseChrome(VisualElement root)
    {
        if (root == null)
        {
            return;
        }

        Unfocus(root.Query<Button>().ToList());
        UnfocusOne(root.Q<ScrollView>("chat-log"));
        UnfocusOne(root.Q("chat-window"));
        UnfocusOne(root.Q("chat-titlebar"));
    }

    private static void Click(TextField field)
    {
        if (field.panel == null)
        {
            return;
        }

        var center = field.worldBound.center;
        SendPointer(field.panel.visualTree, center, true);
        SendPointer(field.panel.visualTree, center, false);
    }

    private static void SendPointer(VisualElement tree, Vector2 panel, bool down)
    {
        var imgui = new Event
        {
            type = down ? EventType.MouseDown : EventType.MouseUp,
            mousePosition = panel,
            button = 0,
            clickCount = 1
        };
        EventBase evt = down ? PointerDownEvent.GetPooled(imgui) : PointerUpEvent.GetPooled(imgui);
        tree.SendEvent(evt);
        evt.Dispose();
    }

    private static VisualElement EditTarget(TextField field)
    {
        var inner = Inner(field);
        if (inner != null)
        {
            return inner;
        }

        return Input(field);
    }

    private static VisualElement Inner(TextField field)
    {
        VisualElement found = null;
        field.Query<VisualElement>().ForEach(child =>
        {
            if (child.ClassListContains("unity-text-element--inner-input-field-component"))
            {
                found = child;
            }
        });
        return found;
    }

    private static VisualElement Input(TextField field)
    {
        var named = field.Q(TextField.textInputUssName);
        if (named != null)
        {
            return named;
        }

        return field.Q(className: "unity-base-text-field__input");
    }

    private static void PlaceCaret(TextField field)
    {
        if (field == null)
        {
            return;
        }

        var end = field.value != null ? field.value.Length : 0;
        field.SelectRange(end, end);
    }

    private static bool Owns(VisualElement field, VisualElement focused)
    {
        while (focused != null)
        {
            if (focused == field)
            {
                return true;
            }

            focused = focused.parent;
        }

        return false;
    }

    private static bool CanGrab(VisualElement element)
    {
        return element != null && element.canGrabFocus;
    }

    private static void Unfocus(System.Collections.Generic.List<Button> buttons)
    {
        for (var i = 0; i < buttons.Count; i++)
        {
            UnfocusOne(buttons[i]);
        }
    }

    private static void UnfocusOne(VisualElement element)
    {
        if (element != null)
        {
            element.focusable = false;
        }
    }
}
