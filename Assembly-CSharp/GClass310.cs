using System;
using Comfort.Common;
using EFT;

// Token: 0x0200036E RID: 878
public class GClass310 : BaseBrain
{
	// Token: 0x06001CD3 RID: 7379 RVA: 0x002E8080 File Offset: 0x002E6280
	public GClass310(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass84 layer3 = new GClass84(owner, 70);
		base.method_0(9, layer3, true);
		GClass142 layer4 = new GClass142(owner, 60);
		base.method_0(1, layer4, true);
		GClass39 layer5 = new GClass39(owner, 50);
		base.method_0(6, layer5, true);
		GClass139 layer6 = new GClass139(owner, 30);
		base.method_0(4, layer6, true);
		Class99 layer7 = new Class99(owner, 9, false);
		base.method_0(3, layer7, true);
		GClass132 layer8 = new GClass132(owner, 3);
		base.method_0(8, layer8, true);
		GClass86 layer9 = new GClass86(owner, 2);
		base.method_0(7, layer9, true);
		GClass133 layer10 = new GClass133(owner, 0);
		base.method_0(2, layer10, true);
		if (this.Owner.Boss.IamBoss)
		{
			Singleton<BotEventHandler>.Instance.OnKill += this.method_6;
		}
	}

	// Token: 0x06001CD4 RID: 7380 RVA: 0x0018A10A File Offset: 0x0018830A
	public override GClass671 EventsPriority()
	{
		return new GClass671(77, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001CD5 RID: 7381 RVA: 0x002E8188 File Offset: 0x002E6388
	public void method_6(IPlayer killer, IPlayer target)
	{
		if (this.Owner.Boss.IamBoss && target.Id == this.Owner.Id)
		{
			foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
			{
				if (!player.AIData.IsAI)
				{
					this.Owner.BotsGroup.AddEnemy(player, EBotEnemyCause.bossKillArena);
				}
			}
			this.Owner.BotsGroup.SetAggressiveToAllNewPlayers(true);
			Singleton<BotEventHandler>.Instance.OnKill -= this.method_6;
		}
	}

	// Token: 0x06001CD6 RID: 7382 RVA: 0x0018A11B File Offset: 0x0018831B
	public override string ShortName()
	{
		return "ArenaFighter";
	}

	// Token: 0x040013B8 RID: 5048
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040013B9 RID: 5049
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040013BA RID: 5050
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040013BB RID: 5051
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040013BC RID: 5052
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040013BD RID: 5053
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040013BE RID: 5054
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x040013BF RID: 5055
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x040013C0 RID: 5056
	[NonSerialized]
	public const int Int_8 = 9;

	// Token: 0x040013C1 RID: 5057
	[NonSerialized]
	public const int Int_9 = 12;
}
