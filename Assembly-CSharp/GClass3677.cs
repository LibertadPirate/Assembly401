using System;
using System.Collections.Generic;
using EFT;
using EFT.Customization;
using UnityEngine;

// Token: 0x02001C74 RID: 7284
public class GClass3677 : GClass3672
{
	// Token: 0x17002646 RID: 9798
	// (get) Token: 0x0600DC85 RID: 56453 RVA: 0x00209DE1 File Offset: 0x00207FE1
	public override ECustomizationItemCategory Category
	{
		get
		{
			return ECustomizationItemCategory.Clothing;
		}
	}

	// Token: 0x17002647 RID: 9799
	// (get) Token: 0x0600DC86 RID: 56454 RVA: 0x00209DE4 File Offset: 0x00207FE4
	public IEnumerable<ResourceKey> AllResources
	{
		get
		{
			if (string.IsNullOrEmpty(this.Prefab.path))
			{
				yield break;
			}
			yield return this.Prefab;
			if (string.IsNullOrEmpty(this.WatchPrefab.path))
			{
				yield break;
			}
			yield return this.WatchPrefab;
			yield break;
		}
	}

	// Token: 0x0600DC87 RID: 56455 RVA: 0x005847E0 File Offset: 0x005829E0
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}, {8}: {9}, {10}: {11}", new object[]
		{
			"BodyPart",
			this.BodyPart,
			"Prefab",
			this.Prefab,
			"WatchPrefab",
			this.WatchPrefab,
			"WatchPosition",
			this.WatchPosition.ToString("G5"),
			"WatchRotation",
			this.WatchRotation,
			"IntegratedArmorVest",
			this.IntegratedArmorVest
		});
	}

	// Token: 0x0400A801 RID: 43009
	public EBodyModelPart BodyPart;

	// Token: 0x0400A802 RID: 43010
	public ResourceKey Prefab;

	// Token: 0x0400A803 RID: 43011
	public ResourceKey WatchPrefab;

	// Token: 0x0400A804 RID: 43012
	public Vector3 WatchPosition;

	// Token: 0x0400A805 RID: 43013
	public Vector3 WatchRotation;

	// Token: 0x0400A806 RID: 43014
	public bool IntegratedArmorVest;
}
