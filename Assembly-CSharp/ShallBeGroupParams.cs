using System;

// Token: 0x02000580 RID: 1408
public class ShallBeGroupParams
{
	// Token: 0x170007CB RID: 1995
	// (get) Token: 0x06002DAE RID: 11694 RVA: 0x0019536C File Offset: 0x0019356C
	// (set) Token: 0x06002DAF RID: 11695 RVA: 0x00195374 File Offset: 0x00193574
	public int StartCount { get; set; }

	// Token: 0x170007CC RID: 1996
	// (get) Token: 0x06002DB0 RID: 11696 RVA: 0x0019537D File Offset: 0x0019357D
	// (set) Token: 0x06002DB1 RID: 11697 RVA: 0x00195385 File Offset: 0x00193585
	public bool IsBossSetted { get; set; }

	// Token: 0x06002DB2 RID: 11698 RVA: 0x0032B570 File Offset: 0x00329770
	public ShallBeGroupParams(bool group, bool bossGroup, int groupCount = 4)
	{
		this.RemainCount = groupCount;
		this.StartCount = groupCount;
		this.Group = group;
	}

	// Token: 0x06002DB3 RID: 11699 RVA: 0x0019538E File Offset: 0x0019358E
	public void DescreaseCount()
	{
		this.RemainCount--;
	}

	// Token: 0x04002474 RID: 9332
	public bool Group;

	// Token: 0x04002475 RID: 9333
	public int RemainCount;
}
