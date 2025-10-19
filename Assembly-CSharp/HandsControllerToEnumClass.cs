using System;
using EFT;
using UnityEngine;

// Token: 0x020010BC RID: 4284
public abstract class HandsControllerToEnumClass
{
	// Token: 0x06008623 RID: 34339 RVA: 0x0048BF9C File Offset: 0x0048A19C
	public static EHandsControllerType FromController(IHandsController handsController)
	{
		if (handsController == null)
		{
			return EHandsControllerType.Empty;
		}
		if (handsController is GInterface198)
		{
			return EHandsControllerType.Empty;
		}
		if (handsController is IFirearmHandsController)
		{
			return EHandsControllerType.Firearm;
		}
		if (handsController is IHandsThrowController)
		{
			return EHandsControllerType.Grenade;
		}
		if (handsController is IKnifeController)
		{
			return EHandsControllerType.Knife;
		}
		if (handsController is GInterface203)
		{
			return EHandsControllerType.Meds;
		}
		if (handsController is GInterface206)
		{
			return EHandsControllerType.QuickGrenade;
		}
		if (handsController is GInterface207)
		{
			return EHandsControllerType.QuickKnife;
		}
		if (handsController is GInterface202)
		{
			return EHandsControllerType.UsableItem;
		}
		if (!(handsController is IOnHandsUseCallback))
		{
			Debug.LogError("Unknown controller type '{0}'");
			return EHandsControllerType.None;
		}
		return EHandsControllerType.QuickUseItem;
	}
}
