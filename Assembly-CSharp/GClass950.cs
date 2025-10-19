using System;
using System.Collections.Generic;
using EFT.Ballistics;
using UnityEngine;

// Token: 0x02000849 RID: 2121
public abstract class GClass950
{
	// Token: 0x0600449D RID: 17565 RVA: 0x0037DAA4 File Offset: 0x0037BCA4
	public static float FindObstaclesEffect(RaycastHit[] hits, bool verticalCheck)
	{
		if (hits != null && hits.Length != 0)
		{
			GClass950.Int_0 = 0;
			GClass950.Dictionary_0.Clear();
			for (int i = 0; i < hits.Length; i++)
			{
				if (hits[i].collider != null)
				{
					GClass950.smethod_0(hits[i], verticalCheck);
				}
			}
			return GClass950.smethod_1();
		}
		return 0f;
	}

	// Token: 0x0600449E RID: 17566 RVA: 0x0037DAFC File Offset: 0x0037BCFC
	public static void smethod_0(RaycastHit hit, bool verticalCheck)
	{
		Collider collider = hit.collider;
		GClass950.Vector3_2 = collider.bounds.size;
		GClass950.Int_0 = collider.GetInstanceID();
		if (!verticalCheck && (GClass950.Vector3_2.y < 2.2f || GClass950.Vector3_2.x < 3f))
		{
			return;
		}
		if (verticalCheck && GClass950.Vector3_2.magnitude < 4f)
		{
			return;
		}
		if (GClass950.Dictionary_1.Count > 2000)
		{
			GClass950.Dictionary_1.Clear();
		}
		BallisticCollider ballisticCollider_;
		if (GClass950.Dictionary_1.TryGetValue(GClass950.Int_0, out ballisticCollider_))
		{
			GClass950.BallisticCollider_0 = ballisticCollider_;
		}
		else
		{
			GClass950.BallisticCollider_0 = collider.GetComponent<BallisticCollider>();
			if (GClass950.BallisticCollider_0 == null)
			{
				return;
			}
			GClass950.Dictionary_1.Add(GClass950.Int_0, GClass950.BallisticCollider_0);
		}
		if (GClass950.Dictionary_0.ContainsKey(GClass950.Vector3_0))
		{
			return;
		}
		GClass950.Vector3_0 = hit.point;
		GClass950.Dictionary_0.Add(GClass950.Vector3_0, GClass950.BallisticCollider_0);
		GClass950.BallisticCollider_0 = null;
	}

	// Token: 0x0600449F RID: 17567 RVA: 0x0037DC00 File Offset: 0x0037BE00
	public static float smethod_1()
	{
		if (GClass950.Dictionary_0.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		foreach (KeyValuePair<Vector3, BallisticCollider> keyValuePair in GClass950.Dictionary_0)
		{
			Vector3 vector;
			BallisticCollider ballisticCollider;
			keyValuePair.Deconstruct(out vector, out ballisticCollider);
			Vector3 vector2 = vector;
			BallisticCollider ballisticCollider2 = ballisticCollider;
			if (GClass950.Dictionary_0.Count == 1)
			{
				num = Mathf.Lerp(1f, 0.1f, ballisticCollider2.PenetrationChance);
				return num;
			}
			if (GClass950.smethod_2(GClass950.Vector3_1, vector2))
			{
				GClass950.Float_6 = Mathf.Lerp(1f, 0.1f, ballisticCollider2.PenetrationChance);
				num += GClass950.Float_6;
			}
			GClass950.Vector3_1 = vector2;
		}
		if (num <= 0f)
		{
			num = Mathf.Lerp(1f, 0.1f, GClass950.Dictionary_0[GClass950.Vector3_1].PenetrationChance);
		}
		return num;
	}

	// Token: 0x060044A0 RID: 17568 RVA: 0x001A5547 File Offset: 0x001A3747
	public static bool smethod_2(Vector3 firstHit, Vector3 secondHit)
	{
		return Vector3.SqrMagnitude(firstHit - secondHit) > 9f;
	}

	// Token: 0x060044A1 RID: 17569 RVA: 0x001A555C File Offset: 0x001A375C
	public static void Clear()
	{
		GClass950.Dictionary_1.Clear();
		GClass950.Dictionary_0.Clear();
	}

	// Token: 0x0400383D RID: 14397
	[NonSerialized]
	public const float Float_0 = 2.2f;

	// Token: 0x0400383E RID: 14398
	[NonSerialized]
	public const float Float_1 = 3f;

	// Token: 0x0400383F RID: 14399
	[NonSerialized]
	public const float Float_2 = 4f;

	// Token: 0x04003840 RID: 14400
	[NonSerialized]
	public const float Float_3 = 1f;

	// Token: 0x04003841 RID: 14401
	[NonSerialized]
	public const float Float_4 = 0.1f;

	// Token: 0x04003842 RID: 14402
	[NonSerialized]
	public const float Float_5 = 9f;

	// Token: 0x04003843 RID: 14403
	[NonSerialized]
	public const short Short_0 = 2000;

	// Token: 0x04003844 RID: 14404
	[NonSerialized]
	public static Dictionary<Vector3, BallisticCollider> Dictionary_0 = new Dictionary<Vector3, BallisticCollider>();

	// Token: 0x04003845 RID: 14405
	[NonSerialized]
	public static Dictionary<int, BallisticCollider> Dictionary_1 = new Dictionary<int, BallisticCollider>(2000);

	// Token: 0x04003846 RID: 14406
	[NonSerialized]
	public static BallisticCollider BallisticCollider_0;

	// Token: 0x04003847 RID: 14407
	[NonSerialized]
	public static Vector3 Vector3_0;

	// Token: 0x04003848 RID: 14408
	[NonSerialized]
	public static Vector3 Vector3_1;

	// Token: 0x04003849 RID: 14409
	[NonSerialized]
	public static Vector3 Vector3_2;

	// Token: 0x0400384A RID: 14410
	[NonSerialized]
	public static float Float_6;

	// Token: 0x0400384B RID: 14411
	[NonSerialized]
	public static int Int_0;
}
