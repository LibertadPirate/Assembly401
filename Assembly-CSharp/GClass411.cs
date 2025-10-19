using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000206 RID: 518
public class GClass411
{
	// Token: 0x06000C50 RID: 3152 RVA: 0x0017DCD8 File Offset: 0x0017BED8
	public GClass411(AICoversData data)
	{
		this.AicoversData_0 = data;
	}

	// Token: 0x06000C51 RID: 3153 RVA: 0x00299178 File Offset: 0x00297378
	public void PreCache(int preCacheCount)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		for (int i = 0; i < preCacheCount; i++)
		{
			List<CustomNavigationPoint> value = this.method_0(i);
			this.Dictionary_0.Add(i, value);
		}
		stopwatch.Stop();
	}

	// Token: 0x06000C52 RID: 3154 RVA: 0x002991B8 File Offset: 0x002973B8
	public List<CustomNavigationPoint> method_0(int botId)
	{
		List<CustomNavigationPoint> list = new List<CustomNavigationPoint>();
		foreach (GroupPoint groupPoint in this.AicoversData_0.Points)
		{
			list.Add(groupPoint.CreateCustomNavigationPoint(botId));
		}
		foreach (GroupPoint groupPoint2 in this.AicoversData_0.AIManualPointsHolder.ManualPoints)
		{
			list.Add(groupPoint2.CreateCustomNavigationPoint(botId));
		}
		return list;
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x00299274 File Offset: 0x00297474
	public List<CustomNavigationPoint> GetCovers(int botId)
	{
		List<CustomNavigationPoint> result;
		if (this.Dictionary_0.TryGetValue(botId, out result))
		{
			return result;
		}
		return this.method_0(botId);
	}

	// Token: 0x04000ACC RID: 2764
	[NonSerialized]
	public AICoversData AicoversData_0;

	// Token: 0x04000ACD RID: 2765
	[NonSerialized]
	public Dictionary<int, List<CustomNavigationPoint>> Dictionary_0 = new Dictionary<int, List<CustomNavigationPoint>>();
}
