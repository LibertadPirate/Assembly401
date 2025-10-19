using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000DE RID: 222
public class GClass19
{
	// Token: 0x060005DE RID: 1502 RVA: 0x001795F5 File Offset: 0x001777F5
	public GClass19.GClass20 StartDiff(string name, double value, GClass19.GClass20 parent = null)
	{
		GClass19.GClass20 counter = this.GetCounter(name);
		counter.StartDiff(value, parent);
		return counter;
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x00179606 File Offset: 0x00177806
	public void FinishDiff(string name, double value)
	{
		this.GetCounter(name).FinishDiff(value);
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x0027F07C File Offset: 0x0027D27C
	public GClass19.GClass20 GetCounter(string name)
	{
		GClass19.GClass20 gclass;
		if (!this.Dictionary_0.TryGetValue(name, out gclass))
		{
			gclass = this.Gclass835_0.Withdraw();
			gclass.Init(name);
			this.Dictionary_0[name] = gclass;
		}
		return gclass;
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x0027F0BC File Offset: 0x0027D2BC
	public string GetReport(bool fullName = true)
	{
		this.StringBuilder_0.Clear();
		foreach (GClass19.GClass20 gclass in this.Dictionary_0.Values)
		{
			if (gclass.IsValidResultValue)
			{
				this.StringBuilder_0.AppendFormat("{0}: {1:0.##}\n", fullName ? gclass.GetFullName() : gclass.Name, gclass.Result);
			}
		}
		return this.StringBuilder_0.ToString();
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x0027F15C File Offset: 0x0027D35C
	public void Reset()
	{
		Dictionary<string, GClass19.GClass20>.Enumerator enumerator = this.Dictionary_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, GClass19.GClass20> keyValuePair = enumerator.Current;
			keyValuePair.Value.Reset();
		}
		enumerator.Dispose();
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x0027F19C File Offset: 0x0027D39C
	public void Clear()
	{
		Dictionary<string, GClass19.GClass20>.Enumerator enumerator = this.Dictionary_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			GClass835<GClass19.GClass20> gclass835_ = this.Gclass835_0;
			KeyValuePair<string, GClass19.GClass20> keyValuePair = enumerator.Current;
			gclass835_.Return(keyValuePair.Value);
		}
		enumerator.Dispose();
		this.Dictionary_0.Clear();
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x00179615 File Offset: 0x00177815
	public Dictionary<string, GClass19.GClass20> GetCounters()
	{
		return this.Dictionary_0;
	}

	// Token: 0x040005B1 RID: 1457
	[NonSerialized]
	public GClass835<GClass19.GClass20> Gclass835_0 = new GClass835<GClass19.GClass20>(1000, new Func<GClass19.GClass20>(GClass19.Class98.class98_0.method_0), null, null);

	// Token: 0x040005B2 RID: 1458
	[NonSerialized]
	public Dictionary<string, GClass19.GClass20> Dictionary_0 = new Dictionary<string, GClass19.GClass20>();

	// Token: 0x040005B3 RID: 1459
	[NonSerialized]
	public StringBuilder StringBuilder_0 = new StringBuilder();

	// Token: 0x0200220D RID: 8717
	public class GClass20
	{
		// Token: 0x06010D57 RID: 68951 RVA: 0x0022EF85 File Offset: 0x0022D185
		public void Init(string name)
		{
			this.Name = name;
			this.Reset();
		}

		// Token: 0x06010D58 RID: 68952 RVA: 0x0022EF94 File Offset: 0x0022D194
		public void StartDiff(double value, GClass19.GClass20 parent = null)
		{
			this.Double_0 = value;
			this.Parent = parent;
			this.IsInProgress = true;
			this.IsValidResultValue = false;
		}

		// Token: 0x06010D59 RID: 68953 RVA: 0x0022EFB2 File Offset: 0x0022D1B2
		public void FinishDiff(double value)
		{
			this.Result = value - this.Double_0;
			this.IsInProgress = false;
			this.IsValidResultValue = true;
		}

		// Token: 0x06010D5A RID: 68954 RVA: 0x0022EFD0 File Offset: 0x0022D1D0
		public void Reset()
		{
			this.Double_0 = 0.0;
			this.Result = 0.0;
			this.Parent = null;
			this.IsInProgress = false;
			this.IsValidResultValue = false;
		}

		// Token: 0x06010D5B RID: 68955 RVA: 0x00644578 File Offset: 0x00642778
		public string GetFullName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.Name);
			GClass19.GClass20 gclass = this;
			while (gclass.Parent != null)
			{
				gclass = gclass.Parent;
				stringBuilder.Insert(0, gclass.Name + ".");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400CFDF RID: 53215
		public string Name;

		// Token: 0x0400CFE0 RID: 53216
		public double Result;

		// Token: 0x0400CFE1 RID: 53217
		public GClass19.GClass20 Parent;

		// Token: 0x0400CFE2 RID: 53218
		[NonSerialized]
		public double Double_0;

		// Token: 0x0400CFE3 RID: 53219
		public bool IsInProgress;

		// Token: 0x0400CFE4 RID: 53220
		public bool IsValidResultValue;
	}

	// Token: 0x0200220E RID: 8718
	[CompilerGenerated]
	[Serializable]
	public class Class98
	{
		// Token: 0x06010D5F RID: 68959 RVA: 0x0022F021 File Offset: 0x0022D221
		public GClass19.GClass20 method_0()
		{
			return new GClass19.GClass20();
		}

		// Token: 0x0400CFE5 RID: 53221
		public static readonly GClass19.Class98 class98_0 = new GClass19.Class98();

		// Token: 0x0400CFE6 RID: 53222
		public static Func<GClass19.GClass20> func_0;
	}
}
