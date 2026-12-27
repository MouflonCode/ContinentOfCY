using UnityEngine;

public static class CharacterClipPose
{
    public static void Prepare(GameObject root)
    {
        if (root == null)
        {
            return;
        }

        ReadyAnimator(root);
    }

    public static void Sample(GameObject root, AnimationClip clip, float time)
    {
        if (root == null || clip == null)
        {
            return;
        }

        ReadyAnimator(root);
        clip.SampleAnimation(root, time);
    }

    private static void ReadyAnimator(GameObject root)
    {
        var animator = root.GetComponent<Animator>();
        if (animator == null)
        {
            animator = root.AddComponent<Animator>();
        }

        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    }
}
