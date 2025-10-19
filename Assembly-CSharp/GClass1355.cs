using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000CF5 RID: 3317
public abstract class GClass1355
{
	// Token: 0x060066EF RID: 26351 RVA: 0x0042648C File Offset: 0x0042468C
	public static GClass1361 CreateMeasureTimer(string groupName, int valuesForAverageCalculation = 60)
	{
		GClass1361 gclass = new GClass1361(groupName, new GClass1353(groupName, valuesForAverageCalculation));
		GClass1355.TIME_MEASURERS.Add(gclass);
		return gclass;
	}

	// Token: 0x060066F0 RID: 26352 RVA: 0x004264B4 File Offset: 0x004246B4
	public static GClass1362 CreateValueChangeMeasurer(string groupName, int valuesForAverageCalculation = 60)
	{
		GClass1362 gclass = new GClass1362(groupName, new GClass1353(groupName, valuesForAverageCalculation));
		GClass1355.VALUE_CHANGES.Add(gclass);
		return gclass;
	}

	// Token: 0x060066F1 RID: 26353 RVA: 0x004264DC File Offset: 0x004246DC
	public static GClass1359 CreateDiagnosticsCounter(string groupName, int valuesForAverageCalculation = 60)
	{
		GClass1359 gclass = new GClass1359(groupName, new GClass1353(groupName, valuesForAverageCalculation));
		GClass1355.COUNTERS.Add(gclass);
		return gclass;
	}

	// Token: 0x060066F2 RID: 26354 RVA: 0x00426504 File Offset: 0x00424704
	public static GClass1361 GetTimeMeasurer(string groupName)
	{
		GClass1355.Class910 @class = new GClass1355.Class910();
		@class.groupName = groupName;
		return GClass1355.TIME_MEASURERS.Find(new Predicate<GClass1361>(@class.method_0));
	}

	// Token: 0x060066F3 RID: 26355 RVA: 0x00426534 File Offset: 0x00424734
	public static GClass1359 GetIncrementalMeasurer(string groupName)
	{
		GClass1355.Class911 @class = new GClass1355.Class911();
		@class.groupName = groupName;
		return GClass1355.COUNTERS.Find(new Predicate<GClass1359>(@class.method_0));
	}

	// Token: 0x060066F4 RID: 26356 RVA: 0x00426564 File Offset: 0x00424764
	public static GClass1354 CreateAvgMeasurer(string groupName, int valuesForAverageCalculation = 60)
	{
		GClass1354 gclass = new GClass1354(groupName, new GClass1353(groupName, valuesForAverageCalculation));
		GClass1355.AVGS.Add(gclass);
		return gclass;
	}

	// Token: 0x060066F5 RID: 26357 RVA: 0x0042658C File Offset: 0x0042478C
	public static GClass1360 CreateMaxMeasurer(string groupName, int valuesForAverageCalculation = 60)
	{
		GClass1360 gclass = new GClass1360(groupName, new GClass1353(groupName, valuesForAverageCalculation));
		GClass1355.MAXS.Add(gclass);
		return gclass;
	}

	// Token: 0x04005A54 RID: 23124
	public static readonly List<GClass1361> TIME_MEASURERS = new List<GClass1361>(100);

	// Token: 0x04005A55 RID: 23125
	public static readonly List<GClass1359> COUNTERS = new List<GClass1359>(100);

	// Token: 0x04005A56 RID: 23126
	public static readonly List<GClass1362> VALUE_CHANGES = new List<GClass1362>(100);

	// Token: 0x04005A57 RID: 23127
	public static readonly List<GClass1354> AVGS = new List<GClass1354>(100);

	// Token: 0x04005A58 RID: 23128
	public static readonly List<GClass1360> MAXS = new List<GClass1360>(100);

	// Token: 0x02002775 RID: 10101
	[CompilerGenerated]
	public class Class910
	{
		// Token: 0x06011C8D RID: 72845 RVA: 0x0023918B File Offset: 0x0023738B
		public bool method_0(GClass1361 x)
		{
			return x.GroupName == this.groupName;
		}

		// Token: 0x0400E4EB RID: 58603
		public string groupName;
	}

	// Token: 0x02002776 RID: 10102
	[CompilerGenerated]
	public class Class911
	{
		// Token: 0x06011C8F RID: 72847 RVA: 0x002391A6 File Offset: 0x002373A6
		public bool method_0(GClass1359 x)
		{
			return x.GroupName == this.groupName;
		}

		// Token: 0x0400E4EC RID: 58604
		public string groupName;
	}
}
