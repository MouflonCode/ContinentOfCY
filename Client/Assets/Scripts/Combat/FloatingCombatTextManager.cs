using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[DefaultExecutionOrder(20)]
public sealed class FloatingCombatTextManager : MonoBehaviour
{
    private const int PrewarmCount = 32;
    private const int MaxCount = 128;

    private readonly List<FloatingCombatActive> _active = new List<FloatingCombatActive>(PrewarmCount);
    private DamageStyleCatalog _catalog;
    private FloatingCombatCanvas _canvas;
    private ObjectPool<FloatingCombatPopup> _pool;
    private Camera _camera;

    private void Awake()
    {
        _catalog = DamageStyleCatalog.LoadOrCreate();
        _canvas = new FloatingCombatCanvas();
        _pool = CreatePool();
        Prewarm();
        CacheCamera();
    }

    private void OnEnable()
    {
        CombatTextEvents.Raised += Show;
    }

    private void OnDisable()
    {
        CombatTextEvents.Raised -= Show;
    }

    private void LateUpdate()
    {
        CacheCamera();
        TickActive(Time.deltaTime);
    }

    private void Show(CombatTextRequest request)
    {
        if (!_catalog.TryGet(request.Type, out var style))
        {
            return;
        }

        if (_active.Count >= MaxCount)
        {
            RecycleAt(0);
        }

        Spawn(request, style);
    }

    private void Spawn(CombatTextRequest request, DamageStyleSO style)
    {
        var popup = _pool.Get();
        popup.Bind(style, request.Amount);
        _active.Add(new FloatingCombatActive
        {
            View = popup,
            Motion = FloatingCombatMotion.Spawn(request, style)
        });
    }

    private void TickActive(float deltaTime)
    {
        for (var i = _active.Count - 1; i >= 0; i--)
        {
            TickOne(i, deltaTime);
        }
    }

    private void TickOne(int index, float deltaTime)
    {
        var active = _active[index];
        active.Motion.Advance(deltaTime);
        if (active.Motion.Expired)
        {
            RecycleAt(index);
            return;
        }

        Present(active);
        _active[index] = active;
    }

    private void Present(FloatingCombatActive active)
    {
        if (!FloatingCombatProjection.TryProject(_camera, _canvas.Root, active.Motion.WorldPosition(), out var local))
        {
            active.View.SetVisible(false);
            return;
        }

        active.View.SetVisible(true);
        active.View.ApplyPose(local, active.Motion.Scale(), active.Motion.Alpha());
    }

    private void RecycleAt(int index)
    {
        var popup = _active[index].View;
        _active.RemoveAt(index);
        _pool.Release(popup);
    }

    private ObjectPool<FloatingCombatPopup> CreatePool()
    {
        return new ObjectPool<FloatingCombatPopup>(
            CreatePopup,
            OnGet,
            OnRelease,
            OnDestroyPopup,
            false,
            PrewarmCount,
            MaxCount);
    }

    private FloatingCombatPopup CreatePopup()
    {
        return _canvas.CreatePopup();
    }

    private static void OnGet(FloatingCombatPopup popup)
    {
        popup.SetVisible(true);
    }

    private static void OnRelease(FloatingCombatPopup popup)
    {
        popup.Recycle();
    }

    private static void OnDestroyPopup(FloatingCombatPopup popup)
    {
        if (popup != null)
        {
            Destroy(popup.gameObject);
        }
    }

    private void Prewarm()
    {
        var warmed = new FloatingCombatPopup[PrewarmCount];
        for (var i = 0; i < PrewarmCount; i++)
        {
            warmed[i] = _pool.Get();
        }

        for (var i = 0; i < PrewarmCount; i++)
        {
            _pool.Release(warmed[i]);
        }
    }

    private void CacheCamera()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
        }
    }
}
