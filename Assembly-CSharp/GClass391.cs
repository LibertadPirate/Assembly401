using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000129 RID: 297
public class GClass391
{
	// Token: 0x060007D7 RID: 2007 RVA: 0x00286178 File Offset: 0x00284378
	public Tuple<float, float> GetSearchRadius(int iteration)
	{
		if (iteration + 1 < this.List_2.Count)
		{
			return new Tuple<float, float>(this.List_2[iteration], this.List_2[iteration + 1]);
		}
		return new Tuple<float, float>(-1f, -1f);
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x002861C4 File Offset: 0x002843C4
	public HashSet<CustomNavigationPoint> GetNearGroups(CustomNavigationPoint[] allCoverPoints, CoverSearchData data, int recursionLevel)
	{
		if (recursionLevel == 0)
		{
			this.method_0(data);
			GClass391.GDelegate2 gdelegate = new GClass391.GDelegate2(this.method_1);
			foreach (CustomNavigationPoint customNavigationPoint in allCoverPoints)
			{
				if (!customNavigationPoint.IsSpotted && customNavigationPoint.IsFreeById(data.Bot.Id))
				{
					int num = gdelegate(customNavigationPoint, data);
					this.List_0[num].Add(customNavigationPoint);
					List<int> list_ = this.List_1;
					int index = num;
					int num2 = list_[index];
					list_[index] = num2 + 1;
				}
			}
		}
		if (recursionLevel < this.List_0.Count && recursionLevel >= 0)
		{
			int count = this.List_0[recursionLevel].Count;
			int num3 = this.List_1[recursionLevel];
			return this.List_0[recursionLevel];
		}
		if (this.HashSet_0.Count > 0)
		{
			this.HashSet_0.Clear();
		}
		return this.HashSet_0;
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x002862AC File Offset: 0x002844AC
	public void method_0(CoverSearchData data)
	{
		while (this.List_0.Count <= data.MaxIterations)
		{
			this.List_0.Add(new HashSet<CustomNavigationPoint>());
			this.List_1.Add(0);
		}
		while (this.List_2.Count <= data.MaxIterations)
		{
			this.List_2.Add(0f);
		}
		this.List_0[0].Clear();
		this.List_0[1].Clear();
		this.List_2[0] = data.MinDistSqr;
		this.List_2[1] = data.MaxDistSqr;
		float num = Mathf.Sqrt(this.List_2[1]);
		this.List_1[0] = 0;
		this.List_1[1] = 0;
		for (int i = 2; i <= data.MaxIterations; i++)
		{
			this.List_1[i] = 0;
			this.List_0[i].Clear();
			num += LocalBotSettingsProviderClass.Core.COVER_SEARCH_METERS_ADD;
			this.List_2[i] = num * num;
		}
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x002863D0 File Offset: 0x002845D0
	public int method_1(CustomNavigationPoint point, CoverSearchData data)
	{
		float sqrMagnitude = (data.CenterPos - point.Position).sqrMagnitude;
		return this.method_2(sqrMagnitude, data.MaxIterations);
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x00286404 File Offset: 0x00284604
	public int method_2(float sDist, int maxIterations)
	{
		int num = 0;
		int num2 = maxIterations;
		int num3 = 1000;
		while (num < num2 && --num3 > 0)
		{
			int num4 = (num + num2) / 2;
			if (this.List_2[num4] <= sDist && sDist <= this.List_2[num4 + 1])
			{
				return num4;
			}
			if (this.List_2[num] <= sDist && sDist <= this.List_2[num + 1])
			{
				return num;
			}
			if (this.List_2[num2 - 1] <= sDist && sDist <= this.List_2[num2])
			{
				return num2 - 1;
			}
			if (this.List_2[num + 1] <= sDist && sDist <= this.List_2[num4])
			{
				num2 = num4;
			}
			else
			{
				if (num4 <= num)
				{
					return num4;
				}
				num = num4;
			}
		}
		return num2;
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x0017A7FF File Offset: 0x001789FF
	public void Dispose()
	{
		this.List_0.Clear();
		this.List_1.Clear();
		this.List_2.Clear();
		this.HashSet_0.Clear();
	}

	// Token: 0x0400070C RID: 1804
	[NonSerialized]
	public List<HashSet<CustomNavigationPoint>> List_0 = new List<HashSet<CustomNavigationPoint>>();

	// Token: 0x0400070D RID: 1805
	[NonSerialized]
	public List<int> List_1 = new List<int>();

	// Token: 0x0400070E RID: 1806
	[NonSerialized]
	public List<float> List_2 = new List<float>();

	// Token: 0x0400070F RID: 1807
	[NonSerialized]
	public HashSet<CustomNavigationPoint> HashSet_0 = new HashSet<CustomNavigationPoint>();

	// Token: 0x02002219 RID: 8729
	// (Invoke) Token: 0x06010D72 RID: 68978
	public delegate int GDelegate2(CustomNavigationPoint point, CoverSearchData data);
}
