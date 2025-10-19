using System;
using EFT;

// Token: 0x02001ACB RID: 6859
public class GClass3388 : GClass3387
{
	// Token: 0x1700239E RID: 9118
	// (get) Token: 0x0600D11D RID: 53533 RVA: 0x00201D0D File Offset: 0x001FFF0D
	public override bool InboundTransfer
	{
		get
		{
			return this.Side != EPlayerSide.Savage;
		}
	}

	// Token: 0x0600D11E RID: 53534 RVA: 0x00201D1B File Offset: 0x001FFF1B
	public GClass3388(IBackEndSession backendSession, Profile profile, string mainProfileId) : base(backendSession, profile, mainProfileId)
	{
	}
}
