using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000882 RID: 2178
public class GClass964 : GClass962<GClass971>
{
	// Token: 0x060046BA RID: 18106 RVA: 0x0038BF74 File Offset: 0x0038A174
	public void Dispose()
	{
		if (this.Gclass962_1 != null)
		{
			(this.Gclass962_1 as GClass964).Dispose();
		}
		if (this.Gclass962_2 != null)
		{
			(this.Gclass962_2 as GClass964).Dispose();
		}
		if (this.Gclass962_3 != null)
		{
			(this.Gclass962_3 as GClass964).Dispose();
		}
		if (this.Gclass962_4 != null)
		{
			(this.Gclass962_4 as GClass964).Dispose();
		}
	}

	// Token: 0x060046BB RID: 18107 RVA: 0x001A6B10 File Offset: 0x001A4D10
	public GClass964(GClass964 parent, Rect bounds) : base(parent, bounds)
	{
	}

	// Token: 0x060046BC RID: 18108 RVA: 0x001A6B1A File Offset: 0x001A4D1A
	public override GClass962<GClass971> CreateQuadrant(GClass962<GClass971> parent, Rect bounds)
	{
		return new GClass964(parent as GClass964, bounds);
	}

	// Token: 0x060046BD RID: 18109 RVA: 0x0038BFE4 File Offset: 0x0038A1E4
	public ValueTuple<float, float> GetMaxPixelsSizeFactor(GClass2380 frustum, ref float maxHPixelsFactor, ref float maxVPixelsFactor, ref float closestDist)
	{
		if (frustum.GetBoxIntersection(ref this.Bounds_0, 0f) == GClass2380.IntersectionType.Disjoint)
		{
			return new ValueTuple<float, float>(0f, 0f);
		}
		if (this.Gclass962_1 != null)
		{
			(this.Gclass962_1 as GClass964).GetMaxPixelsSizeFactor(frustum, ref maxHPixelsFactor, ref maxVPixelsFactor, ref closestDist);
		}
		if (this.Gclass962_2 != null)
		{
			(this.Gclass962_2 as GClass964).GetMaxPixelsSizeFactor(frustum, ref maxHPixelsFactor, ref maxVPixelsFactor, ref closestDist);
		}
		if (this.Gclass962_3 != null)
		{
			(this.Gclass962_3 as GClass964).GetMaxPixelsSizeFactor(frustum, ref maxHPixelsFactor, ref maxVPixelsFactor, ref closestDist);
		}
		if (this.Gclass962_4 != null)
		{
			(this.Gclass962_4 as GClass964).GetMaxPixelsSizeFactor(frustum, ref maxHPixelsFactor, ref maxVPixelsFactor, ref closestDist);
		}
		foreach (GClass971 gclass in base.GetDataList())
		{
			Vector3 vector = frustum.Position - gclass.pos;
			float num = 1f;
			if ((double)vector.sqrMagnitude > 0.001)
			{
				num = vector.magnitude;
			}
			closestDist = Mathf.Min(closestDist, num);
			float num2 = gclass.uvStartEnd.z - gclass.uvStartEnd.x;
			float num3 = gclass.uvStartEnd.w - gclass.uvStartEnd.y;
			maxHPixelsFactor = Mathf.Max(maxHPixelsFactor, gclass.maxSize / num) / num2;
			maxVPixelsFactor = Mathf.Max(maxVPixelsFactor, gclass.maxSize / num) / num3;
		}
		return new ValueTuple<float, float>(maxHPixelsFactor, maxVPixelsFactor);
	}

