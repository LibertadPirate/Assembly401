using System;
using System.Collections.Generic;

// Token: 0x02001EC3 RID: 7875
public class GClass3797 : IComparer<QuestClass>
{
	// Token: 0x0600F2A4 RID: 62116 RVA: 0x0021B0B7 File Offset: 0x002192B7
	public GClass3797(bool checkNull = false)
	{
		this.Bool_0 = checkNull;
	}

	// Token: 0x0600F2A5 RID: 62117 RVA: 0x005DC860 File Offset: 0x005DAA60
	public int Compare(QuestClass x, QuestClass y)
	{
		if (this.Bool_0)
		{
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
		}
		if (x.Equals(y))
		{
			return 0;
		}
		double value;
		if (!this.Dictionary_0.TryGetValue(x.Id, out value))
		{
			ValueTuple<double, double> progress = x.Progress;
			double item = progress.Item1;
			value = progress.Item2 / item;
			this.Dictionary_0[x.Id] = value;
		}
		double num;
		if (!this.Dictionary_0.TryGetValue(y.Id, out num))
		{
			ValueTuple<double, double> progress2 = y.Progress;
			double item2 = progress2.Item1;
			num = progress2.Item2 / item2;
			this.Dictionary_0[y.Id] = num;
		}
		if (!value.ApproxEquals(num))
		{
			return value.CompareTo(num);
		}
		return x.StartTime.CompareTo(y.StartTime);
	}

	// Token: 0x0400B963 RID: 47459
	[NonSerialized]
	public Dictionary<string, double> Dictionary_0 = new Dictionary<string, double>();

	// Token: 0x0400B964 RID: 47460
	[NonSerialized]
	public bool Bool_0;
}
