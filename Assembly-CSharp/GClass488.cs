using System;
using EFT;

// Token: 0x020003D7 RID: 983
public class GClass488 : BotFirstAidClass
{
	// Token: 0x06001FC5 RID: 8133 RVA: 0x0018BFDE File Offset: 0x0018A1DE
	public GClass488(BotOwner owner, Action<bool> callback) : base(owner, callback)
	{
	}

	// Token: 0x06001FC6 RID: 8134 RVA: 0x0018BFE8 File Offset: 0x0018A1E8
	public override void FirstAidApplied()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			this.BotOwner_0.GetPlayer.ActiveHealthController.RestoreFullHealth();
		}
	}
}
