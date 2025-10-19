using System;

// Token: 0x02001018 RID: 4120
public class TransitDataClass
{
	// Token: 0x06007FAA RID: 32682 RVA: 0x001CD013 File Offset: 0x001CB213
	public TransitDataClass(string raidId, int count, string[] maps, bool events)
	{
		this.raidId = raidId;
		this.count = count;
		this.maps = maps;
		this.events = events;
	}

	// Token: 0x04006BE9 RID: 27625
	public string raidId;

	// Token: 0x04006BEA RID: 27626
	public int count;

	// Token: 0x04006BEB RID: 27627
	public string[] maps;

	// Token: 0x04006BEC RID: 27628
	public bool events;
}
