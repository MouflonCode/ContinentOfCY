using UnityEngine;
using UnityEngine.Rendering;

public sealed class CharacterCreatePreview : MonoBehaviour
{
    private const int PreviewLayer = 8;
    private const int TextureWidth = 888;
    private const int TextureHeight = 1368;
    private static readonly Vector3 PreviewOrigin = new Vector3(0f, -40f, 0f);

    private readonly CharacterCreateOrbit _orbit = new CharacterCreateOrbit();
    private readonly CharacterCreateIdle _idle = new CharacterCreateIdle();
    private readonly CharacterCreateLights _lights = new CharacterCreateLights();
    private CharacterVisualBinder _binder;
    private Camera _camera;
    private RenderTexture _texture;
    private RenderTexture _msaa;
    private int _savedMask;
    private bool _maskSaved;
    public CharacterAppearanceData Appearance { get; private set; }
    public Texture Texture => _texture;

    public void Show(CharacterAppearanceData data)
    {
        Appearance = data;
        EnsureRig();
        SetRootActive(true);
        _binder.ApplyAppearance(data);
        SetLayer(_binder.gameObject, PreviewLayer);
        BindIdle();
        enabled = true;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        RestoreMainCamera();
        _lights.RestoreWorld();
        _orbit.StopDrag();
        enabled = false;
        if (_camera != null)
        {
            _camera.enabled = false;
        }

        SetRootActive(false);
    }

    private void SetRootActive(bool active)
    {
        var root = transform.Find("CreatePreviewRoot");
        if (root != null)
        {
            root.gameObject.SetActive(active);
        }
    }

    public void HandleGui(Rect rect)
    {
        if (!enabled)
        {
            return;
        }

        _orbit.HandleGui(rect);
    }

    private void LateUpdate()
    {
        _idle.Tick();
        _orbit.Apply(_camera, PreviewOrigin);
        _lights.Follow(_camera);
    }

    private void OnEnable()
    {
        RenderPipelineManager.endCameraRendering += OnEndCamera;
    }

    private void OnDisable()
    {
        RenderPipelineManager.endCameraRendering -= OnEndCamera;
    }

    private void OnDestroy()
    {
        RestoreMainCamera();
        _lights.RestoreWorld();
        ReleaseTexture();
    }

    private void OnEndCamera(ScriptableRenderContext context, Camera camera)
    {
        if (camera != _camera)
        {
            return;
        }

        ResolvePreview();
    }

    private void EnsureRig()
    {
        if (RigReady())
        {
            EnableCamera();
            return;
        }

        ClearRig();
        CreateStage();
        CreateCamera();
        HideMainCameraLayer();
    }

    private bool RigReady()
    {
        return _binder != null && _binder.Appearance != null && _camera != null;
    }

    private void ClearRig()
    {
        DestroyChild("CreatePreviewRoot");
        DestroyChild("CreatePreviewCamera");
        DestroyChild("CreatePreviewLight");
        DestroyChild("CreatePreviewFill");
        _binder = null;
        _camera = null;
        ReleaseTexture();
    }

    private void DestroyChild(string name)
    {
        var child = transform.Find(name);
        if (child != null)
        {
            RuntimeDestroy.Retire(child.gameObject);
        }
    }

    private void CreateStage()
    {
        var root = new GameObject("CreatePreviewRoot");
        root.transform.SetParent(transform, false);
        root.transform.position = PreviewOrigin;
        SetLayer(root, PreviewLayer);
        _binder = CharacterVisualFactory.Attach(root.transform, Appearance);
        SetLayer(root, PreviewLayer);
    }

    private void CreateCamera()
    {
        var cameraObject = new GameObject("CreatePreviewCamera");
        cameraObject.transform.SetParent(transform, false);
        _camera = cameraObject.AddComponent<Camera>();
        _camera.cullingMask = 1 << PreviewLayer;
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = new Color(0.12f, 0.13f, 0.16f);
        _camera.nearClipPlane = 0.1f;
        _camera.fieldOfView = 36f;
        _camera.allowMSAA = true;
        _orbit.Apply(_camera, PreviewOrigin);
        CreateTexture();
        _lights.Ensure(transform, PreviewLayer);
        EnableCamera();
    }

    private void CreateTexture()
    {
        _msaa = MakeTarget(4);
        _texture = MakeTarget(1);
        _camera.targetTexture = _msaa;
    }

    private static RenderTexture MakeTarget(int antiAliasing)
    {
        var texture = new RenderTexture(TextureWidth, TextureHeight, 24, RenderTextureFormat.ARGB32);
        texture.antiAliasing = antiAliasing;
        texture.filterMode = FilterMode.Bilinear;
        texture.Create();
        return texture;
    }

    private void ResolvePreview()
    {
        if (!CanResolve())
        {
            return;
        }

        Graphics.Blit(_msaa, _texture);
    }

    private bool CanResolve()
    {
        return _msaa != null && _texture != null && _camera != null && _camera.enabled;
    }

    private void BindIdle()
    {
        var modular = ModularAppearanceCatalogSO.Load();
        _idle.Bind(_binder.transform, modular != null ? modular.Idle : null);
    }

    private void EnableCamera()
    {
        if (_camera != null)
        {
            _camera.enabled = true;
        }

        HideMainCameraLayer();
        _lights.Ensure(transform, PreviewLayer);
    }

    private void HideMainCameraLayer()
    {
        if (Camera.main == null)
        {
            return;
        }

        if (!_maskSaved)
        {
            _savedMask = Camera.main.cullingMask;
            _maskSaved = true;
        }

        Camera.main.cullingMask = _savedMask & ~(1 << PreviewLayer);
    }

    private void RestoreMainCamera()
    {
        if (!_maskSaved || Camera.main == null)
        {
            return;
        }

        Camera.main.cullingMask = _savedMask;
        _maskSaved = false;
    }

    private void ReleaseTexture()
    {
        Release(ref _msaa);
        Release(ref _texture);
    }

    private static void Release(ref RenderTexture texture)
    {
        if (texture == null)
        {
            return;
        }

        texture.Release();
        Destroy(texture);
        texture = null;
    }

    private static void SetLayer(GameObject root, int layer)
    {
        root.layer = layer;
        for (var i = 0; i < root.transform.childCount; i++)
        {
            SetLayer(root.transform.GetChild(i).gameObject, layer);
        }
    }
}
