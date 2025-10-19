using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C44 RID: 7236
public class GClass3631 : GClass3630
{
	// Token: 0x0600DB66 RID: 56166 RVA: 0x00209258 File Offset: 0x00207458
	public GClass3631(ETraderServiceType serviceType, string subServiceId)
	{
		this.ServiceType = serviceType;
		this.SubServiceId = subServiceId;
	}

	// Token: 0x0600DB67 RID: 56167 RVA: 0x0020926E File Offset: 0x0020746E
	public GClass3631()
	{
	}

	// Token: 0x170025ED RID: 9709
	// (get) Token: 0x0600DB68 RID: 56168 RVA: 0x00209276 File Offset: 0x00207476
	// (set) Token: 0x0600DB69 RID: 56169 RVA: 0x0020927E File Offset: 0x0020747E
	[JsonProperty("serviceType")]
	public ETraderServiceType ServiceType { get; set; }

	// Token: 0x170025EE RID: 9710
	// (get) Token: 0x0600DB6A RID: 56170 RVA: 0x00209287 File Offset: 0x00207487
	// (set) Token: 0x0600DB6B RID: 56171 RVA: 0x0020928F File Offset: 0x0020748F
	[JsonProperty("subServiceId")]
	public string SubServiceId { get; set; }

	// Token: 0x170025EF RID: 9711
	// (get) Token: 0x0600DB6C RID: 56172 RVA: 0x00209298 File Offset: 0x00207498
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.PurchaseService;
		}
	}

	// Token: 0x170025F0 RID: 9712
	// (get) Token: 0x0600DB6D RID: 56173 RVA: 0x0020929C File Offset: 0x0020749C
	public override bool Queued
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DB6E RID: 56174 RVA: 0x00583050 File Offset: 0x00581250
	public override string ToString()
	{
		return string.Format("{0}. {1}: {2}, {3}: {4}", new object[]
		{
			"DialogPurchaseServiceAction",
			"ServiceType",
			this.ServiceType,
			"SubServiceId",
			this.SubServiceId
		});
	}

	// Token: 0x0400A786 RID: 42886
	[CompilerGenerated]
	[NonSerialized]
	public ETraderServiceType EtraderServiceType_0;

	// Token: 0x0400A787 RID: 42887
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
