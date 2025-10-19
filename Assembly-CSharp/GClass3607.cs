using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C22 RID: 7202
public class GClass3607 : GClass3606
{
	// Token: 0x17002592 RID: 9618
	// (get) Token: 0x0600DA66 RID: 55910 RVA: 0x002088FA File Offset: 0x00206AFA
	// (set) Token: 0x0600DA67 RID: 55911 RVA: 0x00208902 File Offset: 0x00206B02
	[JsonProperty("variableId")]
	public MongoID Variable { get; set; }

	// Token: 0x17002593 RID: 9619
	// (get) Token: 0x0600DA68 RID: 55912 RVA: 0x0020890B File Offset: 0x00206B0B
	// (set) Token: 0x0600DA69 RID: 55913 RVA: 0x00208913 File Offset: 0x00206B13
	[JsonProperty("value")]
	public int Value { get; set; }

	// Token: 0x17002594 RID: 9620
	// (get) Token: 0x0600DA6A RID: 55914 RVA: 0x0020891C File Offset: 0x00206B1C
	// (set) Token: 0x0600DA6B RID: 55915 RVA: 0x00208924 File Offset: 0x00206B24
	[JsonProperty("operator")]
	public ECompareMethod CompareMethod { get; set; } = ECompareMethod.Equal;

	// Token: 0x17002595 RID: 9621
	// (get) Token: 0x0600DA6C RID: 55916 RVA: 0x0020892D File Offset: 0x00206B2D
	public override GClass3606.EConditionType Type
	{
		get
		{
			return GClass3606.EConditionType.VariableValue;
		}
	}

	// Token: 0x0600DA6D RID: 55917 RVA: 0x00208930 File Offset: 0x00206B30
	public override GClass3651 ToDialogCondition()
	{
		return new GClass3662(this.Variable, this.Value, this.CompareMethod);
	}

	// Token: 0x0400A725 RID: 42789
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A726 RID: 42790
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A727 RID: 42791
	[CompilerGenerated]
	[NonSerialized]
	public ECompareMethod EcompareMethod_0;
}
