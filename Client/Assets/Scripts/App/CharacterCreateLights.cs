using System.Collections.Generic;
using UnityEngine;

public sealed class CharacterCreateLights
{
    private const float KeyIntensity = 1.2f;
    private const float FillIntensity = 0.55f;
    private static readonly Quaternion KeyOffset = Quaternion.Euler(12f, -22f, 0f);
    private static readonly Quaternion FillOffset = Quaternion.Euler(6f, 38f, 0f);

    private readonly List<Light> _worldLights = new List<Light>();
    private readonly List<int> _worldMasks = new List<int>();
    private Light _key;
    private Light _fill;
    private int _layer;
    private bool _isolated;

    public void Ensure(Transform parent, int layer)
    {
        _layer = layer;
        _key = EnsureLight(parent, "CreatePreviewLight", KeyIntensity);
        _fill = EnsureLight(parent, "CreatePreviewFill", FillIntensity);
        IsolateWorld();
    }

    public void Follow(Camera camera)
    {
        if (!Ready(camera))
        {
            return;
        }

        _key.transform.rotation = camera.transform.rotation * KeyOffset;
        _fill.transform.rotation = camera.transform.rotation * FillOffset;
    }

    private bool Ready(Camera camera)
    {
        return camera != null && _key != null && _fill != null;
    }

    public void RestoreWorld()
    {
        if (!_isolated)
        {
            return;
        }

        for (var i = 0; i < _worldLights.Count; i++)
        {
            RestoreMask(_worldLights[i], _worldMasks[i]);
        }

        _worldLights.Clear();
        _worldMasks.Clear();
        _isolated = false;
    }

    private Light EnsureLight(Transform parent, string name, float intensity)
    {
        var existing = parent.Find(name);
        if (existing != null)
        {
            return existing.GetComponent<Light>();
        }

        return CreateLight(parent, name, intensity);
    }

    private Light CreateLight(Transform parent, string name, float intensity)
    {
        var lightObject = new GameObject(name);
        lightObject.transform.SetParent(parent, false);
        lightObject.layer = _layer;
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = intensity;
        light.shadows = LightShadows.None;
        light.cullingMask = 1 << _layer;
        return light;
    }

    private void IsolateWorld()
    {
        if (_isolated)
        {
            return;
        }

        var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude);
        for (var i = 0; i < lights.Length; i++)
        {
            HideFromPreview(lights[i]);
        }

        _isolated = true;
    }

    private void HideFromPreview(Light light)
    {
        if (Owns(light))
        {
            return;
        }

        _worldLights.Add(light);
        _worldMasks.Add(light.cullingMask);
        light.cullingMask &= ~(1 << _layer);
    }

    private bool Owns(Light light)
    {
        return light == _key || light == _fill;
    }

    private static void RestoreMask(Light light, int mask)
    {
        if (light != null)
        {
            light.cullingMask = mask;
        }
    }
}
