public interface ICharacterAppearanceRenderer
{
    void ApplyAppearance(CharacterAppearanceData data);
    void SetVisibilityMask(VisualMaskFlags mask);
}
