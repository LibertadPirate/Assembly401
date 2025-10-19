using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001B2B RID: 6955
public class GClass3499 : GClass3475<GClass3444>
{
	// Token: 0x0600D32B RID: 54059 RVA: 0x0020395D File Offset: 0x00201B5D
	public GClass3499(ushort id, TraderControllerClass controller, GClass3444 setVariableResult) : base(id, controller, setVariableResult)
	{
		this.Gclass3444_0 = setVariableResult;
		this.MongoID_1 = setVariableResult.VariableId;
		this.Int_0 = setVariableResult.Value;
	}

	// Token: 0x0600D32C RID: 54060 RVA: 0x00203987 File Offset: 0x00201B87
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D32D RID: 54061 RVA: 0x00203994 File Offset: 0x00201B94
	public override void Dispose()
	{
		base.Dispose();
		if (base.Status != EOperationStatus.Succeeded)
		{
			return;
		}
		this.Gclass3444_0.ProfileVariables.SetVariableValue(this.MongoID_1, this.Int_0);
	}

	// Token: 0x0600D32E RID: 54062 RVA: 0x002039C2 File Offset: 0x00201BC2
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1980
		{
			Operation = this,
			VariableId = this.MongoID_1,
			Value = this.Int_0
		};
	}

	// Token: 0x0600D32F RID: 54063 RVA: 0x002039E8 File Offset: 0x00201BE8
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3499.SetVariableCommand(new List<GClass3649>
		{
			new GClass3649(this.MongoID_1, this.Int_0)
		}, false)
		{
			FromOwner = base.method_2(ownerId)
		};
	}

	// Token: 0x0400A337 RID: 41783
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A338 RID: 41784
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A339 RID: 41785
	[NonSerialized]
	public GClass3444 Gclass3444_0;

	// Token: 0x02003223 RID: 12835
	[Serializable]
	public class SetVariableCommand : GClass3472
	{
		// Token: 0x1700329E RID: 12958
		// (get) Token: 0x060143A2 RID: 82850 RVA: 0x00254039 File Offset: 0x00252239
		public override bool Queued
		{
			get
			{
				return this.Queued_1;
			}
		}

		// Token: 0x060143A3 RID: 82851 RVA: 0x00254041 File Offset: 0x00252241
		public SetVariableCommand(List<GClass3649> variableValues, bool queued)
		{
			this.VariableValues = variableValues;
			this.Queued_1 = queued;
		}

		// Token: 0x04010DE0 RID: 69088
		[JsonProperty("Action")]
		public string Action = "SetVariableValue";

		// Token: 0x04010DE1 RID: 69089
		[JsonProperty("variableValues")]
		public List<GClass3649> VariableValues;

		// Token: 0x04010DE2 RID: 69090
		[NonSerialized]
		public bool Queued_1;
	}
}
