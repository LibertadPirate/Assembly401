using System;
using UnityEngine;

// Token: 0x02000624 RID: 1572
[DisallowMultipleComponent]
public class UsableHandsPrefab : WeaponPrefab
{
	// Token: 0x0600347D RID: 13437 RVA: 0x00199A72 File Offset: 0x00197C72
	public override void CacheInternalObjects()
	{
		base.CacheInternalObjects();
		this.ItemSpawnTransform = TransformHelperClass.FindTransformRecursive(base.transform, this.UsableItemBoneName, false);
	}

	// Token: 0x040028C3 RID: 10435
	[Header("Bone name for item")]
	public string UsableItemBoneName = "item_position";

	// Token: 0x040028C4 RID: 10436
	public Transform ItemSpawnTransform;
}
