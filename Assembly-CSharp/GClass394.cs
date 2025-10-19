using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000135 RID: 309
public abstract class GClass394
{
	// Token: 0x06000858 RID: 2136 RVA: 0x00287750 File Offset: 0x00285950
	public static bool CanIHide(Vector3 posToHide, Vector3 wallVector, IEnumerable<Vector3> positionsIMustCare, float minSDistToEnemy, bool useRaycast, bool useAng = true)
	{
		foreach (Vector3 carePosition in positionsIMustCare)
		{
			if (!GClass394.CanIHideFromPos(posToHide, wallVector, minSDistToEnemy, useRaycast, useAng, carePosition))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x002877A8 File Offset: 0x002859A8
	public static bool IsDangerPositionFarEnough(Vector3 positionToCheck, IEnumerable<Vector3> positionsIMustCare, float minSDistToEnemy)
	{
		using (IEnumerator<Vector3> enumerator = positionsIMustCare.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if ((enumerator.Current - positionToCheck).sqrMagnitude < minSDistToEnemy)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x00287804 File Offset: 0x00285A04
	public static bool CanIHideFromPos(Vector3 posToHide, Vector3 wallVector, float minSDistToEnemy, bool useRaycast, bool useAng, Vector3 carePosition)
	{
		GClass394.Class111 @class = new GClass394.Class111();
		@class.wallVector = wallVector;
		Vector3 vector = carePosition + BotOwner.STAY_HEIGHT;
		Vector3 vector2 = posToHide + BotOwner.STAY_HEIGHT;
		@class.dirEnemy = vector - vector2;
		@class.sDistToEnemy = @class.dirEnemy.sqrMagnitude;
		if (@class.sDistToEnemy < minSDistToEnemy)
		{
			return false;
		}
		Func<bool> func = new Func<bool>(@class.method_0);
		bool result;
		if (useAng && useRaycast)
		{
			result = (func() && Physics.Linecast(vector2, vector, LayerMaskClass.HighPolyWithTerrainMask));
		}
		else if (useRaycast)
		{
			result = Physics.Linecast(vector2, vector, LayerMaskClass.HighPolyWithTerrainMask);
		}
		else
		{
			result = (!useAng || func());
		}
		return result;
	}

	// Token: 0x0200221A RID: 8730
	[CompilerGenerated]
	public class Class111
	{
		// Token: 0x06010D76 RID: 68982 RVA: 0x0022F15A File Offset: 0x0022D35A
		public bool method_0()
		{
			return this.sDistToEnemy <= 0.1f || GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(this.dirEnemy), this.wallVector.normalized, 0.1736482f);
		}

		// Token: 0x0400CFF7 RID: 53239
		public float sDistToEnemy;

		// Token: 0x0400CFF8 RID: 53240
		public Vector3 dirEnemy;

		// Token: 0x0400CFF9 RID: 53241
		public Vector3 wallVector;
	}
}
