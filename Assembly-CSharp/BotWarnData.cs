using System;
using EFT;
using UnityEngine;

// Token: 0x020002BB RID: 699
public class BotWarnData : GClass429
{
	// Token: 0x1700045A RID: 1114
	// (get) Token: 0x06001374 RID: 4980 RVA: 0x00182D3D File Offset: 0x00180F3D
	public WarnPlayerRequest WarnPlayerRequest
	{
		get
		{
			return this.WarnPlayerRequest_1;
		}
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x00182D45 File Offset: 0x00180F45
	public BotWarnData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x00182D4E File Offset: 0x00180F4E
	public bool ThrowWarnPlayerRequest(Player playerToWarn, GClass428 dataWarn)
	{
		if (this.BotOwner_0.BotsGroup.Enemies.ContainsKey(playerToWarn))
		{
			return false;
		}
		this.WarnPlayerRequest_1 = new WarnPlayerRequest(this.BotOwner_0, playerToWarn, dataWarn);
		return true;
	}

	// Token: 0x06001377 RID: 4983 RVA: 0x002B7C90 File Offset: 0x002B5E90
	public void ManualUpdate()
	{
		if (this.WarnPlayerRequest_1 != null && (this.WarnPlayerRequest_1.EndTime < Time.time || this.BotOwner_0.BotsGroup.IsEnemy(this.WarnPlayerRequest_1.playerToWarn)))
		{
			WarnPlayerRequest warnPlayerRequest_ = this.WarnPlayerRequest_1;
			if (warnPlayerRequest_ != null)
			{
				warnPlayerRequest_.Dispose();
			}
			this.WarnPlayerRequest_1 = null;
		}
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x00182D7E File Offset: 0x00180F7E
	public void StopWarn()
	{
		WarnPlayerRequest warnPlayerRequest_ = this.WarnPlayerRequest_1;
		if (warnPlayerRequest_ != null)
		{
			warnPlayerRequest_.Dispose();
		}
		this.WarnPlayerRequest_1 = null;
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x00182D98 File Offset: 0x00180F98
	public void Dispose()
	{
		this.StopWarn();
	}

	// Token: 0x04000F01 RID: 3841
	[NonSerialized]
	public WarnPlayerRequest WarnPlayerRequest_1;
}
