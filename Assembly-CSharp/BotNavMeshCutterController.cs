using System;
using EFT;

// Token: 0x020003E8 RID: 1000
public class BotNavMeshCutterController : GClass429
{
	// Token: 0x06002091 RID: 8337 RVA: 0x0018C883 File Offset: 0x0018AA83
	public BotNavMeshCutterController(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002092 RID: 8338 RVA: 0x0018C88C File Offset: 0x0018AA8C
	public void Activate()
	{
		GClass636 cutController = this.BotOwner_0.BotsGroup.BotGame.BotsController.CutController;
		cutController.OnCutComplete = (Action<BotOwner, NavMeshCutElement>)Delegate.Combine(cutController.OnCutComplete, new Action<BotOwner, NavMeshCutElement>(this.method_0));
	}

	// Token: 0x06002093 RID: 8339 RVA: 0x002F7BB4 File Offset: 0x002F5DB4
	public void method_0(BotOwner bot, NavMeshCutElement element)
	{
		if (bot.BotsGroup.BotZone == this.BotOwner_0.BotsGroup.BotZone && (element.Position - this.BotOwner_0.Position).sqrMagnitude < 225f)
		{
			this.BotOwner_0.Mover.RecalcWay();
		}
	}

	// Token: 0x06002094 RID: 8340 RVA: 0x0018C8C9 File Offset: 0x0018AAC9
	public void Dispose()
	{
		GClass636 cutController = this.BotOwner_0.BotsGroup.BotGame.BotsController.CutController;
		cutController.OnCutComplete = (Action<BotOwner, NavMeshCutElement>)Delegate.Remove(cutController.OnCutComplete, new Action<BotOwner, NavMeshCutElement>(this.method_0));
	}
}
