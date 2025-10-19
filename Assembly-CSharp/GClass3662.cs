using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Dialogs;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C60 RID: 7264
public class GClass3662 : GClass3651
{
	// Token: 0x0600DC0F RID: 56335 RVA: 0x00209958 File Offset: 0x00207B58
	public GClass3662(MongoID variable, int value, ECompareMethod comparator = ECompareMethod.Equal)
	{
		this.Variable = variable;
		this.Value = value;
		this.Comparator = comparator;
	}

	// Token: 0x0600DC10 RID: 56336 RVA: 0x00209975 File Offset: 0x00207B75
	public GClass3662()
	{
	}

	// Token: 0x1700262E RID: 9774
	// (get) Token: 0x0600DC11 RID: 56337 RVA: 0x0020997D File Offset: 0x00207B7D
	// (set) Token: 0x0600DC12 RID: 56338 RVA: 0x00209985 File Offset: 0x00207B85
	[JsonProperty("variableId")]
	public MongoID Variable { get; set; }

	// Token: 0x1700262F RID: 9775
	// (get) Token: 0x0600DC13 RID: 56339 RVA: 0x0020998E File Offset: 0x00207B8E
	// (set) Token: 0x0600DC14 RID: 56340 RVA: 0x00209996 File Offset: 0x00207B96
	[JsonProperty("value")]
	public int Value { get; set; }

	// Token: 0x17002630 RID: 9776
	// (get) Token: 0x0600DC15 RID: 56341 RVA: 0x0020999F File Offset: 0x00207B9F
	// (set) Token: 0x0600DC16 RID: 56342 RVA: 0x002099A7 File Offset: 0x00207BA7
	[JsonProperty("operator")]
	public ECompareMethod Comparator { get; set; }

	// Token: 0x17002631 RID: 9777
	// (get) Token: 0x0600DC17 RID: 56343 RVA: 0x002099B0 File Offset: 0x00207BB0
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.VariableValue;
		}
	}

	// Token: 0x0600DC18 RID: 56344 RVA: 0x005835C8 File Offset: 0x005817C8
	public override bool Test(GInterface460 context)
	{
		int variableValue = context.GetVariableValue(this.Variable);
		return this.Comparator.Compare((double)variableValue, (double)this.Value);
	}

	// Token: 0x0600DC19 RID: 56345 RVA: 0x005835F8 File Offset: 0x005817F8
	public override string ToString()
	{
		return string.Format("{0}: {1}, ", "Variable", this.Variable) + string.Format("{0}: {1} ", "Value", this.Value) + string.Format("{0}: {1} ", "Comparator", this.Comparator);
	}

	// Token: 0x0400A7B6 RID: 42934
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A7B7 RID: 42935
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A7B8 RID: 42936
	[CompilerGenerated]
	[NonSerialized]
	public ECompareMethod EcompareMethod_0;
}
