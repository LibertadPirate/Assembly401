using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000904 RID: 2308
[RequireComponent(typeof(Trigger))]
[RequireComponent(typeof(Rigidbody))]
[AddComponentMenu("Destruction/Box Fracture")]
[RequireComponent(typeof(BoxCollider))]
public class BoxFracture : BaseFracture
{
	// Token: 0x06004ABC RID: 19132 RVA: 0x003AA5F0 File Offset: 0x003A87F0
	public override void ImmediateFracture(Vector3[] points)
	{
		BoxFracture.Class656 @class = new BoxFracture.Class656();
		@class.points = points;
		base.InitializeDestruction();
		this.list_0 = new List<Vector3>(@class.points);
		@class.i = 0;
		while (@class.i < @class.points.Length)
		{
			this.method_0(@class.points[@class.i]);
			List<Vector3> list = this.list_0;
			Comparison<Vector3> comparison;
			if ((comparison = @class.comparison_0) == null)
			{
				comparison = (@class.comparison_0 = new Comparison<Vector3>(@class.method_0));
			}
			list.Sort(comparison);
			this.method_1(@class.points[@class.i]);
			if (this.Vertices.Count > 3)
			{
				this.NewVertices = this.Vertices.ToArray();
				this.NewTriangles = ConvexHull.ComputeIncremental(this.NewVertices);
				if (this.NewTriangles != null)
				{
					base.CreateShardMesh(@class.points[@class.i]);
				}
			}
			int i = @class.i + 1;
			@class.i = i;
		}
		base.FinalizeDestruction();
	}

	// Token: 0x06004ABD RID: 19133 RVA: 0x001A9790 File Offset: 0x001A7990
	public override IEnumerator SpreadFracture(Vector3[] points)
	{
		BoxFracture.Class658 @class = new BoxFracture.Class658(0);
		@class.boxFracture_0 = this;
		@class.points = points;
		return @class;
	}

	// Token: 0x06004ABE RID: 19134 RVA: 0x003AA700 File Offset: 0x003A8900
	public void method_0(Vector3 point)
	{
		Vector3 vector = point - this.MaxBounds;
		Vector3 vector2 = this.MinBounds - point;
		BaseFracture.InitPlanes[0].w = vector.x;
		BaseFracture.InitPlanes[1].w = vector.y;
		BaseFracture.InitPlanes[2].w = vector.z;
		BaseFracture.InitPlanes[3].w = vector2.x;
		BaseFracture.InitPlanes[4].w = vector2.y;
		BaseFracture.InitPlanes[5].w = vector2.z;
		this.Planes.Clear();
		this.Planes.AddRange(BaseFracture.InitPlanes);
	}

	// Token: 0x06004ABF RID: 19135 RVA: 0x003AA7C8 File Offset: 0x003A89C8
	public void method_1(Vector3 point)
	{
		float num = float.PositiveInfinity;
		for (int i = 1; i < this.list_0.Count; i++)
		{
			Vector3 vector = this.list_0[i] - point;
			float sqrMagnitude = vector.sqrMagnitude;
			if ((double)sqrMagnitude > (double)num * (double)num)
			{
				break;
			}
			Vector4 item = vector.normalized;
			item.w = -Mathf.Sqrt(sqrMagnitude) / 2f;
			this.Planes.Add(item);
			base.GetVerticesInPlane();
			if (this.Vertices.Count <= 3)
			{
				break;
			}
			this.method_3();
			num = this.method_2();
		}
	}

	// Token: 0x06004AC0 RID: 19136 RVA: 0x003AA868 File Offset: 0x003A8A68
	public float method_2()
	{
		float num = this.Vertices[0].sqrMagnitude;
		int count = this.Vertices.Count;
		for (int i = 1; i < count; i++)
		{
			float sqrMagnitude = this.Vertices[i].sqrMagnitude;
			if ((double)num < (double)sqrMagnitude)
			{
				num = sqrMagnitude;
			}
		}
		return Mathf.Sqrt(num) * 2f;
	}

	// Token: 0x06004AC1 RID: 19137 RVA: 0x003AA8D0 File Offset: 0x003A8AD0
	public void method_3()
	{
		if (this.PlaneIndices.Count == this.Planes.Count)
		{
			return;
		}
		int num = 0;
		foreach (int num2 in this.PlaneIndices)
		{
			if (num != num2)
			{
				this.Planes[num] = this.Planes[num2];
			}
			num++;
		}
		int num3 = this.PlaneIndices.Count - num;
		if (num3 >= 0)
		{
			return;
		}
		this.Planes.RemoveRange(num - 1, num3);
	}

	// Token: 0x0400415D RID: 16733
	private List<Vector3> list_0;

	// Token: 0x020025A6 RID: 9638
	[CompilerGenerated]
	public class Class656
	{
		// Token: 0x06011779 RID: 71545 RVA: 0x006638C8 File Offset: 0x00661AC8
		public int method_0(Vector3 p1, Vector3 p2)
		{
			float sqrMagnitude = (p1 - this.points[this.i]).sqrMagnitude;
			float sqrMagnitude2 = (p2 - this.points[this.i]).sqrMagnitude;
			return sqrMagnitude.CompareTo(sqrMagnitude2);
		}

		// Token: 0x0400DDA1 RID: 56737
		public Vector3[] points;

		// Token: 0x0400DDA2 RID: 56738
		public int i;

		// Token: 0x0400DDA3 RID: 56739
		public Comparison<Vector3> comparison_0;
	}

	// Token: 0x020025A7 RID: 9639
	[CompilerGenerated]
	public class Class657
	{
		// Token: 0x0601177B RID: 71547 RVA: 0x00663920 File Offset: 0x00661B20
		public int method_0(Vector3 p1, Vector3 p2)
		{
			float sqrMagnitude = (p1 - this.point).sqrMagnitude;
			double num = (double)(p2 - this.point).sqrMagnitude;
			return sqrMagnitude.CompareTo((float)num);
		}

		// Token: 0x0400DDA4 RID: 56740
		public Vector3 point;
	}
}
