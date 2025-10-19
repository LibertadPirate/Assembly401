using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C4D RID: 7245
public class GClass3647 : GClass3629
{
	// Token: 0x0600DB8F RID: 56207 RVA: 0x002093D9 File Offset: 0x002075D9
	[JsonConstructor]
	public GClass3647()
	{
	}

	// Token: 0x0600DB90 RID: 56208 RVA: 0x002093E1 File Offset: 0x002075E1
	public GClass3647(GClass3647.GClass3650 variable)
	{
		this.Gclass3650_0 = variable;
		this.MongoID_1 = variable.VariableId;
		this.Int_0 = variable.Value;
		this.EsaveStateType_0 = variable.Storage;
	}

	// Token: 0x170025FF RID: 9727
	// (get) Token: 0x0600DB91 RID: 56209 RVA: 0x005830E8 File Offset: 0x005812E8
	public GClass3647.GClass3650 Variable
	{
		get
		{
			GClass3647.GClass3650 result;
			if ((result = this.Gclass3650_0) == null)
			{
				result = (this.Gclass3650_0 = new GClass3647.GClass3650(this.MongoID_1, this.Int_0, this.EsaveStateType_0));
			}
			return result;
		}
	}

	// Token: 0x17002600 RID: 9728
	// (get) Token: 0x0600DB92 RID: 56210 RVA: 0x00209414 File Offset: 0x00207614
	public override bool Queued
	{
		get
		{
			return this.Variable.Storage != GClass3666.ESaveStateType.Profile;
		}
	}

	// Token: 0x17002601 RID: 9729
	// (get) Token: 0x0600DB93 RID: 56211 RVA: 0x00209427 File Offset: 0x00207627
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.SetVariable;
		}
	}

	// Token: 0x0600DB94 RID: 56212 RVA: 0x0020942A File Offset: 0x0020762A
	public override string ToString()
	{
		return string.Format("{0}: {1}", "Variable", this.Variable);
	}

	// Token: 0x0400A78F RID: 42895
	[JsonProperty("variableId")]
	public MongoID MongoID_1;

	// Token: 0x0400A790 RID: 42896
	[JsonProperty("value")]
	public int Int_0;

	// Token: 0x0400A791 RID: 42897
	[JsonProperty("saveScope")]
	public GClass3666.ESaveStateType EsaveStateType_0;

	// Token: 0x0400A792 RID: 42898
	[NonSerialized]
	public GClass3647.GClass3650 Gclass3650_0;

	// Token: 0x02003306 RID: 13062
	public class GClass3650
	{
		// Token: 0x17003318 RID: 13080
		// (get) Token: 0x060146D7 RID: 83671 RVA: 0x00255F6B File Offset: 0x0025416B
		// (set) Token: 0x060146D8 RID: 83672 RVA: 0x00255F73 File Offset: 0x00254173
		[JsonProperty("variableId")]
		public MongoID VariableId { get; set; }

		// Token: 0x17003319 RID: 13081
		// (get) Token: 0x060146D9 RID: 83673 RVA: 0x00255F7C File Offset: 0x0025417C
		// (set) Token: 0x060146DA RID: 83674 RVA: 0x00255F84 File Offset: 0x00254184
		[JsonProperty("value")]
		public int Value { get; set; }

		// Token: 0x1700331A RID: 13082
		// (get) Token: 0x060146DB RID: 83675 RVA: 0x00255F8D File Offset: 0x0025418D
		// (set) Token: 0x060146DC RID: 83676 RVA: 0x00255F95 File Offset: 0x00254195
		[JsonProperty("saveScope")]
		public GClass3666.ESaveStateType Storage { get; set; }

		// Token: 0x060146DD RID: 83677 RVA: 0x00255F9E File Offset: 0x0025419E
		[JsonConstructor]
		public GClass3650([JsonProperty("variableId")] MongoID variableId, [JsonProperty("value")] int value, [JsonProperty("saveScope")] GClass3666.ESaveStateType storage = GClass3666.ESaveStateType.Dialog)
		{
			this.VariableId = variableId;
			this.Value = value;
			this.Storage = storage;
		}

		// Token: 0x060146DE RID: 83678 RVA: 0x00255FBB File Offset: 0x002541BB
		public void Deconstruct(out MongoID variable, out int value, out GClass3666.ESaveStateType type)
		{
			variable = this.VariableId;
			value = this.Value;
			type = this.Storage;
		}

		// Token: 0x060146DF RID: 83679 RVA: 0x006ECC30 File Offset: 0x006EAE30
		public override string ToString()
		{
			return string.Format("{0}: {1}, \n{2}: {3}, \n{4}: {5}", new object[]
			{
				"VariableId",
				this.VariableId,
				"Value",
				this.Value,
				"Storage",
				this.Storage
			});
		}

		// Token: 0x04011120 RID: 69920
		[CompilerGenerated]
		[NonSerialized]
		public MongoID MongoID_0;

		// Token: 0x04011121 RID: 69921
		[CompilerGenerated]
		[NonSerialized]
		public int Int_0;

		// Token: 0x04011122 RID: 69922
		[CompilerGenerated]
		[NonSerialized]
		public GClass3666.ESaveStateType EsaveStateType_0;
	}
}