	// Token: 0x060046BE RID: 18110 RVA: 0x0038C174 File Offset: 0x0038A374
	public Bounds ComputeBounds()
	{
		Bounds bounds = default(Bounds);
		bool flag = false;
		if (this.Gclass962_1 != null)
		{
			bounds = (this.Gclass962_1 as GClass964).ComputeBounds();
			flag = true;
		}
		if (this.Gclass962_2 != null)
		{
			Bounds bounds2 = (this.Gclass962_2 as GClass964).ComputeBounds();
			if (flag)
			{
				bounds.Encapsulate(bounds2);
			}
			else
			{
				bounds = bounds2;
				flag = true;
			}
		}
		if (this.Gclass962_3 != null)
		{
			Bounds bounds3 = (this.Gclass962_3 as GClass964).ComputeBounds();
			if (flag)
			{
				bounds.Encapsulate(bounds3);
			}
			else
			{
				bounds = bounds3;
				flag = true;
			}
		}
		if (this.Gclass962_4 != null)
		{
			Bounds bounds4 = (this.Gclass962_4 as GClass964).ComputeBounds();
			if (flag)
			{
				bounds.Encapsulate(bounds4);
			}
			else
			{
				bounds = bounds4;
				flag = true;
			}
		}
		List<GClass971> dataList = base.GetDataList();
		if (dataList != null)
		{
			foreach (GClass971 gclass in dataList)
			{
				Bounds bounds5 = new Bounds(gclass.pos, new Vector3(gclass.maxSize, gclass.maxSize, gclass.maxSize));
				if (flag)
				{
					bounds.Encapsulate(bounds5);
				}
				else
				{
					bounds = bounds5;
					flag = true;
				}
			}
		}
		this.Bounds_0 = bounds;
		if (!flag)
		{
			throw new InvalidOperationException("There is a texture quadrant node without any data!");
		}
		return bounds;
	}

	// Token: 0x060046BF RID: 18111 RVA: 0x0038C2C4 File Offset: 0x0038A4C4
	public ValueTuple<float, float, float> GetMaxMipFactor(GClass2380 frustum)
	{
		if (frustum.GetBoxIntersection(ref this.Bounds_0, 0f) == GClass2380.IntersectionType.Disjoint)
		{
			return new ValueTuple<float, float, float>(0f, 0f, 0f);
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = float.MaxValue;
		if (this.Gclass962_1 != null)
		{
			(this.Gclass962_1 as GClass964).GetMaxPixelsSizeFactor(frustum, ref num, ref num2, ref num3);
		}
		if (this.Gclass962_2 != null)
		{
			(this.Gclass962_2 as GClass964).GetMaxPixelsSizeFactor(frustum, ref num, ref num2, ref num3);
		}
		if (this.Gclass962_3 != null)
		{
			(this.Gclass962_3 as GClass964).GetMaxPixelsSizeFactor(frustum, ref num, ref num2, ref num3);
		}
		if (this.Gclass962_4 != null)
		{
			(this.Gclass962_4 as GClass964).GetMaxPixelsSizeFactor(frustum, ref num, ref num2, ref num3);
		}
		if (this.List_0 != null)
		{
			foreach (GClass961<GClass971> gclass in this.List_0)
			{
				Vector3 vector = frustum.Position - gclass.Node.pos;
				float num4 = 1f;
				if ((double)vector.sqrMagnitude > 0.001)
				{
					num4 = vector.magnitude;
				}
				num3 = Mathf.Min(num3, num4);
				float num5 = gclass.Node.uvStartEnd.z - gclass.Node.uvStartEnd.x;
				float num6 = gclass.Node.uvStartEnd.w - gclass.Node.uvStartEnd.y;
				num = Mathf.Max(num, gclass.Node.maxSize / num4 / num5);
				num2 = Mathf.Max(num2, gclass.Node.maxSize / num4 / num6);
			}
		}
		return new ValueTuple<float, float, float>(num, num2, num3);
	}

	// Token: 0x04003B2D RID: 15149
	[NonSerialized]
	public Bounds Bounds_0;

	// Token: 0x0200254C RID: 9548
	public struct GStruct66
	{
		// Token: 0x0400DBD1 RID: 56273
		public Texture2D Texture;

		// Token: 0x0400DBD2 RID: 56274
		public float MaxSize;

		// Token: 0x0400DBD3 RID: 56275
		public Vector3 Position;
	}
}
