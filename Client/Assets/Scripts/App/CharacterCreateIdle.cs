using UnityEngine;

public sealed class CharacterCreateIdle
{
    private Transform _visual;
    private Transform _root;
    private AnimationClip _clip;
    private float _time;

    public void Bind(Transform visual, AnimationClip clip)
    {
        _clip = clip;
        _visual = visual;
        var next = LiveBody(visual);
        if (next == _root && next != null)
        {
            EnableOffscreenSkinning();
            Sample();
            return;
        }

        _root = next;
        _time = 0f;
        EnableOffscreenSkinning();
        Sample();
    }

    public void Tick()
    {
        if (!CanSample())
        {
            return;
        }

        _time = Mathf.Repeat(_time + Time.deltaTime, _clip.length);
        Sample();
    }

    private void EnableOffscreenSkinning()
    {
        if (_visual == null)
        {
            return;
        }

        var skins = _visual.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        for (var i = 0; i < skins.Length; i++)
        {
            skins[i].updateWhenOffscreen = true;
        }
    }

    private void Sample()
    {
        if (!CanSample())
        {
            return;
        }

        CharacterClipPose.Sample(_root.gameObject, _clip, _time);
    }

    private bool CanSample()
    {
        return LiveRoot() && _clip != null && _clip.length > 0f;
    }

    private static Transform LiveBody(Transform visual)
    {
        var body = visual != null ? ModularBoneMap.Find(visual, "ModularBody") : null;
        return body != null && body.gameObject.activeInHierarchy ? body : null;
    }

    private bool LiveRoot()
    {
        return _root != null && _root.gameObject.activeInHierarchy;
    }
}
