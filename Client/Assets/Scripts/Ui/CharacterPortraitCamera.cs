using UnityEngine;

public sealed class CharacterPortraitCamera
{
    public const int Layer = 8;
    public static readonly Vector3 Origin = new Vector3(16f, -40f, 0f);
    private const int Size = 256;
    private const float FieldOfView = 30f;
    private Camera _camera;
    private RenderTexture _texture;
    private RenderTexture _msaa;
    private int _savedMask;
    private bool _maskSaved;
    public RenderTexture Texture => _texture;
    public Camera View => _camera;

    public void Ensure(Transform parent)
    {
        if (_camera != null)
        {
            Enable();
            return;
        }

        DestroyLeftover(parent);
        CreateCamera(parent);
        HideMainLayer();
    }

    public void Frame()
    {
        if (_camera == null)
        {
            return;
        }

        _camera.fieldOfView = FieldOfView;
        _camera.transform.position = Origin + new Vector3(0f, 0.82f, 1.20f);
        _camera.transform.LookAt(Origin + new Vector3(0f, 0.76f, 0f));
    }

    public void Resolve()
    {
        if (CanResolve())
        {
            Graphics.Blit(_msaa, _texture);
        }
    }

    public void Hide()
    {
        if (_camera != null)
        {
            _camera.enabled = false;
        }

        RestoreMainLayer();
    }

    public void Release()
    {
        Hide();
        Release(ref _msaa);
        Release(ref _texture);
        _camera = null;
    }

    public void SetLayer(GameObject root)
    {
        SetLayerTree(root, Layer);
    }

    private bool CanResolve()
    {
        return _msaa != null && _texture != null && CameraLive();
    }

    private bool CameraLive()
    {
        return _camera != null && _camera.enabled;
    }

    private void CreateCamera(Transform parent)
    {
        var cameraObject = new GameObject("HudPortraitCamera");
        cameraObject.transform.SetParent(parent, false);
        _camera = cameraObject.AddComponent<Camera>();
        _camera.cullingMask = 1 << Layer;
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = new Color(0.08f, 0.07f, 0.09f, 1f);
        _camera.nearClipPlane = 0.05f;
        _camera.fieldOfView = FieldOfView;
        _camera.allowMSAA = true;
        CreateTargets();
        Frame();
        Enable();
    }

    private void CreateTargets()
    {
        _msaa = MakeTarget(4);
        _texture = MakeTarget(1);
        _camera.targetTexture = _msaa;
    }

    private void Enable()
    {
        if (_camera != null)
        {
            _camera.enabled = true;
        }

        HideMainLayer();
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

    private static void DestroyLeftover(Transform parent)
    {
        var existing = parent.Find("HudPortraitCamera");
        if (existing != null)
        {
            RuntimeDestroy.Retire(existing.gameObject);
        }
    }

    private static RenderTexture MakeTarget(int antiAliasing)
    {
        var texture = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32);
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

    private static void SetLayerTree(GameObject root, int layer)
    {
        root.layer = layer;
        for (var i = 0; i < root.transform.childCount; i++)
        {
            SetLayerTree(root.transform.GetChild(i).gameObject, layer);
        }
    }
}
