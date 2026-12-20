using ContinentOfCY.Shared.Appearance;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Login;

public static class AppearanceClamp
{
    public static void Apply(CreateCharacterRequest request)
    {
        request.Gender = AppearanceLimits.ClampGender(request.Gender);
        request.Skin = AppearanceLimits.ClampSkin(request.Skin);
        request.EyeColor = AppearanceLimits.ClampEyeColor(request.EyeColor);
        request.HairColor = AppearanceLimits.ClampHairColor(request.HairColor);
        request.HairStyle = AppearanceHairStyles.Clamp(request.Gender, request.HairStyle);
    }
}
