using UnityEngine;

public sealed class InventoryModelRig
{
    public const int Layer = 9;
    private Camera _camera;
    private Light _key;
    private Light _fill;
    private RenderTexture _msaa;
    private RenderTexture _display;
    private int _savedMask;
    private bool _maskSaved;
    public RenderTexture Display => _display;
    public bool Ready => _camera != null && _display != null;

    public void Ensure(Transform parent)
    {
        if (_camera != null)
        {
            return;
        }

        CreateCamera(parent);
        _key = MakeLight(parent, "InventoryModelKey", 1.25f);
        _fill = MakeLight(parent, "InventoryModelFill", 0.55f);
        Frame();
        FollowLights();
        HideMainLayer();
    }

    public void Render()
    {
        if (!Ready)
        {
            return;
        }

        HideMainLayer();
        _camera.Render();
        Graphics.Blit(_msaa, _display);
    }

    public void Release()
    {
        RestoreMainLayer();
        Release(ref _msaa);
        Release(ref _display);
        _camera = null;
    }

    private void CreateCamera(Transform parent)
    {
        var cameraObject = new GameObject("InventoryModelCamera");
        cameraObject.transform.SetParent(parent, false);
        _camera = cameraObject.AddComponent<Camera>();
        _camera.cullingMask = 1 << Layer;
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
        _camera.orthographic = true;
        _camera.allowMSAA = true;
        _camera.enabled = false;
        _camera.nearClipPlane = 0.01f;
        _camera.farClipPlane = 20f;
        CreateTargets();
        _camera.targetTexture = _msaa;
    }

    private void Frame()
    {
        var center = InventoryModelAtlas.Center();
        _camera.orthographicSize = InventoryModelAtlas.Rows * InventoryModelAtlas.CellWorld * 0.5f;
        _camera.transform.position = center + new Vector3(0f, 0f, -8f);
        _camera.transform.LookAt(center);
    }

    private Light MakeLight(Transform parent, string name, float intensity)
    {
        var lightObject = new GameObject(name);
        lightObject.transform.SetParent(parent, false);
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = intensity;
        light.cullingMask = 1 << Layer;
        light.shadows = LightShadows.None;
        return light;
    }

    private void FollowLights()
    {
        _key.transform.rotation = _camera.transform.rotation * Quaternion.Euler(18f, -24f, 0f);
        _fill.transform.rotation = _camera.transform.rotation * Quaternion.Euler(8f, 36f, 0f);
    }

    private void CreateTargets()
    {
        _msaa = MakeTarget(4);
        _display = MakeTarget(1);
    }

    private void HideMainLayer()
    {
        if (Camera.main == null)
        {
            return;
        }

        SaveMask();
        Camera.main.cullingMask = _savedMask & ~(1 << Layer);
    }

    private void SaveMask()
    {
        if (_maskSaved)
        {
            return;
        }

        _savedMask = Camera.main.cullingMask;
        _maskSaved = true;
    }

    private void RestoreMainLayer()
    {
        if (!_maskSaved || Camera.main == null)
        {
            return;
        }

        Camera.main.cullingMask = _savedMask;
        _maskSaved = false;
    }

    private static RenderTexture MakeTarget(int antiAliasing)
    {
        var texture = new RenderTexture(
            InventoryModelAtlas.Width,
            InventoryModelAtlas.Height,
            24,
            RenderTextureFormat.ARGB32);
        texture.antiAliasing = antiAliasing;
        texture.filterMode = FilterMode.Bilinear;
        texture.Create();
        return texture;
    }

    private static void Release(ref RenderTexture texture)
    {
        if (texture == null)
        {
            return;
        }

        texture.Release();
        Object.Destroy(texture);
        texture = null;
    }
}
