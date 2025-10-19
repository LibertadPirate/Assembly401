using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02000390 RID: 912
public class GClass336 : BaseBrain
{
	// Token: 0x06001D76 RID: 7542 RVA: 0x002EADA8 File Offset: 0x002E8FA8
	public GClass336(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(6, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass89 layer3 = new GClass89(owner, 70);
		base.method_0(9, layer3, true);
		GClass84 layer4 = new GClass84(owner, 65);
		base.method_0(11, layer4, true);
		GClass39 layer5 = new GClass39(owner, 55);
		base.method_0(1, layer5, true);
		GClass139 layer6 = new GClass139(owner, 30);
		base.method_0(5, layer6, true);
		GClass46 layer7 = new GClass46(owner, 20);
		base.method_0(3, layer7, true);
		Class103 layer8 = new Class103(owner, 4);
		base.method_0(8, layer8, true);
		GClass174 layer9 = new GClass174(owner, 3);
		base.method_0(7, layer9, true);
		GClass132 layer10 = new GClass132(owner, 2);
		base.method_0(10, layer10, true);
		GClass133 layer11 = new GClass133(owner, 1);
		base.method_0(2, layer11, true);
		this.Owner.ItemTaker.OnItemTaken += this.method_6;
		Singleton<BotEventHandler>.Instance.OnKill += this.method_7;
	}

	// Token: 0x06001D77 RID: 7543 RVA: 0x0018A7C9 File Offset: 0x001889C9
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x06001D78 RID: 7544 RVA: 0x0018A7D6 File Offset: 0x001889D6
	public void method_6(Item itm, IPlayer itemLastOwner)
	{
		if (itemLastOwner != null)
		{
			this.Owner.GiftData.GetGiftTarget(itemLastOwner).AllowToDropAdditionalGift();
		}
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x002EAED0 File Offset: 0x002E90D0
	public void method_7(IPlayer killer, IPlayer target)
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
			Singleton<BotEventHandler>.Instance.OnKill -= this.method_7;
		}
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x0018A7F1 File Offset: 0x001889F1
	public override string ShortName()
	{
		return "Gifter";
	}

	// Token: 0x06001D7B RID: 7547 RVA: 0x0018A7F8 File Offset: 0x001889F8
	public override void Dispose()
	{
		base.Dispose();
		this.Owner.ItemTaker.OnItemTaken -= this.method_6;
		Singleton<BotEventHandler>.Instance.OnKill -= this.method_7;
	}

	// Token: 0x040014F0 RID: 5360
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014F1 RID: 5361
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014F2 RID: 5362
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040014F3 RID: 5363
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040014F4 RID: 5364
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040014F5 RID: 5365
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040014F6 RID: 5366
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x040014F7 RID: 5367
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x040014F8 RID: 5368
	[NonSerialized]
	public const int Int_8 = 9;

	// Token: 0x040014F9 RID: 5369
	[NonSerialized]
	public const int Int_9 = 10;

	// Token: 0x040014FA RID: 5370
	[NonSerialized]
	public const int Int_10 = 11;

	// Token: 0x040014FB RID: 5371
	[NonSerialized]
	public const int Int_11 = 12;
}
