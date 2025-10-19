using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x020000DF RID: 223
public abstract class GClass21
{
	// Token: 0x060005E6 RID: 1510 RVA: 0x0017961D File Offset: 0x0017781D
	static GClass21()
	{
		GClass21.Init(60);
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x00179630 File Offset: 0x00177830
	public static void Init(int avgCount)
	{
		GClass21.Gclass17_0 = new GClass17(avgCount);
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0017963D File Offset: 0x0017783D
	[Conditional("UNITY_EDITOR")]
	public static void StartDiff(string name, double value)
	{
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x0017963F File Offset: 0x0017783F
	[Conditional("UNITY_EDITOR")]
	public static void FinishDiff(string name, double value)
	{
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x00179641 File Offset: 0x00177841
	[Conditional("UNITY_EDITOR")]
	public static void OnFrameEnd()
	{
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x00179643 File Offset: 0x00177843
	public static string AVGStats()
	{
		return GClass21.Gclass17_0.AVGStats();
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x0017964F File Offset: 0x0017784F
	public static string LastValues()
	{
		return GClass21.Gclass17_0.LastValues();
	}

	// Token: 0x040005B4 RID: 1460
	[NonSerialized]
	public static GClass17 Gclass17_0;

	// Token: 0x040005B5 RID: 1461
	[NonSerialized]
	public static HashSet<string> HashSet_0 = new HashSet<string>();
}
