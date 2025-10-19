using System;
using EFT.PrefabSettings;
using UnityEngine;

// Token: 0x02000612 RID: 1554
[DisallowMultipleComponent]
public class GrenadePrefab : WeaponPrefab
{
	// Token: 0x06003419 RID: 13337 RVA: 0x0033E434 File Offset: 0x0033C634
	public override void ReturnToPool()
	{
		Transform transform = TransformHelperClass.FindTransformRecursive(base.transform, this.ThrowingParts[0], false);
		if (transform != null)
		{
			transform.gameObject.SetActive(true);
		}
		base.ReturnToPool();
	}

	// Token: 0x04002864 RID: 10340
	[Header("Element 0 defines grenade initial position!")]
	public string[] ThrowingParts;

	// Token: 0x04002865 RID: 10341
	public GrenadeSettings GrenadeItself;

	// Token: 0x04002866 RID: 10342
	public TripwireVisual TripwireItself;
}
