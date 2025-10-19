using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C26 RID: 7206
public class GClass3611 : GClass3606
{
	// Token: 0x170025A1 RID: 9633
	// (get) Token: 0x0600DA88 RID: 55944 RVA: 0x00208A47 File Offset: 0x00206C47
	// (set) Token: 0x0600DA89 RID: 55945 RVA: 0x00208A4F File Offset: 0x00206C4F
	[JsonProperty("serviceType")]
	public ETraderServiceType ServiceType { get; set; }

	// Token: 0x170025A2 RID: 9634
	// (get) Token: 0x0600DA8A RID: 55946 RVA: 0x00208A58 File Offset: 0x00206C58
	public override GClass3606.EConditionType Type
	{
		get
		{
			return GClass3606.EConditionType.ServiceAvailable;
		}
	}

	// Token: 0x0600DA8B RID: 55947 RVA: 0x00208A5B File Offset: 0x00206C5B
	public override GClass3651 ToDialogCondition()
	{
		return new GClass3657(this.ServiceType);
	}

	// Token: 0x0400A730 RID: 42800
	[CompilerGenerated]
	[NonSerialized]
	public ETraderServiceType EtraderServiceType_0;
}
