using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000DD RID: 221
public class GClass17
{
	// Token: 0x060005D6 RID: 1494 RVA: 0x001795A8 File Offset: 0x001777A8
	public GClass17(int measureForAVG)
	{
		this.Int_0 = measureForAVG;
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x001795C2 File Offset: 0x001777C2
	public void StartDiff(string name, double value)
	{
		this.method_0(name).StartDiff(value);
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x001795D1 File Offset: 0x001777D1
	public void FinishDiff(string name, double value)
	{
		this.method_0(name).FinishDiff(value);
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x0027EF4C File Offset: 0x0027D14C
	public GClass17.GClass18 method_0(string name)
	{
		GClass17.GClass18 gclass;
		if (!this.Dictionary_0.TryGetValue(name, out gclass))
		{
			gclass = new GClass17.GClass18(name, this.Int_0);
			this.Dictionary_0[name] = gclass;
		}
		return gclass;
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x0027EF84 File Offset: 0x0027D184
	public string AVGStats()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (GClass17.GClass18 gclass in this.Dictionary_0.Values)
		{
			stringBuilder.AppendFormat("{0}: {1}\n", gclass.Name, gclass.AVG());
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x0027F000 File Offset: 0x0027D200
	public string LastValues()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (GClass17.GClass18 gclass in this.Dictionary_0.Values)
		{
			stringBuilder.AppendFormat("{0}: {1}\n", gclass.Name, gclass.LastValue());
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x001795E0 File Offset: 0x001777E0
	public Dictionary<string, GClass17.GClass18> GetCounters()
	{
		return this.Dictionary_0;
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x001795E8 File Offset: 0x001777E8
	public void Clear()
	{
		this.Dictionary_0.Clear();
	}

	// Token: 0x040005AF RID: 1455
	[NonSerialized]
	public int Int_0;

	// Token: 0x040005B0 RID: 1456
	[NonSerialized]
	public Dictionary<string, GClass17.GClass18> Dictionary_0 = new Dictionary<string, GClass17.GClass18>();

	// Token: 0x0200220C RID: 8716
	public class GClass18
	{
		// Token: 0x17002CB0 RID: 11440
		// (get) Token: 0x06010D4F RID: 68943 RVA: 0x0022EF0A File Offset: 0x0022D10A
		// (set) Token: 0x06010D50 RID: 68944 RVA: 0x0022EF12 File Offset: 0x0022D112
		public string Name { get; set; }

		// Token: 0x06010D51 RID: 68945 RVA: 0x0022EF1B File Offset: 0x0022D11B
		public GClass18(string name, int measureForAVG)
		{
			this.Name = name;
			this.Double_1 = new double[measureForAVG];
		}

		// Token: 0x06010D52 RID: 68946 RVA: 0x0022EF36 File Offset: 0x0022D136
		public void Add(double value)
		{
			this.Int_0 = (this.Int_0 + 1) % this.Double_1.Length;
			this.Double_1[this.Int_0] = value;
		}

		// Token: 0x06010D53 RID: 68947 RVA: 0x0022EF5D File Offset: 0x0022D15D
		public void StartDiff(double value)
		{
			this.Double_0 = value;
		}

		// Token: 0x06010D54 RID: 68948 RVA: 0x0022EF66 File Offset: 0x0022D166
		public void FinishDiff(double value)
		{
			this.Add(value - this.Double_0);
		}

		// Token: 0x06010D55 RID: 68949 RVA: 0x0064452C File Offset: 0x0064272C
		public double AVG()
		{
			double num = 0.0;
			if (this.Double_1.Length == 0)
			{
				return num;
			}
			foreach (double num2 in this.Double_1)
			{
				num += num2;
			}
			return num / (double)this.Double_1.Length;
		}

		// Token: 0x06010D56 RID: 68950 RVA: 0x0022EF76 File Offset: 0x0022D176
		public double LastValue()
		{
			return this.Double_1[this.Int_0];
		}

		// Token: 0x0400CFDB RID: 53211
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;

		// Token: 0x0400CFDC RID: 53212
		[NonSerialized]
		public double Double_0;

		// Token: 0x0400CFDD RID: 53213
		[NonSerialized]
		public double[] Double_1;

		// Token: 0x0400CFDE RID: 53214
		[NonSerialized]
		public int Int_0;
	}
}
