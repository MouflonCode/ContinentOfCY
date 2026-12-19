using System;
using UnityEngine;

[Serializable]
public sealed class CharacterAnimEntry
{
    public string AnimationKey = string.Empty;
    public string StateName = string.Empty;
    public AnimationClip Clip;
}
