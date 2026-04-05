global using BTD_Mod_Helper.Extensions;
using BTD_Mod_Helper;
using EZCollect;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using MelonLoader;

[assembly: MelonInfo(typeof(EZCollect.EZCollect), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace EZCollect;

public class EZCollect : BloonsTD6Mod
{
    const float PICKUP_RADIUS = 1000;

    public override void OnApplicationStart()
    {
        ModHelper.Msg<EZCollect>("EZCollect loaded!");
    }

    public override void OnNewGameModel(GameModel result)
    {
        base.OnNewGameModel(result);

        if (!Settings.ModEnabled) return;

        var farms = result.GetTowersWithBaseId("BananaFarm").ToList();
        foreach (var farm in farms) PatchFarm(farm);

        var snipers = result.GetTowersWithBaseId("SniperMonkey").ToList();
        foreach (var sniper in snipers) PatchSniper(sniper);

        var helis = result.GetTowersWithBaseId("HeliPilot").ToList();
        foreach (var heli in helis) PatchHeli(heli);
    }

    private void PatchFarm(TowerModel farm)
    {
        if (farm.tiers[1] > 2 || farm.tiers[2] > 2) return;

        var model = farm.GetWeapon()?.projectile?.GetBehavior<PickupModel>();
        if (model != null)
        {
            model.collectRadius = PICKUP_RADIUS;
            ModHelper.Msg<EZCollect>($"Patched: {farm.name}");
        }
    }

    private void PatchSniper(TowerModel sniper)
    {
        if (sniper.tiers[1] < 4) return;

        var ability = sniper.GetAbilities()?.Find(a => a.displayName == "Supply Drop");
        if (ability == null) return;

        var model = ability.GetBehavior<ActivateAttackModel>().attacks[0]?.weapons[0]?.projectile?.GetBehavior<CreateProjectileOnExhaustFractionModel>()?.projectile?.GetBehavior<PickupModel>();
        if (model != null)
        {
            model.collectRadius = PICKUP_RADIUS;
            ModHelper.Msg<EZCollect>($"Patched: {sniper.name}");
        }
    }

    private void PatchHeli(TowerModel heli)
    {
        if (heli.tiers[1] < 4) return;

            var ability = heli.GetAbilities()?.Find(a => a.displayName == "Support Drop");
        if (ability == null) return;

        var activateAttackModel = ability.GetBehavior<ActivateAttackModel>();
        if (activateAttackModel == null || activateAttackModel.attacks.Length < 2) return;

        var cashModel = activateAttackModel.attacks[0]?.weapons[0]?.projectile.GetBehavior<CreateProjectileOnExpireModel>()?.projectile?.GetBehavior<PickupModel>();
        if (cashModel != null)
        {
            cashModel.collectRadius = PICKUP_RADIUS;
            ModHelper.Msg<EZCollect>($"Patched: {heli.name} cashModel");
        }

        var livesModel = activateAttackModel.attacks[1]?.weapons[0]?.projectile.GetBehavior<CreateProjectileOnExpireModel>()?.projectile?.GetBehavior<PickupModel>();
        if (livesModel != null) {
            livesModel.collectRadius = PICKUP_RADIUS;
            ModHelper.Msg<EZCollect>($"Patched: {heli.name} livesModel");
        }
    }
}