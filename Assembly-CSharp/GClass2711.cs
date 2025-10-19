using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x02001650 RID: 5712
public class GClass2711 : GInterface299, IObstacleCalculatorModelDebug
{
	// Token: 0x17001C9F RID: 7327
	// (get) Token: 0x0600B561 RID: 46433 RVA: 0x001EFA5C File Offset: 0x001EDC5C
	// (set) Token: 0x0600B562 RID: 46434 RVA: 0x001EFA64 File Offset: 0x001EDC64
	public float SlopedAreaThreshold
	{
		get
		{
			return this.Float_2;
		}
		set
		{
			this.Float_2 = value;
		}
	}

	// Token: 0x17001CA0 RID: 7328
	// (get) Token: 0x0600B563 RID: 46435 RVA: 0x001EFA6D File Offset: 0x001EDC6D
	// (set) Token: 0x0600B564 RID: 46436 RVA: 0x001EFA75 File Offset: 0x001EDC75
	public float RectangleAreaThreshold
	{
		get
		{
			return this.Float_3;
		}
		set
		{
			this.Float_3 = value;
		}
	}

	// Token: 0x17001CA1 RID: 7329
	// (get) Token: 0x0600B565 RID: 46437 RVA: 0x001EFA7E File Offset: 0x001EDC7E
	// (set) Token: 0x0600B566 RID: 46438 RVA: 0x001EFA86 File Offset: 0x001EDC86
	public float MaxHeightOffset
	{
		get
		{
			return this.Float_4;
		}
		set
		{
			this.Float_4 = value;
		}
	}

	// Token: 0x17001CA2 RID: 7330
	// (get) Token: 0x0600B567 RID: 46439 RVA: 0x001EFA8F File Offset: 0x001EDC8F
	// (set) Token: 0x0600B568 RID: 46440 RVA: 0x001EFA97 File Offset: 0x001EDC97
	public Collider TargetCollider { get; set; }

	// Token: 0x17001CA3 RID: 7331
	// (get) Token: 0x0600B569 RID: 46441 RVA: 0x001EFAA0 File Offset: 0x001EDCA0
	public float MainObstacleLength
	{
		get
		{
			return this.Float_5;
		}
	}

	// Token: 0x17001CA4 RID: 7332
	// (get) Token: 0x0600B56A RID: 46442 RVA: 0x001EFAA8 File Offset: 0x001EDCA8
	public float MainObstacleHeight
	{
		get
		{
			return this.Float_6;
		}
	}

	// Token: 0x17001CA5 RID: 7333
	// (get) Token: 0x0600B56B RID: 46443 RVA: 0x001EFAB0 File Offset: 0x001EDCB0
	public float DistanceToMainObstacle
	{
		get
		{
			return this.Float_7;
		}
	}

	// Token: 0x17001CA6 RID: 7334
	// (get) Token: 0x0600B56C RID: 46444 RVA: 0x001EFAB8 File Offset: 0x001EDCB8
	public float BehindObstacleRatio
	{
		get
		{
			return this.Float_8;
		}
	}

	// Token: 0x17001CA7 RID: 7335
	// (get) Token: 0x0600B56D RID: 46445 RVA: 0x001EFAC0 File Offset: 0x001EDCC0
	public bool IsTerrain
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17001CA8 RID: 7336
	// (get) Token: 0x0600B56E RID: 46446 RVA: 0x001EFAC8 File Offset: 0x001EDCC8
	public float? MinRoofHeight
	{
		get
		{
			return this.Nullable_0;
		}
	}

	// Token: 0x0600B56F RID: 46447 RVA: 0x001EFAD0 File Offset: 0x001EDCD0
	public GClass2711(Transform gridRoot, Func<bool> isSprintEnabled)
	{
		this.Transform_0 = gridRoot;
		this.Func_0 = isSprintEnabled;
	}

	// Token: 0x0600B570 RID: 46448 RVA: 0x001EFB07 File Offset: 0x001EDD07
	public void CalculateSurface(GStruct321 data)
	{
		this.method_6();
		this.method_0(ref data);
	}

