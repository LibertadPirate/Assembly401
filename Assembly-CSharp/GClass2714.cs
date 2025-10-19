using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x02001657 RID: 5719
public class GClass2714 : GInterface302, IVaultingStateModelDebug
{
	// Token: 0x17001CBF RID: 7359
	// (get) Token: 0x0600B596 RID: 46486 RVA: 0x001EFBA6 File Offset: 0x001EDDA6
	// (set) Token: 0x0600B597 RID: 46487 RVA: 0x001EFBAE File Offset: 0x001EDDAE
	public float? AverageHeight { get; set; }

	// Token: 0x17001CC0 RID: 7360
	// (get) Token: 0x0600B598 RID: 46488 RVA: 0x001EFBB7 File Offset: 0x001EDDB7
	// (set) Token: 0x0600B599 RID: 46489 RVA: 0x001EFBBF File Offset: 0x001EDDBF
	public float? AverageLength { get; set; }

	// Token: 0x17001CC1 RID: 7361
	// (get) Token: 0x0600B59A RID: 46490 RVA: 0x001EFBC8 File Offset: 0x001EDDC8
	// (set) Token: 0x0600B59B RID: 46491 RVA: 0x001EFBD0 File Offset: 0x001EDDD0
	public float? AverageDistance { get; set; }

	// Token: 0x17001CC2 RID: 7362
	// (get) Token: 0x0600B59C RID: 46492 RVA: 0x001EFBD9 File Offset: 0x001EDDD9
	// (set) Token: 0x0600B59D RID: 46493 RVA: 0x001EFBE1 File Offset: 0x001EDDE1
	public Vector3? CurrentMotion { get; set; }

	// Token: 0x17001CC3 RID: 7363
	// (get) Token: 0x0600B59E RID: 46494 RVA: 0x001EFBEA File Offset: 0x001EDDEA
	// (set) Token: 0x0600B59F RID: 46495 RVA: 0x001EFBF2 File Offset: 0x001EDDF2
	public float VerticalOffset { get; set; }

	// Token: 0x0600B5A0 RID: 46496 RVA: 0x001EFBFB File Offset: 0x001EDDFB
	public GClass2714(Transform gridRoot)
	{
		this.Transform_0 = gridRoot;
	}

	// Token: 0x0600B5A1 RID: 46497 RVA: 0x001EFC0A File Offset: 0x001EDE0A
	public void CalculateParameters(GStruct324 data)
	{
		this.method_0(ref data);
		this.method_1(ref data);
		this.method_2(ref data);
	}

	// Token: 0x0600B5A2 RID: 46498 RVA: 0x0051F400 File Offset: 0x0051D600
	public void method_0(ref GStruct324 data)
	{
		float? num = null;
		int num2 = 0;
		foreach (VaultingPoint vaultingPoint in data.ForwardHitPoints)
		{
			Vector3 vector = this.Transform_0.InverseTransformPoint(vaultingPoint.WorldPoint);
			vector = new Vector3(Mathf.Round(vector.x * 10f) / 10f, vector.y, vector.z);
			if (vector.x == 0f || vector.x == data.SteppingLengthX || vector.x == -data.SteppingLengthX)
			{
				if (num == null)
				{
					num = new float?(0f);
				}
				num += vector.z;
				num2++;
			}
		}
		if (num == null)
		{
			this.AverageDistance = null;
			return;
		}
		this.AverageDistance = num / (float)Mathf.Max(num2, 1) - data.GridOffsetZ;
	}

	// Token: 0x0600B5A3 RID: 46499 RVA: 0x0051F598 File Offset: 0x0051D798
	public void method_1(ref GStruct324 data)
	{
		float num = 0f;
		foreach (VaultingPoint vaultingPoint in data.VerticalHitPoints)
		{
			Vector3 localPoint = vaultingPoint.LocalPoint;
			localPoint = new Vector3(Mathf.Round(localPoint.x * 10f) / 10f, localPoint.y, localPoint.z);
			if ((localPoint.x == 0f || localPoint.x == data.SteppingLengthX || localPoint.x == -data.SteppingLengthX) && localPoint.z > num)
			{
				num = localPoint.z;
			}
		}
		this.AverageLength = num - data.GridOffsetZ - this.AverageDistance;
	}

	// Token: 0x0600B5A4 RID: 46500 RVA: 0x0051F694 File Offset: 0x0051D894
	public void method_2(ref GStruct324 data)
	{
		float num = 0f;
		foreach (VaultingPoint vaultingPoint in data.VerticalHitPoints)
		{
			num += vaultingPoint.WorldPoint.y - this.Transform_0.position.y;
		}
		float value = num / (float)Mathf.Max(data.VerticalHitPoints.Count, 1);
		this.AverageHeight = new float?(value);
	}

	// Token: 0x04009154 RID: 37204
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04009155 RID: 37205
	[CompilerGenerated]
	[NonSerialized]
	public float? Nullable_0;

	// Token: 0x04009156 RID: 37206
	[CompilerGenerated]
	[NonSerialized]
	public float? Nullable_1;

	// Token: 0x04009157 RID: 37207
	[CompilerGenerated]
	[NonSerialized]
	public float? Nullable_2;

	// Token: 0x04009158 RID: 37208
	[CompilerGenerated]
	[NonSerialized]
	public Vector3? Nullable_3;

	// Token: 0x04009159 RID: 37209
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;
}
