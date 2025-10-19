using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020000FD RID: 253
public class GClass377
{
	// Token: 0x060006D1 RID: 1745 RVA: 0x00179FD0 File Offset: 0x001781D0
	public GClass377(int id, AIPointsCounter parent)
	{
		this.AipointsCounter_0 = parent;
		this.Id = id;
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00179FFC File Offset: 0x001781FC
	public int Count
	{
		get
		{
			return this.Segments.Count;
		}
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x002814AC File Offset: 0x0027F6AC
	public bool TryAdd(GClass375 pair)
	{
		float num = 180f - pair.Ang;
		if (num < 35f)
		{
			this.collectedAng += num;
			this.method_0(pair.S1);
			this.method_0(pair.S2);
			return true;
		}
		return false;
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x002814FC File Offset: 0x0027F6FC
	public bool TryAdd(GClass374 s1, float ang)
	{
		float num = 180f - ang;
		if (this.collectedAng + num < 35f)
		{
			this.collectedAng += num;
			this.method_0(s1);
			return true;
		}
		return false;
	}

	// Token: 0x060006D5 RID: 1749 RVA: 0x0028153C File Offset: 0x0027F73C
	public List<GClass376> GetBorderPoints()
	{
		List<GClass376> list = new List<GClass376>();
		foreach (KeyValuePair<NavPoint, List<GClass374>> keyValuePair in this.Dictionary_0)
		{
			if (keyValuePair.Value.Count == 1)
			{
				list.Add(new GClass376(keyValuePair.Key, keyValuePair.Value[0]));
			}
		}
		return list;
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x002815C0 File Offset: 0x0027F7C0
	public GClass376 GetNextPoint(GClass376 prev)
	{
		NavPoint other = prev.Segment.GetOther(prev.Point);
		List<GClass374> list;
		if (this.Dictionary_0.TryGetValue(other, out list))
		{
			using (List<GClass374>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass374 gclass = enumerator.Current;
					if (gclass != prev.Segment)
					{
						return new GClass376(other, gclass);
					}
				}
				goto IL_66;
			}
			GClass376 result;
			return result;
		}
		IL_66:
		return null;
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x00281644 File Offset: 0x0027F844
	public void method_0(GClass374 segment)
	{
		this.Segments.Add(segment);
		segment.GroupId = this.Id;
		List<GClass374> list;
		if (!this.Dictionary_0.TryGetValue(segment.P1, out list))
		{
			list = new List<GClass374>();
			this.Dictionary_0.Add(segment.P1, list);
		}
		list.Add(segment);
		List<GClass374> list2;
		if (!this.Dictionary_0.TryGetValue(segment.P2, out list2))
		{
			list2 = new List<GClass374>();
			this.Dictionary_0.Add(segment.P2, list2);
		}
		list2.Add(segment);
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x0017A009 File Offset: 0x00178209
	public float GetTotalDist()
	{
		return this.Segments.Sum(new Func<GClass374, float>(GClass377.Class106.class106_0.method_0));
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x002816D4 File Offset: 0x0027F8D4
	public void DebugDraw(float up)
	{
		foreach (GClass374 gclass in this.Segments)
		{
			gclass.DebugDraw(Vector3.up * up);
		}
	}

	// Token: 0x04000618 RID: 1560
	[NonSerialized]
	public AIPointsCounter AipointsCounter_0;

	// Token: 0x04000619 RID: 1561
	public int Id;

	// Token: 0x0400061A RID: 1562
	public float collectedAng;

	// Token: 0x0400061B RID: 1563
	public List<GClass374> Segments = new List<GClass374>();

	// Token: 0x0400061C RID: 1564
	[NonSerialized]
	public Dictionary<NavPoint, List<GClass374>> Dictionary_0 = new Dictionary<NavPoint, List<GClass374>>();

	// Token: 0x02002213 RID: 8723
	[CompilerGenerated]
	[Serializable]
	public class Class106
	{
		// Token: 0x06010D67 RID: 68967 RVA: 0x0022F07A File Offset: 0x0022D27A
		public float method_0(GClass374 x)
		{
			return x.Magnitude;
		}

		// Token: 0x0400CFEE RID: 53230
		public static readonly GClass377.Class106 class106_0 = new GClass377.Class106();

		// Token: 0x0400CFEF RID: 53231
		public static Func<GClass374, float> func_0;
	}
}
