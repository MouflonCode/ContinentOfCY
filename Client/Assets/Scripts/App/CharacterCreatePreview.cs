using UnityEngine;

public sealed class CharacterCreatePreview : MonoBehaviour
{
    private const int PreviewLayer = 8;
    private static readonly Vector3 PreviewOrigin = new Vector3(0f, -40f, 0f);

    private CharacterVisualBinder _binder;
    private Camera _camera;
    private RenderTexture _texture;
    private int _savedMask;
    private bool _maskSaved;
    public CharacterAppearanceData Appearance { get; private set; }
    public Texture Texture => _texture;

    public void Show(CharacterAppearanceData data)
    {
        Appearance = data;
        EnsureRig();
        _binder.ApplyAppearance(data);
        enabled = true;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        RestoreMainCamera();
        enabled = false;
        if (_camera != null)
        {
            _camera.enabled = false;
        }
    }

    private void OnDestroy()
    {
        RestoreMainCamera();
        ReleaseTexture();
    }

    private void EnsureRig()
    {
        if (_binder != null)
        {
            EnableCamera();
            return;
        }

        CreateStage();
        CreateCamera();
        HideMainCameraLayer();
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
        cameraObject.transform.position = PreviewOrigin + new Vector3(0f, 1.35f, 2.4f);
        cameraObject.transform.LookAt(PreviewOrigin + new Vector3(0f, 0.85f, 0.15f));
        _camera = cameraObject.AddComponent<Camera>();
        _camera.cullingMask = 1 << PreviewLayer;
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = new Color(0.12f, 0.13f, 0.16f);
        _camera.nearClipPlane = 0.1f;
        _texture = new RenderTexture(256, 320, 16);
        _camera.targetTexture = _texture;
        EnableCamera();
    }

    private void EnableCamera()
    {
        if (_camera != null)
        {
            _camera.enabled = true;
        }

        HideMainCameraLayer();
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
        if (_texture == null)
        {
            return;
        }

        _texture.Release();
        Destroy(_texture);
        _texture = null;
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
