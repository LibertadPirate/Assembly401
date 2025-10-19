using System;
using System.Collections.Generic;

// Token: 0x020000EC RID: 236
public class AICoreControllerClass
{
	// Token: 0x0600063D RID: 1597 RVA: 0x00179AB2 File Offset: 0x00177CB2
	public void AddNodeController(GClass32 aiCoreAgentM)
	{
		this.HashSet_0.Add(aiCoreAgentM);
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x00179AC1 File Offset: 0x00177CC1
	public void RemoveNodeController(GClass32 nodesController)
	{
		this.HashSet_1.Add(nodesController);
	}

	// Token: 0x0600063F RID: 1599 RVA: 0x00179AD0 File Offset: 0x00177CD0
	public HashSet<GClass32> ListAgents()
	{
		return this.HashSet_0;
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x0027F7D0 File Offset: 0x0027D9D0
	public void Update()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (this.HashSet_1.Count > 0)
		{
			foreach (GClass32 item in this.HashSet_1)
			{
				this.HashSet_0.Remove(item);
			}
		}
		foreach (GClass32 gclass in this.HashSet_0)
		{
			try
			{
				gclass.Update();
			}
			catch (Exception)
			{
				if (!this.HashSet_2.Contains(gclass) && this.Int_0 < 10)
				{
					this.HashSet_2.Add(gclass);
					this.Int_0++;
				}
			}
		}
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x00179AD8 File Offset: 0x00177CD8
	public void Stop()
	{
		this.Bool_0 = false;
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x00179AE1 File Offset: 0x00177CE1
	public void Activate()
	{
		this.Bool_0 = true;
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x00179AEA File Offset: 0x00177CEA
	public void method_0()
	{
		this.HashSet_0.Clear();
		this.HashSet_2.Clear();
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x0027F8C8 File Offset: 0x0027DAC8
	public void OnDrawGizmos()
	{
		foreach (GClass32 gclass in this.HashSet_0)
		{
			gclass.OnDrawGizmos();
		}
	}

	// Token: 0x040005EC RID: 1516
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x040005ED RID: 1517
	[NonSerialized]
	public int Int_0;

	// Token: 0x040005EE RID: 1518
	[NonSerialized]
	public HashSet<GClass32> HashSet_0 = new HashSet<GClass32>();

	// Token: 0x040005EF RID: 1519
	[NonSerialized]
	public HashSet<GClass32> HashSet_1 = new HashSet<GClass32>();

	// Token: 0x040005F0 RID: 1520
	[NonSerialized]
	public HashSet<GClass32> HashSet_2 = new HashSet<GClass32>();
}
