using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C4B RID: 7243
public class GClass3644 : GClass3630
{
	// Token: 0x0600DB81 RID: 56193 RVA: 0x0020935A File Offset: 0x0020755A
	public GClass3644(ETraderServiceType serviceType, string subServiceId)
	{
		this.ServiceType = serviceType;
		this.SubServiceId = subServiceId;
	}

	// Token: 0x0600DB82 RID: 56194 RVA: 0x00209370 File Offset: 0x00207570
	[JsonConstructor]
	public GClass3644()
	{
	}

	// Token: 0x170025F9 RID: 9721
	// (get) Token: 0x0600DB83 RID: 56195 RVA: 0x00209378 File Offset: 0x00207578
	// (set) Token: 0x0600DB84 RID: 56196 RVA: 0x00209380 File Offset: 0x00207580
	[JsonProperty("serviceType")]
	public ETraderServiceType ServiceType { get; set; }

	// Token: 0x170025FA RID: 9722
	// (get) Token: 0x0600DB85 RID: 56197 RVA: 0x00209389 File Offset: 0x00207589
	// (set) Token: 0x0600DB86 RID: 56198 RVA: 0x00209391 File Offset: 0x00207591
	[JsonProperty("subServiceId")]
	public string SubServiceId { get; set; }

	// Token: 0x170025FB RID: 9723
	// (get) Token: 0x0600DB87 RID: 56199 RVA: 0x0020939A File Offset: 0x0020759A
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.SelectSubService;
		}
	}

	// Token: 0x170025FC RID: 9724
	// (get) Token: 0x0600DB88 RID: 56200 RVA: 0x0020939E File Offset: 0x0020759E
	public override bool Queued
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DB89 RID: 56201 RVA: 0x0058309C File Offset: 0x0058129C
	public override string ToString()
	{
		return string.Format("{0}. {1}: {2}, {3}: {4}", new object[]
		{
			"DialogSelectSubServiceAction",
			"ServiceType",
			this.ServiceType,
			"SubServiceId",
			this.SubServiceId
		});
	}

	// Token: 0x0400A78B RID: 42891
	[CompilerGenerated]
	[NonSerialized]
	public ETraderServiceType EtraderServiceType_0;

	// Token: 0x0400A78C RID: 42892
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
