using System;
using System.Collections.Generic;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x0200164A RID: 5706
public class GClass2709 : GInterface297, IGridPointsModelDebug
{
	// Token: 0x17001C91 RID: 7313
	// (get) Token: 0x0600B540 RID: 46400 RVA: 0x001EF98A File Offset: 0x001EDB8A
	public Vector3 GridRootPosition
	{
		get
		{
			return this.Transform_0.position;
		}
	}

	// Token: 0x17001C92 RID: 7314
	// (get) Token: 0x0600B541 RID: 46401 RVA: 0x001EF997 File Offset: 0x001EDB97
	public List<Vector3> FrontFromPositions
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17001C93 RID: 7315
	// (get) Token: 0x0600B542 RID: 46402 RVA: 0x001EF99F File Offset: 0x001EDB9F
	public List<Vector3> TopFromPositions
	{
		get
		{
			return this.List_2;
		}
	}

	// Token: 0x17001C94 RID: 7316
	// (get) Token: 0x0600B543 RID: 46403 RVA: 0x001EF9A7 File Offset: 0x001EDBA7
	public List<VaultingPoint> ForwardWorldHitPoints
	{
		get
		{
			return this.List_9;
		}
	}

	// Token: 0x17001C95 RID: 7317
	// (get) Token: 0x0600B544 RID: 46404 RVA: 0x001EF9AF File Offset: 0x001EDBAF
	public List<VaultingPoint> VerticalWorldHitPoints
	{
		get
		{
			return this.List_10;
		}
	}

	// Token: 0x17001C96 RID: 7318
	// (get) Token: 0x0600B545 RID: 46405 RVA: 0x001EF9B7 File Offset: 0x001EDBB7
	public List<VaultingPoint> AllWorldHitPoints
	{
		get
		{
			return this.List_11;
		}
	}

	// Token: 0x0600B546 RID: 46406 RVA: 0x0051E6E4 File Offset: 0x0051C8E4
	public GClass2709(Transform gridRoot)
	{
		this.Transform_0 = gridRoot;
		this.method_0();
	}

	// Token: 0x0600B547 RID: 46407 RVA: 0x0051E74C File Offset: 0x0051C94C
	public void method_0()
	{
		this.List_0 = new List<Vector3>();
		this.List_1 = new List<Vector3>();
		this.List_2 = new List<Vector3>();
		this.List_3 = new List<Vector3>();
		this.List_4 = new List<Vector3>();
		this.List_5 = new List<Vector3>();
		this.List_9 = new List<VaultingPoint>();
		this.List_10 = new List<VaultingPoint>();
		this.List_11 = new List<VaultingPoint>();
	}

	// Token: 0x0600B548 RID: 46408 RVA: 0x001EF9BF File Offset: 0x001EDBBF
	public void RecalculateGrid(GInterface295 data)
	{
		this.method_7();
		this.method_1(ref data);
		this.method_2(ref data);
	}

