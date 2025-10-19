using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000212 RID: 530
public class AIStationaryController : MonoBehaviour
{
	// Token: 0x06000CAF RID: 3247 RVA: 0x0029A1C0 File Offset: 0x002983C0
	public void Init(AICorePointHolder corePointHolder)
	{
		foreach (StationaryWeaponLink stationaryWeaponLink in this.Weapons)
		{
			stationaryWeaponLink.Init();
			stationaryWeaponLink.Restore(corePointHolder);
		}
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x0017E075 File Offset: 0x0017C275
	public void SetList(List<StationaryWeaponLink> list)
	{
		this.Weapons = list.ToArray();
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x0017E083 File Offset: 0x0017C283
	public int GetCount()
	{
		if (this.Weapons == null)
		{
			return 0;
		}
		return this.Weapons.Length;
	}

	// Token: 0x06000CB2 RID: 3250 RVA: 0x0029A1F4 File Offset: 0x002983F4
	public void Clear()
	{
		StationaryWeaponLink[] weapons = this.Weapons;
		for (int i = 0; i < weapons.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(weapons[i].gameObject);
		}
		this.Weapons = Array.Empty<StationaryWeaponLink>();
	}

	// Token: 0x04000B0D RID: 2829
	public StationaryWeaponLink[] Weapons = Array.Empty<StationaryWeaponLink>();
}
