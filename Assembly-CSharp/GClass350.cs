using System;
using Comfort.Common;
using EFT;

// Token: 0x0200039A RID: 922
public class GClass350 : BaseBrain
{
	// Token: 0x06001DA6 RID: 7590 RVA: 0x002EBCD4 File Offset: 0x002E9ED4
	public GClass350(BotOwner owner, bool withPursuit) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass75 layer2 = new GClass75(owner, 79);
		base.method_0(10, layer2, true);
		GClass118 layer3 = new GClass118(owner, 78);
		base.method_0(12, layer3, true);
		GClass84 layer4 = new GClass84(owner, 70);
		base.method_0(9, layer4, true);
		GClass145 layer5 = new GClass145(owner, 60);
		base.method_0(1, layer5, true);
		GClass39 layer6 = new GClass39(owner, 50);
		base.method_0(6, layer6, true);
		GClass139 layer7 = new GClass139(owner, 30);
		base.method_0(4, layer7, true);
		if (withPursuit)
		{
			Class105 layer8 = new Class105(owner, 25);
			base.method_0(13, layer8, true);
		}
		Class99 layer9 = new Class99(owner, 9, false);
		base.method_0(3, layer9, true);
		GClass132 layer10 = new GClass132(owner, 5);
		base.method_0(8, layer10, true);
		GClass117 layer11 = new GClass117(owner, 3);
		base.method_0(14, layer11, true);
		GClass86 layer12 = new GClass86(owner, 2);
		base.method_0(7, layer12, true);
		GClass133 layer13 = new GClass133(owner, 0);
		base.method_0(2, layer13, true);
		if (this.Owner.Boss.IamBoss)
		{
			Singleton<BotEventHandler>.Instance.OnKill += this.method_7;
		}
		Singleton<BotEventHandler>.Instance.OnBeingHit += this.method_6;
	}

	// Token: 0x06001DA7 RID: 7591 RVA: 0x0018A95E File Offset: 0x00188B5E
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001DA8 RID: 7592 RVA: 0x002EBE34 File Offset: 0x002EA034
	public void method_6(DamageInfoStruct damageInfo, Player victim)
	{
		IPlayerOwner player = damageInfo.Player;
		int? num = (player != null) ? new int?(player.iPlayer.Id) : null;
		int id = this.Owner.GetPlayer.Id;
		if ((num.GetValueOrDefault() == id & num != null) && victim.IsAI)
		{
			this.Owner.GetPlayer.Loyalty.TryAddDamagedScavToHashSet(victim);
		}
	}

	// Token: 0x06001DA9 RID: 7593 RVA: 0x002EBEAC File Offset: 0x002EA0AC
	public void method_7(IPlayer killer, IPlayer target)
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
			Singleton<BotEventHandler>.Instance.OnKill -= this.method_7;
		}
	}

	// Token: 0x06001DAA RID: 7594 RVA: 0x0018A96E File Offset: 0x00188B6E
	public override string ShortName()
	{
		return "PmcUsec";
	}

	// Token: 0x0400154F RID: 5455
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001550 RID: 5456
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001551 RID: 5457
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001552 RID: 5458
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04001553 RID: 5459
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001554 RID: 5460
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x04001555 RID: 5461
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x04001556 RID: 5462
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x04001557 RID: 5463
	[NonSerialized]
	public const int Int_8 = 9;

	// Token: 0x04001558 RID: 5464
	[NonSerialized]
	public const int Int_9 = 10;

	// Token: 0x04001559 RID: 5465
	[NonSerialized]
	public const int Int_10 = 12;

	// Token: 0x0400155A RID: 5466
	[NonSerialized]
	public const int Int_11 = 13;

	// Token: 0x0400155B RID: 5467
	[NonSerialized]
	public const int Int_12 = 14;
}
