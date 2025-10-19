using System;
using Comfort.Common;
using EFT;

// Token: 0x02000399 RID: 921
public class GClass349 : BaseBrain
{
	// Token: 0x06001DA2 RID: 7586 RVA: 0x002EBAC4 File Offset: 0x002E9CC4
	public GClass349(BotOwner owner, bool withPursuit) : base(owner)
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
		if (withPursuit)
		{
			Class105 layer7 = new Class105(owner, 25);
			base.method_0(13, layer7, true);
		}
		GClass166 layer8 = new GClass166(owner, 15);
		base.method_0(14, layer8, true);
		Class99 layer9 = new Class99(owner, 9, false);
		base.method_0(3, layer9, true);
		GClass132 layer10 = new GClass132(owner, 3);
		base.method_0(8, layer10, true);
		GClass86 layer11 = new GClass86(owner, 2);
		base.method_0(7, layer11, true);
		GClass133 layer12 = new GClass133(owner, 0);
		base.method_0(2, layer12, true);
		if (this.Owner.Boss.IamBoss)
		{
			Singleton<BotEventHandler>.Instance.OnKill += this.method_6;
		}
	}

	// Token: 0x06001DA3 RID: 7587 RVA: 0x0018A946 File Offset: 0x00188B46
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, 56, -1);
	}

	// Token: 0x06001DA4 RID: 7588 RVA: 0x002EBBFC File Offset: 0x002E9DFC
	public void method_6(IPlayer killer, IPlayer target)
	{
		if (this.Owner.Boss.IamBoss && Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(target.ProfileId) == this.Owner.GetPlayer)
		{
			foreach (Player player in Singleton<GameWorld>.Instance.allAlivePlayersByID.Values)
			{
				if (!player.AIData.IsAI)
				{
					this.Owner.BotsGroup.AddEnemy(player, EBotEnemyCause.pmcBossKill);
				}
			}
			this.Owner.BotsGroup.SetAggressiveToAllNewPlayers(true);
			Singleton<BotEventHandler>.Instance.OnKill -= this.method_6;
		}
	}

	// Token: 0x06001DA5 RID: 7589 RVA: 0x0018A957 File Offset: 0x00188B57
	public override string ShortName()
	{
		return "PMC";
	}

	// Token: 0x04001543 RID: 5443
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001544 RID: 5444
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001545 RID: 5445
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001546 RID: 5446
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04001547 RID: 5447
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001548 RID: 5448
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x04001549 RID: 5449
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x0400154A RID: 5450
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x0400154B RID: 5451
	[NonSerialized]
	public const int Int_8 = 9;

	// Token: 0x0400154C RID: 5452
	[NonSerialized]
	public const int Int_9 = 12;

	// Token: 0x0400154D RID: 5453
	[NonSerialized]
	public const int Int_10 = 13;

	// Token: 0x0400154E RID: 5454
	[NonSerialized]
	public const int Int_11 = 14;
}
