using System;
using System.Collections.Generic;
using EFT;

// Token: 0x020003C3 RID: 963
public class FindPlaceToShootManager : GClass429
{
	// Token: 0x06001F06 RID: 7942 RVA: 0x0018B85F File Offset: 0x00189A5F
	public FindPlaceToShootManager(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001F07 RID: 7943 RVA: 0x002F2544 File Offset: 0x002F0744
	public GClass483 Register(int dist, int minDist, float periodCheck)
	{
		GClass483 result;
		if (this.Finders.TryGetValue(dist, out result))
		{
			return result;
		}
		GClass483 gclass = new GClass483(this.BotOwner_0, dist, minDist, periodCheck);
		this.Finders.Add(dist, gclass);
		return gclass;
	}

	// Token: 0x0400165B RID: 5723
	[NonSerialized]
	public Dictionary<int, GClass483> Finders = new Dictionary<int, GClass483>();
}
