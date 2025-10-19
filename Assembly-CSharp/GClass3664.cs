using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C5D RID: 7261
public class GClass3664
{
	// Token: 0x0600DBF1 RID: 56305 RVA: 0x0020981F File Offset: 0x00207A1F
	public GClass3664(MongoID variableName, uint testValue, uint maxValue)
	{
		this.VariableName = variableName;
		this.StartValue = testValue;
		this.EndValue = testValue;
		this.MaxValue = maxValue;
	}

	// Token: 0x0600DBF2 RID: 56306 RVA: 0x00209843 File Offset: 0x00207A43
	public GClass3664(MongoID variableName, uint startValue, uint endValue, uint maxValue)
	{
		this.VariableName = variableName;
		this.StartValue = startValue;
		this.EndValue = endValue;
		this.MaxValue = maxValue;
	}

	// Token: 0x0600DBF3 RID: 56307 RVA: 0x00209868 File Offset: 0x00207A68
	public GClass3664()
	{
	}

	// Token: 0x17002624 RID: 9764
	// (get) Token: 0x0600DBF4 RID: 56308 RVA: 0x00209870 File Offset: 0x00207A70
	// (set) Token: 0x0600DBF5 RID: 56309 RVA: 0x00209878 File Offset: 0x00207A78
	[JsonProperty("VariableName")]
	public MongoID VariableName { get; set; }

	// Token: 0x17002625 RID: 9765
	// (get) Token: 0x0600DBF6 RID: 56310 RVA: 0x00209881 File Offset: 0x00207A81
	// (set) Token: 0x0600DBF7 RID: 56311 RVA: 0x00209889 File Offset: 0x00207A89
	[JsonProperty("StartValue")]
	public uint StartValue { get; set; }

	// Token: 0x17002626 RID: 9766
	// (get) Token: 0x0600DBF8 RID: 56312 RVA: 0x00209892 File Offset: 0x00207A92
	// (set) Token: 0x0600DBF9 RID: 56313 RVA: 0x0020989A File Offset: 0x00207A9A
	[JsonProperty("EndValue")]
	public uint EndValue { get; set; }

	// Token: 0x17002627 RID: 9767
	// (get) Token: 0x0600DBFA RID: 56314 RVA: 0x002098A3 File Offset: 0x00207AA3
	// (set) Token: 0x0600DBFB RID: 56315 RVA: 0x002098AB File Offset: 0x00207AAB
	[JsonProperty("MaxValue")]
	public uint MaxValue { get; set; }

	// Token: 0x0600DBFC RID: 56316 RVA: 0x0058348C File Offset: 0x0058168C
	public bool Test(GInterface460 context)
	{
		int randomValue = context.GetRandomValue(this);
		return (long)randomValue >= (long)((ulong)this.StartValue) && (long)randomValue < (long)((ulong)this.EndValue);
	}

	// Token: 0x0600DBFD RID: 56317 RVA: 0x005834BC File Offset: 0x005816BC
	public override string ToString()
	{
		return string.Format("{0}: {1} ", "VariableName", this.VariableName) + string.Format("{0}: {1} ", "StartValue", this.StartValue) + string.Format("{0}: {1} ", "EndValue", this.EndValue);
	}

	// Token: 0x0400A7AE RID: 42926
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A7AF RID: 42927
	[CompilerGenerated]
	[NonSerialized]
	public uint Uint_0;

	// Token: 0x0400A7B0 RID: 42928
	[CompilerGenerated]
	[NonSerialized]
	public uint Uint_1;

	// Token: 0x0400A7B1 RID: 42929
	[CompilerGenerated]
	[NonSerialized]
	public uint Uint_2;
}
