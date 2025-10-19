using System;
using System.Collections.Generic;

// Token: 0x020004D8 RID: 1240
public class GClass631
{
	// Token: 0x0600296A RID: 10602 RVA: 0x0031C67C File Offset: 0x0031A87C
	public GClass631()
	{
		int num = 0;
		foreach (float dist in BotPersonalStats.DISTANCES)
		{
			GClass630 gclass = new GClass630();
			this.stat.Add(num, gclass);
			gclass.Dist = dist;
			num++;
		}
	}

	// Token: 0x0600296B RID: 10603 RVA: 0x0031C6D8 File Offset: 0x0031A8D8
	public void AddGainSIght(float d, float seenCoef)
	{
		int index = BotPersonalStats.GetIndex(d);
		GClass630 gclass;
		if (this.stat.TryGetValue(index, out gclass))
		{
			gclass.Times++;
			float midCoef = (gclass.MidCoef * (float)(gclass.Times - 1) + seenCoef) / (float)gclass.Times;
			gclass.MidCoef = midCoef;
		}
	}

	// Token: 0x040020E6 RID: 8422
	public Dictionary<int, GClass630> stat = new Dictionary<int, GClass630>();
}