	// Token: 0x0600B571 RID: 46449 RVA: 0x0051ECB0 File Offset: 0x0051CEB0
	public void method_0(ref GStruct321 data)
	{
		this.TargetCollider = data.MaxWeightPoint.Collider;
		Vector3 localPoint = data.MaxWeightPoint.LocalPoint;
		this.method_5(data.MaxWeightPoint.WorldPoint);
		bool flag;
		if (flag = (data.MaxWeightPoint.Index < data.VerticalHitPoints.Count && data.MaxWeightPoint.Index >= 0))
		{
			for (int i = data.MaxWeightPoint.Index + 1; i < data.VerticalHitPoints.Count; i++)
			{
				Vector3 localPoint2 = data.VerticalHitPoints[i].LocalPoint;
				if (Mathf.Abs(localPoint2.y - localPoint.y) > this.Float_4)
				{
					break;
				}
				this.Float_5 = this.method_2(ref localPoint2, ref localPoint);
				this.Float_6 = this.method_3(ref localPoint2, ref localPoint);
				this.Float_7 = this.method_4(ref localPoint);
				this.method_5(data.VerticalHitPoints[i].WorldPoint);
				this.method_1(localPoint2);
			}
		}
		float num = 0f;
		if (flag)
		{
			for (int j = data.MaxWeightPoint.Index - 1; j > -1; j--)
			{
				Vector3 localPoint3 = data.VerticalHitPoints[j].LocalPoint;
				if (Mathf.Abs(localPoint3.y - localPoint.y) > this.Float_4)
				{
					break;
				}
				num = this.method_2(ref localPoint3, ref localPoint);
				this.Float_6 = this.method_3(ref localPoint3, ref localPoint);
				this.Float_7 = this.method_4(ref localPoint);
				this.method_5(data.VerticalHitPoints[j].WorldPoint);
				this.method_1(localPoint3);
			}
		}
		this.Float_5 += num;
		if (this.Float_5 == 0f)
		{
			Vector3 lastPoint = localPoint + new Vector3(0f, 0f, data.GridSteppingZ);
			this.Float_5 = this.method_2(ref lastPoint, ref localPoint);
			this.Float_6 = this.method_3(ref lastPoint, ref localPoint);
			this.Float_7 = this.method_4(ref localPoint);
			this.method_5(data.MaxWeightPoint.WorldPoint);
			this.method_1(lastPoint);
		}
		this.Bool_0 = (flag && data.VerticalHitPoints[data.MaxWeightPoint.Index].Collider.gameObject.layer == LayerMaskClass.TerrainLayer);
	}

	// Token: 0x0600B572 RID: 46450 RVA: 0x0051EF20 File Offset: 0x0051D120
	public void method_1(Vector3 lastPoint)
	{
		lastPoint += (this.Func_0() ? new Vector3(0f, 0.5f, 2.6f - lastPoint.z) : new Vector3(0f, 0.5f, 0.8f));
		RaycastHit raycastHit;
		bool flag = Physics.Raycast(this.Transform_0.TransformPoint(lastPoint), Vector3.down, out raycastHit, 10f, LayerMaskClass.PlayerCollisionsMask);
		raycastHit.point = this.Transform_0.InverseTransformPoint(raycastHit.point);
		if (flag)
		{
			this.Float_8 = raycastHit.point.y / Mathf.Max(lastPoint.y - raycastHit.point.y, float.MinValue) - 1f;
			return;
		}
		this.Float_8 = 0f;
	}

	// Token: 0x0600B573 RID: 46451 RVA: 0x001EFB17 File Offset: 0x001EDD17
	public float method_2(ref Vector3 p1, ref Vector3 p0)
	{
		return Mathf.Abs(p1.z - p0.z);
	}

	// Token: 0x0600B574 RID: 46452 RVA: 0x001EFB2B File Offset: 0x001EDD2B
	public float method_3(ref Vector3 p1, ref Vector3 p0)
	{
		return Mathf.Max(this.Float_6, Mathf.Max(p1.y, p0.y));
	}

	// Token: 0x0600B575 RID: 46453 RVA: 0x001EFB49 File Offset: 0x001EDD49
	public float method_4(ref Vector3 p0)
	{
		return p0.z;
	}

	// Token: 0x0600B576 RID: 46454 RVA: 0x0051EFFC File Offset: 0x0051D1FC
	public void method_5(Vector3 point)
	{
		RaycastHit raycastHit;
		if (!Physics.Raycast(point, Vector3.up, out raycastHit, 1.6f, LayerMaskClass.PlayerCollisionsMask))
		{
			return;
		}
		float num = Mathf.Abs(raycastHit.point.y - point.y);
		if (this.Nullable_0 == null)
		{
			this.Nullable_0 = new float?(num);
			return;
		}
		this.Nullable_0 = new float?(Mathf.Min(this.Nullable_0.Value, num));
	}

	// Token: 0x0600B577 RID: 46455 RVA: 0x0051F078 File Offset: 0x0051D278
	public void method_6()
	{
		this.Float_5 = 0f;
		this.Float_6 = 0f;
		this.Float_7 = 0f;
		this.Float_8 = 0f;
		this.Bool_0 = false;
		this.Nullable_0 = null;
	}

	// Token: 0x04009139 RID: 37177
	[NonSerialized]
	public const float Float_0 = 2.6f;

	// Token: 0x0400913A RID: 37178
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400913B RID: 37179
	[NonSerialized]
	public Func<bool> Func_0;

	// Token: 0x0400913C RID: 37180
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400913D RID: 37181
	[NonSerialized]
	public float Float_2 = 0.2f;

	// Token: 0x0400913E RID: 37182
	[NonSerialized]
	public float Float_3 = 4f;

	// Token: 0x0400913F RID: 37183
	[NonSerialized]
	public float Float_4 = 0.2f;

	// Token: 0x04009140 RID: 37184
	[NonSerialized]
	public float Float_5;

	// Token: 0x04009141 RID: 37185
	[NonSerialized]
	public float Float_6;

	// Token: 0x04009142 RID: 37186
	[NonSerialized]
	public float Float_7;

	// Token: 0x04009143 RID: 37187
	[NonSerialized]
	public float Float_8;

	// Token: 0x04009144 RID: 37188
	[NonSerialized]
	public float? Nullable_0;

	// Token: 0x04009145 RID: 37189
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009146 RID: 37190
	[CompilerGenerated]
	[NonSerialized]
	public Collider Collider_0;
}
