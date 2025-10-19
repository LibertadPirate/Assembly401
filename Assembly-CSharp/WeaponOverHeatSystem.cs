using System;
using System.Collections.Generic;
using Comfort.Common;
using Systems.Effects;
using UnityEngine;

// Token: 0x02000625 RID: 1573
[DefaultExecutionOrder(100)]
public class WeaponOverHeatSystem : ComponentSystem<WeaponPrefab, WeaponOverHeatSystem>
{
	// Token: 0x17000871 RID: 2161
	// (get) Token: 0x0600347F RID: 13439 RVA: 0x00199AA5 File Offset: 0x00197CA5
	public override bool HasUpdate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000872 RID: 2162
	// (get) Token: 0x06003480 RID: 13440 RVA: 0x00199AA8 File Offset: 0x00197CA8
	public override bool HasLateUpdate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003481 RID: 13441 RVA: 0x00199AAB File Offset: 0x00197CAB
	public override void LateUpdate()
	{
		if (!Singleton<Effects>.Instantiated || !CameraClass.Exist || CameraClass.Instance.Camera == null)
		{
			return;
		}
		if (!EFTHardSettings.Instance.HEAT_EMITTER_ENABLED)
		{
			return;
		}
		base.LateUpdate();
	}

	// Token: 0x06003482 RID: 13442 RVA: 0x00199AE1 File Offset: 0x00197CE1
	public override void UpdateComponent(WeaponPrefab component)
	{
		component.ManualUpdate();
	}

	// Token: 0x06003483 RID: 13443 RVA: 0x0033F644 File Offset: 0x0033D844
	public override void LateUpdateComponent(WeaponPrefab component)
	{
		bool flag = HotObject.NeedProcessEffects(CameraClass.Instance.Camera.transform.position, component.transform.position);
		List<HotObject> hotObjects = component.HotObjects;
		for (int i = 0; i < hotObjects.Count; i++)
		{
			HotObject hotObject = hotObjects[i];
			if (hotObject.UseHeatHaze && flag)
			{
				hotObject.ManualSyncEffects();
				hotObject.SyncPosition();
			}
		}
	}
}
