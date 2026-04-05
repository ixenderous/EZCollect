

using BTD_Mod_Helper.Api.Data;
using BTD_Mod_Helper.Api.ModOptions;

namespace EZCollect
{
    internal class Settings : ModSettings
    {
        public static readonly ModSettingBool ModEnabled = new(true)
        {
            description = "Make banana, supply drop, and support drop pickup range map wide. Applies when you join a match."
        };
    }
}
