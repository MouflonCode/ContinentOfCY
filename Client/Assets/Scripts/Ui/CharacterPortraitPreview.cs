using UnityEngine;
using UnityEngine.Rendering;

public sealed class CharacterPortraitPreview : MonoBehaviour
{
    private readonly CharacterPortraitCamera _camera = new CharacterPortraitCamera();
    private readonly CharacterCreateIdle _idle = new CharacterCreateIdle();
    private readonly CharacterCreateLights _lights = new CharacterCreateLights();
    private CharacterVisualBinder _binder;
    private CharacterAppearanceData _look;
    private int _loadoutHash = int.MinValue;
    public WorldView World;
    public RenderTexture Texture => _camera.Texture;

    public void Show()
    {
        EnsureRig();
        enabled = true;
        SyncLook(true);
    }

    public void Hide()
    {
        _camera.Hide();
        _lights.RestoreWorld();
        enabled = false;
    }

    private void LateUpdate()
    {
        SyncLook(false);
        _idle.Tick();
        _camera.Frame();
        _lights.Follow(_camera.View);
        RenderPortrait();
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
        Hide();
        _camera.Release();
    }

    private void OnEndCamera(ScriptableRenderContext context, Camera camera)
    {
        if (camera != null && camera.name == "HudPortraitCamera")
        {
            _camera.Resolve();
        }
    }

    private void EnsureRig()
    {
        if (RigReady())
        {
            _camera.Ensure(transform);
            return;
        }

        ClearStage();
        CreateStage();
        _camera.Ensure(transform);
        _lights.Ensure(transform, CharacterPortraitCamera.Layer);
    }

    private bool RigReady()
    {
        return _binder != null && _binder.Appearance != null && _camera.View != null;
    }

    private void ClearStage()
    {
        var existing = transform.Find("HudPortraitRoot");
        if (existing != null)
        {
            RuntimeDestroy.Retire(existing.gameObject);
        }

        _binder = null;
    }

    private void CreateStage()
    {
        var root = new GameObject("HudPortraitRoot");
        root.transform.SetParent(transform, false);
        root.transform.position = CharacterPortraitCamera.Origin;
        _binder = CharacterVisualFactory.Attach(root.transform, default);
        _camera.SetLayer(root);
    }

    private void SyncLook(bool force)
    {
        if (!TryLocal(out var source))
        {
            return;
        }

        ApplyIfChanged(source, force);
        _camera.SetLayer(_binder.gameObject);
        BindIdle();
    }

    private bool TryLocal(out CharacterVisualBinder source)
    {
        source = World != null ? World.Look.Binder(World.LocalPlayerId) : null;
        return source != null && _binder != null;
    }

    private void ApplyIfChanged(CharacterVisualBinder source, bool force)
    {
        var hash = HudLoadoutStamp.Hash(source.Loadout);
        if (Unchanged(force, hash, source))
        {
            return;
        }

        _look = source.AppearanceData;
        _loadoutHash = hash;
        _binder.ApplyAppearance(_look);
        _binder.ApplyLoadout(source.Loadout.Clone());
    }

    private bool Unchanged(bool force, int hash, CharacterVisualBinder source)
    {
        return !force && hash == _loadoutHash && HudLoadoutStamp.SameLook(_look, source.AppearanceData);
    }

    private void RenderPortrait()
    {
        if (_camera.View == null)
        {
            return;
        }

        _camera.View.Render();
        _camera.Resolve();
    }

    private void BindIdle()
    {
        var modular = ModularAppearanceCatalogSO.Load();
        _idle.Bind(_binder.transform, modular != null ? modular.Idle : null);
    }
}
