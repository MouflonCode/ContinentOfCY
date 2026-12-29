using ContinentOfCY.Shared.Appearance;
using ContinentOfCY.Shared.Equipment;
using ContinentOfCY.Shared.Inventory;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PresentationTester : MonoBehaviour
{
    public WorldView World;
    public LoginView Login;
    public CombatPresenter Combat;
    public HudView Hud;
    private string _status = "F2-F5 appearance, F8 hair style, F6 loadout, F7 clear, F9 last anim key";

    private void Update()
    {
        if (!CanReadKeys())
        {
            return;
        }

        ReadAppearanceKeys();
        ReadGearKeys();
    }

    private void OnGUI()
    {
        if (World == null || World.LocalPlayerId == 0)
        {
            DrawCreateHint();
            return;
        }

        GUI.Box(new Rect(Screen.width - 280, 10, 270, 150), "Presentation tester");
        GUI.Label(new Rect(Screen.width - 270, 34, 250, 80), _status);
        DrawButtons();
    }

    private void DrawCreateHint()
    {
        if (Login == null || !Login.enabled)
        {
            return;
        }

        GUI.Label(new Rect(20, Screen.height - 28, 780, 22), "Create preview follows Gender, Skin, Eyes, Hair, and Hair Style. Drag to rotate or pan, scroll to zoom. Select a roster name to preview that saved look.");
    }

    private void DrawButtons()
    {
        if (GUI.Button(new Rect(Screen.width - 270, 110, 80, 22), "Look"))
        {
            CycleAppearance(1);
        }

        if (GUI.Button(new Rect(Screen.width - 184, 110, 80, 22), "Gear"))
        {
            ApplyPlaceholderLoadout();
        }

        if (GUI.Button(new Rect(Screen.width - 98, 110, 80, 22), "Clear"))
        {
            ClearLoadout();
        }
    }

    private void ReadAppearanceKeys()
    {
        if (!InWorld())
        {
            return;
        }

        if (Pressed(Keyboard.current.f2Key)) CycleAppearance(0);
        if (Pressed(Keyboard.current.f3Key)) CycleAppearance(1);
        if (Pressed(Keyboard.current.f4Key)) CycleAppearance(2);
        if (Pressed(Keyboard.current.f5Key)) CycleAppearance(3);
        if (Pressed(Keyboard.current.f8Key)) CycleAppearance(4);
    }

    private void ReadGearKeys()
    {
        if (!InWorld())
        {
            return;
        }

        if (Pressed(Keyboard.current.f6Key)) ApplyPlaceholderLoadout();
        if (Pressed(Keyboard.current.f7Key)) ClearLoadout();
        if (Pressed(Keyboard.current.f9Key)) ReportAnimKey();
    }

    private bool InWorld()
    {
        return World.LocalPlayerId != 0;
    }

    private void CycleAppearance(byte field)
    {
        if (!World.Look.TryGetAppearance(World.LocalPlayerId, out var data))
        {
            return;
        }

        var catalog = AppearanceCatalogSO.LoadOrCreate();
        var next = data.Cycle(field, MaxFor(catalog, field));
        next.HairStyle = AppearanceHairStyles.Clamp(next.Gender, next.HairStyle);
        World.Look.ApplyAppearance(World.LocalPlayerId, next);
        _status = "Local look G" + next.Gender + " S" + next.Skin + " E" + next.EyeColor + " H" + next.HairColor + " T" + next.HairStyle;
    }

    private void ApplyPlaceholderLoadout()
    {
        var loadout = new EquipmentLoadout();
        loadout.Set(EquipmentSlot.Head, ItemKey.PlaceholderHelmet);
        loadout.Set(EquipmentSlot.Armor, ItemKey.PlaceholderArmor);
        loadout.Set(EquipmentSlot.MainHand, ItemKey.PlaceholderSword);
        loadout.Set(EquipmentSlot.OffHand, ItemKey.PlaceholderShield);
        World.Look.ApplyLoadout(World.LocalPlayerId, loadout);
        _status = "Placeholder helmet, armor, sword, and shield applied. Helmet hides hair.";
    }

    private void ClearLoadout()
    {
        World.Look.ClearLoadout(World.LocalPlayerId);
        if (Hud != null)
        {
            World.Look.SetWeaponStance(World.LocalPlayerId, Hud.Stance);
        }

        _status = "Loadout cleared. Equipped weapons write MainHand.";
    }

    private void ReportAnimKey()
    {
        var key = Combat != null ? Combat.LastAnimationKey : string.Empty;
        _status = string.IsNullOrEmpty(key) ? "No skill animation yet." : "Last AnimationKey: " + key;
    }

    private static byte MaxFor(AppearanceCatalogSO catalog, byte field)
    {
        if (field == 1)
        {
            return catalog.MaxSkin();
        }

        if (field == 2)
        {
            return catalog.MaxEyes();
        }

        if (field == 3)
        {
            return catalog.MaxHair();
        }

        if (field == 4)
        {
            return catalog.MaxHairStyle();
        }

        return 1;
    }

    private bool CanReadKeys()
    {
        if (Keyboard.current == null)
        {
            return false;
        }

        if (World == null)
        {
            return false;
        }

        return !HudChatGate.Focused();
    }

    private static bool Pressed(UnityEngine.InputSystem.Controls.KeyControl key)
    {
        return key != null && key.wasPressedThisFrame;
    }
}
