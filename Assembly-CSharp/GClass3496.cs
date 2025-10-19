using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001B27 RID: 6951
public class GClass3496 : GClass3475<GClass3445>
{
	// Token: 0x1700240D RID: 9229
	// (get) Token: 0x0600D30A RID: 54026 RVA: 0x002037E6 File Offset: 0x002019E6
	public MongoID TraderId { get; }

	// Token: 0x1700240E RID: 9230
	// (get) Token: 0x0600D30B RID: 54027 RVA: 0x002037EE File Offset: 0x002019EE
	public MongoID DialogId { get; }

	// Token: 0x1700240F RID: 9231
	// (get) Token: 0x0600D30C RID: 54028 RVA: 0x002037F6 File Offset: 0x002019F6
	public MongoID LineId { get; }

	// Token: 0x17002410 RID: 9232
	// (get) Token: 0x0600D30D RID: 54029 RVA: 0x002037FE File Offset: 0x002019FE
	public MongoID? EmbeddedDialogId { get; }

	// Token: 0x17002411 RID: 9233
	// (get) Token: 0x0600D30E RID: 54030 RVA: 0x00203806 File Offset: 0x00201A06
	public bool Queued { get; }

	// Token: 0x0600D30F RID: 54031 RVA: 0x0056DBAC File Offset: 0x0056BDAC
	public GClass3496(ushort id, TraderControllerClass controller, GClass3445 setDialogProgressResult) : base(id, controller, setDialogProgressResult)
	{
		this.TraderId = setDialogProgressResult.TraderId;
		this.DialogId = setDialogProgressResult.DialogId;
		this.LineId = setDialogProgressResult.LineId;
		this.EmbeddedDialogId = setDialogProgressResult.EmbeddedDialogId;
		this.Queued = setDialogProgressResult.Queued;
	}

	// Token: 0x0600D310 RID: 54032 RVA: 0x0020380E File Offset: 0x00201A0E
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D311 RID: 54033 RVA: 0x0020381B File Offset: 0x00201A1B
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1978(this);
	}

	// Token: 0x0600D312 RID: 54034 RVA: 0x0056DC00 File Offset: 0x0056BE00
	public override string ToString()
	{
		return string.Format("{0}, TraderId: {1}, DialogId: {2}, LineId: {3} Queued: {4} EmbeddedDialogId: {5}", new object[]
		{
			base.ToString(),
			this.TraderId,
			this.DialogId,
			this.LineId,
			this.Queued,
			this.EmbeddedDialogId
		});
	}

	// Token: 0x0600D313 RID: 54035 RVA: 0x0056DC6C File Offset: 0x0056BE6C
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		MongoID dialogId = this.DialogId;
		if (this.EmbeddedDialogId != null)
		{
			dialogId = this.EmbeddedDialogId.Value;
		}
		return new GClass3496.DialogProgressInventoryCommand(this.TraderId, dialogId, this.LineId, this.Queued);
	}

	// Token: 0x0400A323 RID: 41763
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A324 RID: 41764
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_2;

	// Token: 0x0400A325 RID: 41765
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_3;

	// Token: 0x0400A326 RID: 41766
	[CompilerGenerated]
	[NonSerialized]
	public MongoID? Nullable_0;

	// Token: 0x0400A327 RID: 41767
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02003220 RID: 12832
	[Serializable]
	public class DialogProgressInventoryCommand : GClass3471
	{
		// Token: 0x1700329B RID: 12955
		// (get) Token: 0x06014399 RID: 82841 RVA: 0x00253F6D File Offset: 0x0025216D
		[JsonProperty("nodePathTraveled")]
		public IReadOnlyList<GClass3496.DialogProgressInventoryCommand.GStruct427> IReadOnlyList_0
		{
			get
			{
				return this.DialogProgress;
			}
		}

		// Token: 0x1700329C RID: 12956
		// (get) Token: 0x0601439A RID: 82842 RVA: 0x00253F75 File Offset: 0x00252175
		public override bool Queued { get; }

		// Token: 0x0601439B RID: 82843 RVA: 0x00253F7D File Offset: 0x0025217D
		public DialogProgressInventoryCommand(MongoID traderId, MongoID dialogId, MongoID nodeId, bool queued)
		{
			this.Queued = queued;
			this.DialogProgress.Add(new GClass3496.DialogProgressInventoryCommand.GStruct427(traderId, dialogId, nodeId));
		}

		// Token: 0x0601439C RID: 82844 RVA: 0x00253FB6 File Offset: 0x002521B6
		public DialogProgressInventoryCommand()
		{
		}

		// Token: 0x0601439D RID: 82845 RVA: 0x00253FD4 File Offset: 0x002521D4
		public void Append(GClass3496.DialogProgressInventoryCommand command)
		{
			this.DialogProgress.AddRange(command.IReadOnlyList_0);
		}

		// Token: 0x04010DD7 RID: 69079
		[JsonProperty("Action")]
		public string Action = "SaveDialogueState";

		// Token: 0x04010DD9 RID: 69081
		[NonSerialized]
		public List<GClass3496.DialogProgressInventoryCommand.GStruct427> DialogProgress = new List<GClass3496.DialogProgressInventoryCommand.GStruct427>();

		// Token: 0x02003AB1 RID: 15025
		public readonly struct GStruct427
		{
			// Token: 0x06016199 RID: 90521 RVA: 0x00269A8D File Offset: 0x00267C8D
			public GStruct427(MongoID traderId, MongoID dialogId, MongoID nodeId)
			{
				this.TraderId = traderId;
				this.DialogId = dialogId;
				this.NodeId = nodeId;
			}

			// Token: 0x04012BDF RID: 76767
			[JsonProperty("traderId")]
			public readonly MongoID TraderId;

			// Token: 0x04012BE0 RID: 76768
			[JsonProperty("dialogueId")]
			public readonly MongoID DialogId;

			// Token: 0x04012BE1 RID: 76769
			[JsonProperty("nodeId")]
			public readonly MongoID NodeId;
		}
	}
}
