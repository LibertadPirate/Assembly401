using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020010F4 RID: 4340
public abstract class GClass2081
{
	// Token: 0x0600871F RID: 34591 RVA: 0x001D20D3 File Offset: 0x001D02D3
	public static EShotType ToShotType(this Weapon.EMalfunctionState malfunctionState)
	{
		if (malfunctionState == Weapon.EMalfunctionState.None)
		{
			return EShotType.RegularShot;
		}
		if (malfunctionState == Weapon.EMalfunctionState.Misfire)
		{
			return EShotType.Misfire;
		}
		if (malfunctionState == Weapon.EMalfunctionState.Feed)
		{
			return EShotType.Feed;
		}
		if (malfunctionState == Weapon.EMalfunctionState.Jam)
		{
			return EShotType.JamedShot;
		}
		if (malfunctionState == Weapon.EMalfunctionState.SoftSlide)
		{
			return EShotType.SoftSlidedShot;
		}
		if (malfunctionState == Weapon.EMalfunctionState.HardSlide)
		{
			return EShotType.HardSlidedShot;
		}
		throw new NotImplementedException("ToShotType failed");
	}

	// Token: 0x06008720 RID: 34592 RVA: 0x001D2104 File Offset: 0x001D0304
	public static Weapon.EMalfunctionState ToWeaponMalfunctionState(this EShotType eShotType)
	{
		if (eShotType != EShotType.DryFire)
		{
			if (eShotType != EShotType.RegularShot)
			{
				if (eShotType == EShotType.Misfire)
				{
					return Weapon.EMalfunctionState.Misfire;
				}
				if (eShotType == EShotType.Feed)
				{
					return Weapon.EMalfunctionState.Feed;
				}
				if (eShotType == EShotType.JamedShot)
				{
					return Weapon.EMalfunctionState.Jam;
				}
				if (eShotType == EShotType.SoftSlidedShot)
				{
					return Weapon.EMalfunctionState.SoftSlide;
				}
				if (eShotType == EShotType.HardSlidedShot)
				{
					return Weapon.EMalfunctionState.HardSlide;
				}
				throw new NotImplementedException("ToWeaponMalfunctionState failed");
			}
		}
		return Weapon.EMalfunctionState.None;
	}
}
