using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C4E RID: 7246
public class GClass3645 : GClass3630
{
	// Token: 0x0600DB95 RID: 56213 RVA: 0x00209441 File Offset: 0x00207641
	public GClass3645()
	{
	}

	// Token: 0x0600DB96 RID: 56214 RVA: 0x00209449 File Offset: 0x00207649
	public GClass3645(MongoID dialogId)
	{
		base.Notify = false;
		this.DialogId = dialogId;
	}

	// Token: 0x17002602 RID: 9730
	// (get) Token: 0x0600DB97 RID: 56215 RVA: 0x0020945F File Offset: 0x0020765F
	// (set) Token: 0x0600DB98 RID: 56216 RVA: 0x00209467 File Offset: 0x00207667
	[JsonProperty("dialogId")]
	public MongoID DialogId { get; set; }

	// Token: 0x17002603 RID: 9731
	// (get) Token: 0x0600DB99 RID: 56217 RVA: 0x00209470 File Offset: 0x00207670
	// (set) Token: 0x0600DB9A RID: 56218 RVA: 0x00209478 File Offset: 0x00207678
	[JsonProperty("splitterNodeId")]
	public MongoID? SplitterId { get; set; }

	// Token: 0x17002604 RID: 9732
	// (get) Token: 0x0600DB9B RID: 56219 RVA: 0x00209481 File Offset: 0x00207681
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.SwitchDialog;
		}
	}

	// Token: 0x17002605 RID: 9733
	// (get) Token: 0x0600DB9C RID: 56220 RVA: 0x00209484 File Offset: 0x00207684
	public override bool Queued
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DB9D RID: 56221 RVA: 0x00209487 File Offset: 0x00207687
	public override string ToString()
	{
		return string.Format("{0}: {1} {2}: {3}", new object[]
		{
			"DialogId",
			this.DialogId,
			"SplitterId",
			this.SplitterId
		});
	}

	// Token: 0x0400A793 RID: 42899
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A794 RID: 42900
	[CompilerGenerated]
	[NonSerialized]
	public MongoID? Nullable_0;
}
