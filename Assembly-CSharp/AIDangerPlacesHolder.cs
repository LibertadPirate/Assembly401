using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000208 RID: 520
public class AIDangerPlacesHolder : MonoBehaviour
{
	// Token: 0x06000C57 RID: 3159 RVA: 0x0029929C File Offset: 0x0029749C
	public void InGameRestore(AICoversData data)
	{
		if (this.PlacesToAvoid != null && this.PlacesToAvoid.Count != 0)
		{
			foreach (AIDangerPlace aidangerPlace in this.PlacesToAvoid)
			{
				NavGraphVoxelSimple voxelSafe = data.GetVoxelSafe(aidangerPlace.Position, false);
				foreach (NavGraphVoxelSimple navGraphVoxelSimple in data.GetVoxelesExtended((int)voxelSafe.IndexX, (int)voxelSafe.IndexY, (int)voxelSafe.IndexZ, 1, false))
				{
					navGraphVoxelSimple.AddPlaceToAvoid(aidangerPlace);
				}
			}
			return;
		}
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x0017DD0B File Offset: 0x0017BF0B
	public void OnDrawGizmosSelected()
	{
		if (this.AlwaysDraw)
		{
			return;
		}
		this.method_0();
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x0017DD1C File Offset: 0x0017BF1C
	public void OnDrawGizmos()
	{
		if (!this.AlwaysDraw)
		{
			return;
		}
		this.method_0();
	}

	// Token: 0x06000C5A RID: 3162 RVA: 0x00299368 File Offset: 0x00297568
	public void method_0()
	{
		foreach (AIDangerPlace aidangerPlace in this.PlacesToAvoid)
		{
			Gizmos.color = Color.yellow;
			GClass850.DrawArrow(aidangerPlace.Position, Vector3.up * 3f);
			Gizmos.DrawWireSphere(aidangerPlace.Position, 0.3f);
		}
	}

	// Token: 0x04000ACF RID: 2767
	[SerializeField]
	public List<AIDangerPlace> PlacesToAvoid;

	// Token: 0x04000AD0 RID: 2768
	public bool AlwaysDraw;
}
