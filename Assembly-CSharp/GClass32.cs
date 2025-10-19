using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x020000EB RID: 235
public abstract class GClass32
{
	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x0600061C RID: 1564 RVA: 0x00179968 File Offset: 0x00177B68
	public string Name { get; }

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x0600061D RID: 1565 RVA: 0x00179970 File Offset: 0x00177B70
	// (set) Token: 0x0600061E RID: 1566 RVA: 0x00179978 File Offset: 0x00177B78
	public int NodeSame { get; set; }

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x0600061F RID: 1567 RVA: 0x00179981 File Offset: 0x00177B81
	// (set) Token: 0x06000620 RID: 1568 RVA: 0x00179989 File Offset: 0x00177B89
	public int ReasonSame { get; set; }

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x06000621 RID: 1569 RVA: 0x00179992 File Offset: 0x00177B92
	// (set) Token: 0x06000622 RID: 1570 RVA: 0x0017999A File Offset: 0x00177B9A
	public float LastPeriod { get; set; }

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x06000623 RID: 1571 RVA: 0x001799A3 File Offset: 0x00177BA3
	// (set) Token: 0x06000624 RID: 1572 RVA: 0x001799AB File Offset: 0x00177BAB
	public string LastNode { get; set; }

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x06000625 RID: 1573 RVA: 0x001799B4 File Offset: 0x00177BB4
	// (set) Token: 0x06000626 RID: 1574 RVA: 0x001799BC File Offset: 0x00177BBC
	public string PrevNode { get; set; }

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x06000627 RID: 1575 RVA: 0x001799C5 File Offset: 0x00177BC5
	// (set) Token: 0x06000628 RID: 1576 RVA: 0x001799CD File Offset: 0x00177BCD
	public string EndReason { get; set; }

	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x06000629 RID: 1577 RVA: 0x001799D6 File Offset: 0x00177BD6
	// (set) Token: 0x0600062A RID: 1578 RVA: 0x001799DE File Offset: 0x00177BDE
	public string LastReason { get; set; }

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x0600062B RID: 1579 RVA: 0x001799E7 File Offset: 0x00177BE7
	// (set) Token: 0x0600062C RID: 1580 RVA: 0x001799EF File Offset: 0x00177BEF
	public string UsingLayer { get; set; }

	// Token: 0x0600062D RID: 1581 RVA: 0x001799F8 File Offset: 0x00177BF8
	public GClass32(string name)
	{
		this.Name = name;
	}

	// Token: 0x0600062E RID: 1582
	public abstract string GetCustomData();

	// Token: 0x0600062F RID: 1583 RVA: 0x00179A2B File Offset: 0x00177C2B
	public bool IsProblem()
	{
		return this.NodeSame > 10 || this.ReasonSame > 10;
	}

	// Token: 0x06000630 RID: 1584 RVA: 0x00179A43 File Offset: 0x00177C43
	public int NodeRepeats()
	{
		if (this.IsProblem())
		{
			return this.NodeSame;
		}
		return -1;
	}

	// Token: 0x06000631 RID: 1585
	public abstract void Update();

	// Token: 0x06000632 RID: 1586 RVA: 0x00179A55 File Offset: 0x00177C55
	public List<GStruct9> GetAllLAyersName()
	{
		return this.List_0;
	}

	// Token: 0x06000633 RID: 1587 RVA: 0x00179A5D File Offset: 0x00177C5D
	public virtual void OnDrawGizmos()
	{
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x0027F69C File Offset: 0x0027D89C
	public void AddLayer(int id, string name, int priority)
	{
		GStruct9 layer = new GStruct9
		{
			id = id,
			Name = name,
			Priority = priority
		};
		this.method_4(layer);
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x00179A5F File Offset: 0x00177C5F
	public void ActivateLayer(string layer)
	{
		this.HashSet_0.Add(layer);
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x00179A6E File Offset: 0x00177C6E
	public bool IsLayerActive(string layer)
	{
		return this.HashSet_0.Contains(layer);
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x00179A7C File Offset: 0x00177C7C
	public void Deactivate(string name)
	{
		this.method_0(name);
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x00179A85 File Offset: 0x00177C85
	public void method_0(string layer)
	{
		this.HashSet_0.Remove(layer);
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x00179A94 File Offset: 0x00177C94
	public void method_1(string endReason)
	{
		this.PrevNode = this.LastNode;
		this.EndReason = endReason;
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x0027F6D4 File Offset: 0x0027D8D4
	public void method_2(string lastNode, string lastReason, float time)
	{
		if (lastNode != null && lastNode.Equals(this.LastNode))
		{
			int num = this.NodeSame;
			this.NodeSame = num + 1;
			if (this.Bool_0)
			{
				this.Bool_0 = false;
			}
		}
		else
		{
			this.NodeSame = 0;
			this.Bool_0 = true;
		}
		if (lastReason != null && lastReason.Equals(this.LastReason))
		{
			int num = this.ReasonSame;
			this.ReasonSame = num + 1;
			if (this.Bool_1)
			{
				this.Bool_1 = false;
			}
		}
		else
		{
			this.Bool_1 = true;
			this.ReasonSame = 0;
		}
		this.LastPeriod = time;
		this.LastNode = lastNode;
		this.LastReason = lastReason;
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x00179AA9 File Offset: 0x00177CA9
	public void method_3(string activeLayer)
	{
		this.UsingLayer = activeLayer;
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x0027F778 File Offset: 0x0027D978
	public void method_4(GStruct9 layer)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			GStruct9 gstruct = this.List_0[i];
			if (layer.Priority > gstruct.Priority)
			{
				this.List_0.Insert(i, layer);
				return;
			}
		}
		this.List_0.Add(layer);
	}

	// Token: 0x040005DF RID: 1503
	[NonSerialized]
	public List<GStruct9> List_0 = new List<GStruct9>();

	// Token: 0x040005E0 RID: 1504
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x040005E1 RID: 1505
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x040005E2 RID: 1506
	[NonSerialized]
	public bool Bool_1 = true;

	// Token: 0x040005E3 RID: 1507
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040005E4 RID: 1508
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040005E5 RID: 1509
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x040005E6 RID: 1510
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x040005E7 RID: 1511
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x040005E8 RID: 1512
	[CompilerGenerated]
	[NonSerialized]
	public string String_2;

	// Token: 0x040005E9 RID: 1513
	[CompilerGenerated]
	[NonSerialized]
	public string String_3;

	// Token: 0x040005EA RID: 1514
	[CompilerGenerated]
	[NonSerialized]
	public string String_4;

	// Token: 0x040005EB RID: 1515
	[CompilerGenerated]
	[NonSerialized]
	public string String_5;
}
