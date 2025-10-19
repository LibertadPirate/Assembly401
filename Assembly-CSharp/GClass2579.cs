using System;
using EFT.InventoryLogic;
using EFT.Weapons.Data;
using UnityEngine.Audio;

// Token: 0x0200151C RID: 5404
public abstract class GClass2579
{
	// Token: 0x0600AC03 RID: 44035 RVA: 0x00501C98 File Offset: 0x004FFE98
	public static ESoundWeaponType GetWeaponType(IWeapon weapon)
	{
		ESoundWeaponType result = ESoundWeaponType.None;
		if (weapon == null)
		{
			return result;
		}
		if (!(weapon is LauncherItemClass) && !(weapon is GrenadeLauncherItemClass))
		{
			if (!(weapon is AssaultRifleItemClass) && !(weapon is AssaultCarbineItemClass) && !(weapon is GClass3308) && !(weapon is MarksmanRifleItemClass) && !(weapon is SniperRifleItemClass))
			{
				if (!(weapon is ShotgunItemClass))
				{
					if (!(weapon is MachineGunItemClass))
					{
						if (!(weapon is PistolItemClass) && !(weapon is RevolverItemClass))
						{
							if (!(weapon is SmgItemClass))
							{
								if (weapon is SpecialWeaponItemClass || weapon is Weapon)
								{
									return ESoundWeaponType.SpecialWeapon;
								}
							}
							else
							{
								result = ESoundWeaponType.SMG;
							}
						}
						else
						{
							result = ESoundWeaponType.Pistol;
						}
					}
					else
					{
						result = ESoundWeaponType.MachineGun;
					}
				}
				else
				{
					result = ESoundWeaponType.Shotgun;
				}
			}
			else
			{
				result = ESoundWeaponType.Riffle;
			}
		}
		else
		{
			result = ESoundWeaponType.Launcher;
		}
		return result;
	}

	// Token: 0x0600AC04 RID: 44036 RVA: 0x00501D3C File Offset: 0x004FFF3C
	public static AudioMixerGroup GetGunshotOcclusionMixerGroup(float occlusionEffect)
	{
		BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
		if (!GClass1162.IsOcclusionTestValid(occlusionEffect))
		{
			return instance.GunshotMixerGroup;
		}
		return instance.GunshotOccludedMixerGroup;
	}
}
