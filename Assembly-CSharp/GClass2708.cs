using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x02001647 RID: 5703
public class GClass2708 : GInterface296, ISurfaceApproximatorModelDebug
{
	// Token: 0x17001C8C RID: 7308
	// (get) Token: 0x0600B532 RID: 46386 RVA: 0x001EF94A File Offset: 0x001EDB4A
	// (set) Token: 0x0600B533 RID: 46387 RVA: 0x001EF952 File Offset: 0x001EDB52
	public float Tolerance { get; set; }

	// Token: 0x17001C8D RID: 7309
	// (get) Token: 0x0600B534 RID: 46388 RVA: 0x001EF95B File Offset: 0x001EDB5B
	public List<VaultingPoint> ResultPoints
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x0600B535 RID: 46389 RVA: 0x001EF963 File Offset: 0x001EDB63
	public GClass2708()
	{
		this.List_0 = new List<int>();
		this.List_1 = new List<VaultingPoint>();
	}

	// Token: 0x0600B536 RID: 46390 RVA: 0x001EF981 File Offset: 0x001EDB81
	public List<VaultingPoint> Approximate(List<VaultingPoint> points)
	{
		return this.method_0(points);
	}

	// Token: 0x0600B537 RID: 46391 RVA: 0x0051E55C File Offset: 0x0051C75C
	public List<VaultingPoint> method_0(List<VaultingPoint> points)
	{
		if (points != null && points.Count >= 3)
		{
			int num = points.Count - 1;
			this.List_0.Clear();
			this.List_0.Add(0);
			this.List_0.Add(num);
			this.method_1(points, 0, num, this.Tolerance, this.List_0);
			this.List_0.Sort();
			this.List_1.Clear();
			foreach (int index in this.List_0)
			{
				this.List_1.Add(points[index]);
			}
			return this.List_1;
		}
		return points;
	}

	// Token: 0x0600B538 RID: 46392 RVA: 0x0051E62C File Offset: 0x0051C82C
	public void method_1(List<VaultingPoint> points, int firstPoint, int lastPoint, float tolerance, List<int> pointIndexsToKeep)
	{
		float num = 0f;
		int num2 = 0;
		for (int i = firstPoint; i < lastPoint; i++)
		{
			float num3 = this.method_2(points[firstPoint].WorldPoint, points[lastPoint].WorldPoint, points[i].WorldPoint);
			if (num3 > num)
			{
				num = num3;
				num2 = i;
			}
		}
		if (num > tolerance && num2 != 0)
		{
			pointIndexsToKeep.Add(num2);
			this.method_1(points, firstPoint, num2, tolerance, pointIndexsToKeep);
			this.method_1(points, num2, lastPoint, tolerance, pointIndexsToKeep);
		}
	}

	// Token: 0x0600B539 RID: 46393 RVA: 0x0051E6AC File Offset: 0x0051C8AC
	public float method_2(Vector3 a, Vector3 b, Vector3 c)
	{
		Vector3 onNormal = b - a;
		return (Vector3.Project(c - a, onNormal) + a - a).magnitude;
	}

	// Token: 0x04009126 RID: 37158
	[NonSerialized]
	public List<int> List_0;

	// Token: 0x04009127 RID: 37159
	[NonSerialized]
	public List<VaultingPoint> List_1;

	// Token: 0x04009128 RID: 37160
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;
}
