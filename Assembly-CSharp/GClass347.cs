using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;

// Token: 0x02000397 RID: 919
public class GClass347 : BaseBrain
{
	// Token: 0x06001D98 RID: 7576 RVA: 0x002EB690 File Offset: 0x002E9890
	public GClass347(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass89 layer2 = new GClass89(owner, 70);
		base.method_0(6, layer2, true);
		GClass39 layer3 = new GClass39(owner, 55);
		base.method_0(1, layer3, true);
		GClass46 layer4 = new GClass46(owner, 20);
		base.method_0(3, layer4, true);
		GClass93 layer5 = new GClass93(owner, 0);
		base.method_0(2, layer5, true);
		Singleton<BotEventHandler>.Instance.OnKill += this.method_6;
	}

	// Token: 0x06001D99 RID: 7577 RVA: 0x0018A8FD File Offset: 0x00188AFD
	public override string ShortName()
	{
		return "PeaceZryachiy";
	}

	// Token: 0x06001D9A RID: 7578 RVA: 0x002EB71C File Offset: 0x002E991C
	public void method_6(IPlayer killer, IPlayer target)
	{
		if (target.IsAI && target.AIData.BotOwner == this.Owner)
		{
			killer.AIData.SetAttackByLoyalityScav();
			foreach (KeyValuePair<BotZone, GClass575> keyValuePair in this.Owner.BotsController.Groups())
			{
				BotZone botZone;
				GClass575 gclass;
				keyValuePair.Deconstruct(out botZone, out gclass);
				foreach (BotsGroup botsGroup in gclass.GetGroups(true))
				{
					if (botsGroup != null)
					{
						botsGroup.AddEnemy(killer, EBotEnemyCause.gifterKill);
					}
				}
			}
			Singleton<BotEventHandler>.Instance.OnKill -= this.method_6;
		}
	}

	// Token: 0x06001D9B RID: 7579 RVA: 0x0018A904 File Offset: 0x00188B04
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x06001D9C RID: 7580 RVA: 0x0018A911 File Offset: 0x00188B11
	public override void Dispose()
	{
		base.Dispose();
		Singleton<BotEventHandler>.Instance.OnKill -= this.method_6;
	}

	// Token: 0x04001530 RID: 5424
	[NonSerialized]
	public const int Int_0 = 6;

	// Token: 0x04001531 RID: 5425
	[NonSerialized]
	public const int Int_1 = 1;

	// Token: 0x04001532 RID: 5426
	[NonSerialized]
	public const int Int_2 = 5;

	// Token: 0x04001533 RID: 5427
	[NonSerialized]
	public const int Int_3 = 12;

	// Token: 0x04001534 RID: 5428
	[NonSerialized]
	public const int Int_4 = 2;

	// Token: 0x04001535 RID: 5429
	[NonSerialized]
	public const int Int_5 = 3;
}
