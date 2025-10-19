using System;
using EFT;

// Token: 0x0200024E RID: 590
public abstract class ABossLogic : GClass429
{
	// Token: 0x06000E97 RID: 3735 RVA: 0x0017F76D File Offset: 0x0017D96D
	public ABossLogic(BotOwner owner, BotBoss bossLogic) : base(owner)
	{
		this.BossLogic = bossLogic;
	}

	// Token: 0x06000E98 RID: 3736
	public abstract void SetPatrolMode();

	// Token: 0x06000E99 RID: 3737
	public abstract void Activate();

	// Token: 0x06000E9A RID: 3738
	public abstract void BossLogicUpdate();

	// Token: 0x06000E9B RID: 3739 RVA: 0x0017F77D File Offset: 0x0017D97D
	public virtual void OnDrawGizmosSelected()
	{
	}

	// Token: 0x06000E9C RID: 3740
	public abstract void Dispose();

	// Token: 0x04000C70 RID: 3184
	[NonSerialized]
	public BotBoss BossLogic;
}
