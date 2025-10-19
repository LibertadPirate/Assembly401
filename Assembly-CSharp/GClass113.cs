using System;
using EFT;

// Token: 0x0200032F RID: 815
public class GClass113 : GClass112
{
	// Token: 0x0600195B RID: 6491 RVA: 0x00186F50 File Offset: 0x00185150
	public GClass113(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x00186F61 File Offset: 0x00185161
	public override bool ShallUseNow()
	{
		return this.Bool_5 && base.ShallUseNow();
	}

	// Token: 0x0600195D RID: 6493 RVA: 0x00186F73 File Offset: 0x00185173
	public override string Name()
	{
		return "KolontayAP";
	}

	// Token: 0x0600195E RID: 6494 RVA: 0x00186F7A File Offset: 0x0018517A
	public void SetProtect(bool protectBoss)
	{
		this.Bool_5 = protectBoss;
	}

	// Token: 0x040011C3 RID: 4547
	[NonSerialized]
	public bool Bool_5 = true;
}
