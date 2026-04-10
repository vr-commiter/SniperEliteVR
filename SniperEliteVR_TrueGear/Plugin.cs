using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;
using MyTrueGear;

namespace SniperEliteVR_TrueGear;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    internal static new ManualLogSource Log;
    private static TrueGearMod _TrueGear;

    public override void Load()
    {
        // Plugin startup logic
        Log = base.Log;

        Harmony.CreateAndPatchAll(typeof(Plugin));
        _TrueGear = new TrueGearMod();

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    public static KeyValuePair<float, float> GetEnemyDirection(Transform player, Vector3 enemy)
    {
        Vector3 toEnemy = enemy - player.position;
        toEnemy.y = 0; // 忽略垂直方向

        if (toEnemy == Vector3.zero)
            return new KeyValuePair<float, float>(0, 0); ; // 敌人与玩家重合时的处理

        Vector3 playerForward = player.forward;
        playerForward.y = 0;
        playerForward.Normalize();
        toEnemy.Normalize();
        // 计算顺时针角度（-180 到 180）
        float clockwiseAngle = Vector3.SignedAngle(playerForward, toEnemy, Vector3.up);
        // 转换为逆时针角度（0 到 360）
        float counterClockwiseAngle = (360 - clockwiseAngle) % 360;
        float verticalDifference = enemy.y - player.position.y;
        return new KeyValuePair<float, float>(counterClockwiseAngle, verticalDifference);
    }

    [HarmonyPrefix, HarmonyPatch(typeof(VRHandController), "Hold")]
    private static void VRHandController_Hold_Prefix(VRHandController __instance, VRHandController.Hand hand, PickableObject pickable)
    {
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("Hold");
        if (hand.IsRightHand)
        {
            //Log.LogInfo("RightHandGrabItem");
            _TrueGear.Play("RightHandGrabItem");
        }
        else
        {
            //Log.LogInfo("LeftHandGrabItem");
            _TrueGear.Play("LeftHandGrabItem");
        }
        //Log.LogInfo(hand.IsRightHand);
        //Log.LogInfo(pickable.name);
        ////Log.LogInfo(__instance.PrimaryHand.IsRightHand);
    }

    private static float dropTime = 0;
    private static bool isRightHandDrop = true;
    [HarmonyPrefix, HarmonyPatch(typeof(VRHandController), "Drop")]
    private static void VRHandController_Drop_Prefix(VRHandController __instance, VRHandController.Hand hand)
    {
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("Drop");
        dropTime = Time.time;
        isRightHandDrop = hand.IsRightHand;
        //Log.LogInfo(hand.IsRightHand);
    }



    [HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "DoDamage")]
    private static void PlayerController_DoDamage_Postfix(PlayerController __instance, float damage, Vector3 fromPosition, bool isBullet)
    {
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("DoDamage");
        if (isBullet)
        {
            var angle = GetEnemyDirection(__instance.GetHeadTransform(), fromPosition);
            //Log.LogInfo($"Angle :{angle.Key} ,Ver :{angle.Value}");
            _TrueGear.PlayAngle("DefaultDamage",angle.Key,angle.Value);
        }
        else
        {
            //Log.LogInfo("NoDirectionDamage");
            _TrueGear.Play("NoDirectionDamage");
        }
        //Log.LogInfo(damage);
        
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "DoExplosionReaction")]
    private static void PlayerController_DoExplosionReaction_Postfix(PlayerController __instance)
    {
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("Explosion");
        _TrueGear.Play("Explosion");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "DoNearbyExplosionReaction")]
    private static void PlayerController_DoNearbyExplosionReaction_Postfix(PlayerController __instance)
    {
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("DoNearbyExplosionReaction");
        _TrueGear.Play("CloseRangeExplosion");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(PlayerController), "PlayerDeath")]
    private static void PlayerController_PlayerDeath_Prefix(PlayerController __instance)
    {
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("PlayerDeath");
        _TrueGear.Play("PlayerDeath");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(InventoryController), "Retrieve", new Type[] { typeof(InventoryContainer) })]
    private static void InventoryController_Retrieve_Prefix(InventoryController __instance, InventoryContainer container)
    {
        if (!__instance.IsPlayerInventory)
        {
            return;
        }
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("Retrieve");
        if (container.Name.Contains("BackLeft"))
        {
            //Log.LogInfo("LeftBackSlotOutputItem");
            _TrueGear.Play("LeftBackSlotOutputItem");
        }
        else if (container.Name.Contains("BackRight"))
        {
            //Log.LogInfo("RightBackSlotOutputItem");
            _TrueGear.Play("RightBackSlotOutputItem");
        }
        else if (container.Name.Contains("LeftUnderArm"))
        {
            //Log.LogInfo("LeftUnderArmSlotOutputItem");
            _TrueGear.Play("LeftUnderArmSlotOutputItem");
        }
        else if (container.Name.Contains("RightUnderArm"))
        {
            //Log.LogInfo("RightUnderArmSlotOutputItem");
            _TrueGear.Play("RightUnderArmSlotOutputItem");
        }
        else if (container.Name.Contains("LeftHip"))
        {
            //Log.LogInfo("LeftHipSlotOutputItem");
            _TrueGear.Play("LeftHipSlotOutputItem");
        }
        else if (container.Name.Contains("RightHip"))
        {
            //Log.LogInfo("RightHipSlotOutputItem");
            _TrueGear.Play("RightHipSlotOutputItem");
        }
        else if (container.Name.Contains("Grenade"))
        {
            //Log.LogInfo("GrenadeSlotOutputItem");
            _TrueGear.Play("GrenadeSlotOutputItem");
        }
        //Log.LogInfo(container.Name);
        //Log.LogInfo(__instance.IsPlayerInventory);
    }

    [HarmonyPrefix, HarmonyPatch(typeof(InventoryController), "RetrieveAmmo")]
    private static void InventoryController_RetrieveAmmo_Prefix(InventoryController __instance)
    {
        if (!__instance.IsPlayerInventory)
        {
            return;
        }
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("AmmoPouchOutputItem");
        _TrueGear.Play("AmmoPouchOutputItem");
        //Log.LogInfo(__instance.IsPlayerInventory);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(InventoryController), "StowInContainer", new Type[] { typeof(PickableObject), typeof(InventoryContainer), typeof(bool) })]
    private static void InventoryController_StowInContainer_Postfix(InventoryController __instance, InventoryContainer container)
    {
        if (!__instance.IsPlayerInventory)
        {
            return;
        }
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("StowInContainer");
        if (container.Name.Contains("BackLeft"))
        {
            //Log.LogInfo("LeftBackSlotInputItem");
            _TrueGear.Play("LeftBackSlotInputItem");
        }
        else if (container.Name.Contains("BackRight"))
        {
            //Log.LogInfo("RightBackSlotInputItem");
            _TrueGear.Play("RightBackSlotInputItem");
        }
        else if (container.Name.Contains("LeftUnderArm"))
        {
            //Log.LogInfo("LeftUnderArmSlotInputItem");
            _TrueGear.Play("LeftUnderArmSlotInputItem");
        }
        else if (container.Name.Contains("RightUnderArm"))
        {
            //Log.LogInfo("RightUnderArmSlotInputItem");
            _TrueGear.Play("RightUnderArmSlotInputItem");
        }
        else if (container.Name.Contains("LeftHip"))
        {
            //Log.LogInfo("LeftHipSlotInputItem");
            _TrueGear.Play("LeftHipSlotInputItem");
        }
        else if (container.Name.Contains("RightHip"))
        {
            //Log.LogInfo("RightHipSlotInputItem");
            _TrueGear.Play("RightHipSlotInputItem");
        }
        else if (container.Name.Contains("Grenade"))
        {
            //Log.LogInfo("GrenadeSlotInputItem");
            _TrueGear.Play("GrenadeSlotInputItem");
        }
        else if (container.Name.Contains("Ammo"))
        {
            //Log.LogInfo("AmmoPouchInputItem");
            _TrueGear.Play("AmmoPouchInputItem");
        }
        //Log.LogInfo(container.Name);
        //Log.LogInfo(__instance.IsPlayerInventory);
    }

    [HarmonyPrefix, HarmonyPatch(typeof(PlayerWeaponController), "OnBulletFired")]
    private static void PlayerWeaponController_OnBulletFired_Prefix(PlayerWeaponController __instance)
    {
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("OnBulletFired");
        if (__instance.Hand.IsRightHand)
        {
            switch (__instance.CurrentWeapon.Prototype.BulletType)
            {
                case WeaponPrototype.eBulletType.PISTOL:
                    //Log.LogInfo("RightHandPistolShoot");
                    _TrueGear.Play("RightHandPistolShoot");
                    break;
                case WeaponPrototype.eBulletType.SMG:
                    //Log.LogInfo("RightHandSMGShoot");
                    _TrueGear.Play("RightHandSMGShoot");
                    break;
                case WeaponPrototype.eBulletType.RIFLE:
                    //Log.LogInfo("RightHandRifleShoot");
                    _TrueGear.Play("RightHandRifleShoot");
                    break;
                case WeaponPrototype.eBulletType.SHOTGUN:
                    //Log.LogInfo("RightHandShotgunShoot");
                    _TrueGear.Play("RightHandShotgunShoot");
                    break;
                case WeaponPrototype.eBulletType.ROCKET:
                    //Log.LogInfo("RightHandRocketShoot");
                    _TrueGear.Play("RightHandRocketShoot");
                    break;
            }
        }
        else
        {
            switch (__instance.CurrentWeapon.Prototype.BulletType)
            {
                case WeaponPrototype.eBulletType.PISTOL:
                    //Log.LogInfo("LeftHandPistolShoot");
                    _TrueGear.Play("LeftHandPistolShoot");
                    break;
                case WeaponPrototype.eBulletType.SMG:
                    //Log.LogInfo("LeftHandSMGShoot");
                    _TrueGear.Play("LeftHandSMGShoot");
                    break;
                case WeaponPrototype.eBulletType.RIFLE:
                    //Log.LogInfo("LeftHandRifleShoot");
                    _TrueGear.Play("LeftHandRifleShoot");
                    break;
                case WeaponPrototype.eBulletType.SHOTGUN:
                    //Log.LogInfo("LeftHandShotgunShoot");
                    _TrueGear.Play("LeftHandShotgunShoot");
                    break;
                case WeaponPrototype.eBulletType.ROCKET:
                    //Log.LogInfo("LeftHandRocketShoot");
                    _TrueGear.Play("LeftHandRocketShoot");
                    break;
            }
        }
            //Log.LogInfo(__instance.Hand.IsRightHand);
        //Log.LogInfo(__instance.CurrentWeapon.Prototype.BulletType);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HapticsController), "PlayClip", new Type[] { typeof(HapticsClip), typeof(int), typeof(float) })]
    private static void HapticsController_PlayClip1_Postfix(HapticsController __instance, HapticsClip clip)
    {
        //Log.LogInfo("---------------------------------------");
        //Log.LogInfo("PlayClip1");
        if (clip.name.Contains("GunBolt"))
        {
            //Log.LogInfo("GunBoltHaptic");
            _TrueGear.Play("GunBoltHaptic");
        }       
        //Log.LogInfo(clip.name);
    }

    private static bool lastFocusModeIsEntering = false;
    [HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "Update")]
    private static void PlayerController_Update_Postfix(PlayerController __instance)
    {
        if (__instance.IsHealthCritical && __instance.CurrentHealth > 0f)
        {
            ////Log.LogInfo("StartHeartBeat");
            _TrueGear.StartHeartBeat();
        }
        else
        {
            ////Log.LogInfo("StopHeartBeat");
            _TrueGear.StopHeartBeat();
        }
        if (!lastFocusModeIsEntering && __instance.focusModeIsEntering)
        {
            //Log.LogInfo("---------------------------------------");
            //Log.LogInfo("EnterFocusMode");
            _TrueGear.Play("EnterFocusMode");
        }
        lastFocusModeIsEntering = __instance.focusModeIsEntering;
    }

    

    [HarmonyPostfix, HarmonyPatch(typeof(VRHandController), "UpdateThrowMode")]
    private static void VRHandController_UpdateThrowMode_Postfix(VRHandController __instance, VRHandController.Hand hand)
    {
        if (Time.time - dropTime > 0.1f)
        {
            return;
        }
        if (isRightHandDrop && hand.IsRightHand)
        {
            //Log.LogInfo("---------------------------------------");
            //Log.LogInfo("RightHandThrowItem");
            _TrueGear.Play("RightHandThrowItem");
        }
        else if(!isRightHandDrop && !hand.IsRightHand)
        {
            //Log.LogInfo("---------------------------------------");
            //Log.LogInfo("LeftHandThrowItem");
            _TrueGear.Play("LeftHandThrowItem");
        }
        //Log.LogInfo(__instance.throwModeInput);
        //Log.LogInfo(hand.IsRightHand);
    }

}