	// Token: 0x0600B549 RID: 46409 RVA: 0x0051E7BC File Offset: 0x0051C9BC
	public void method_1(ref GInterface295 data)
	{
		int num = Mathf.CeilToInt(data.GridSizeX / Mathf.Max(data.SteppingLengthX, 0.01f)) + 1;
		int num2 = Mathf.CeilToInt(data.GridSizeY / Mathf.Max(data.SteppingLengthY, 0.01f)) + 1;
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				Vector3 vector = new Vector3(data.GridOffsetX, data.GridOffsetY, data.GridOffsetZ);
				Vector3 item = new Vector3(vector.x - data.GridSizeX / 2f + data.SteppingLengthX * (float)j, vector.y + data.SteppingLengthY * (float)i, vector.z);
				Vector3 item2 = new Vector3(vector.x - data.GridSizeX / 2f + data.SteppingLengthX * (float)j, vector.y + data.SteppingLengthY * (float)i, vector.z + data.GridSizeZ);
				this.List_0.Add(item);
				this.List_1.Add(item2);
			}
		}
	}

	// Token: 0x0600B54A RID: 46410 RVA: 0x0051E8F0 File Offset: 0x0051CAF0
	public void method_2(ref GInterface295 data)
	{
		int num = Mathf.CeilToInt(data.GridSizeX / Mathf.Max(data.SteppingLengthX, 0.01f)) + 1;
		int num2 = Mathf.CeilToInt(data.GridSizeZ / Mathf.Max(data.SteppingLengthZ, 0.01f)) + 1;
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				Vector3 vector = new Vector3(data.GridOffsetX, data.GridOffsetY, data.GridOffsetZ);
				Vector3 item = new Vector3(vector.x - data.GridSizeX / 2f + data.SteppingLengthX * (float)j, vector.y + data.GridSizeY, vector.z + data.SteppingLengthZ * (float)i);
				this.List_2.Add(item);
			}
		}
	}

	// Token: 0x0600B54B RID: 46411 RVA: 0x001EF9D7 File Offset: 0x001EDBD7
	public void CalculateHitPoints()
	{
		this.method_8();
		this.method_3();
		this.method_4();
	}

	// Token: 0x0600B54C RID: 46412 RVA: 0x0051E9D0 File Offset: 0x0051CBD0
	public void method_3()
	{
		if (this.method_5())
		{
			for (int i = 0; i < this.List_0.Count; i++)
			{
				this.List_3.Add(this.Transform_0.TransformPoint(this.List_0[i]));
				this.List_4.Add(this.Transform_0.TransformPoint(this.List_1[i]));
				RaycastHit raycastHit;
				if (Physics.Raycast(this.List_3[i], this.List_4[i] - this.List_3[i], out raycastHit, 10f, LayerMaskClass.PlayerStaticCollisionsMask))
				{
					VaultingPoint item = new VaultingPoint
					{
						LocalPoint = this.Transform_0.InverseTransformPoint(raycastHit.point),
						WorldPoint = raycastHit.point
					};
					this.List_9.Add(item);
					this.List_11.Add(item);
				}
			}
		}
	}

	// Token: 0x0600B54D RID: 46413 RVA: 0x0051EAD4 File Offset: 0x0051CCD4
	public void method_4()
	{
		if (this.method_6())
		{
			for (int i = 0; i < this.List_2.Count; i++)
			{
				this.List_5.Add(this.Transform_0.TransformPoint(this.List_2[i]));
				RaycastHit raycastHit;
				if (Physics.Raycast(this.List_5[i], Vector3.down, out raycastHit, 10f, LayerMaskClass.PlayerStaticCollisionsMask))
				{
					VaultingPoint item = new VaultingPoint
					{
						LocalPoint = this.Transform_0.InverseTransformPoint(raycastHit.point),
						WorldPoint = raycastHit.point,
						Collider = raycastHit.collider
					};
					this.List_10.Add(item);
					this.List_11.Add(item);
				}
			}
		}
	}

	// Token: 0x0600B54E RID: 46414 RVA: 0x001EF9EB File Offset: 0x001EDBEB
	public bool method_5()
	{
		return this.List_0.Count > 0 && this.List_1.Count > 0;
	}

	// Token: 0x0600B54F RID: 46415 RVA: 0x001EFA0B File Offset: 0x001EDC0B
	public bool method_6()
	{
		return this.List_2.Count > 0;
	}

	// Token: 0x0600B550 RID: 46416 RVA: 0x0051EBAC File Offset: 0x0051CDAC
	public void method_7()
	{
		this.List_0.Clear();
		this.List_1.Clear();
		this.List_2.Clear();
		this.List_3.Clear();
		this.List_4.Clear();
		this.List_5.Clear();
	}

	// Token: 0x0600B551 RID: 46417 RVA: 0x0051EBFC File Offset: 0x0051CDFC
	public void method_8()
	{
		this.List_3.Clear();
		this.List_4.Clear();
		this.List_5.Clear();
		this.List_9.Clear();
		this.List_10.Clear();
		this.List_11.Clear();
	}

	// Token: 0x0600B552 RID: 46418 RVA: 0x001EFA1B File Offset: 0x001EDC1B
	public void method_9()
	{
		this.method_7();
		this.method_8();
	}

	// Token: 0x04009129 RID: 37161
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400912A RID: 37162
	[NonSerialized]
	public int Int_0 = 1 << LayerMask.NameToLayer("Player") | 1 << LayerMask.NameToLayer("HitCollider") | 1 << LayerMask.NameToLayer("Triggers") | 1 << LayerMask.NameToLayer("PlayerCollisionTest");

	// Token: 0x0400912B RID: 37163
	[NonSerialized]
	public List<Vector3> List_0;

	// Token: 0x0400912C RID: 37164
	[NonSerialized]
	public List<Vector3> List_1;

	// Token: 0x0400912D RID: 37165
	[NonSerialized]
	public List<Vector3> List_2;

	// Token: 0x0400912E RID: 37166
	[NonSerialized]
	public List<Vector3> List_3;

	// Token: 0x0400912F RID: 37167
	[NonSerialized]
	public List<Vector3> List_4;

	// Token: 0x04009130 RID: 37168
	[NonSerialized]
	public List<Vector3> List_5;

	// Token: 0x04009131 RID: 37169
	[NonSerialized]
	public List<VaultingPoint> List_6;

	// Token: 0x04009132 RID: 37170
	[NonSerialized]
	public List<VaultingPoint> List_7;

	// Token: 0x04009133 RID: 37171
	[NonSerialized]
	public List<VaultingPoint> List_8;

	// Token: 0x04009134 RID: 37172
	[NonSerialized]
	public List<VaultingPoint> List_9;

	// Token: 0x04009135 RID: 37173
	[NonSerialized]
	public List<VaultingPoint> List_10;

	// Token: 0x04009136 RID: 37174
	[NonSerialized]
	public List<VaultingPoint> List_11;
}
