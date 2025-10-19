using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003A2 RID: 930
public class GClass360 : GClass359
{
	// Token: 0x170004E0 RID: 1248
	// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x0018AB84 File Offset: 0x00188D84
	public override BotOwner Bot
	{
		get
		{
			return this.Owner;
		}
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x002EC558 File Offset: 0x002EA758
	public GClass360(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 200);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 198);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 120);
		base.method_0(11, layer3, true);
		GClass62 layer4 = new GClass62(this.Owner, 100);
		base.method_0(10, layer4, false);
		this.Gclass154_0 = new GClass154(owner, 90);
		base.method_0(6, this.Gclass154_0, false);
		this.Gclass155_0 = new GClass155(owner, 80, this);
		base.method_0(8, this.Gclass155_0, false);
		this.Gclass153_0 = new GClass153(owner, 70, this);
		base.method_0(1, this.Gclass153_0, true);
		GClass101 layer5 = new GClass101(owner, 47, new Func<bool>(GClass360.Class237.class237_0.method_0));
		base.method_0(3, layer5, true);
		GClass132 layer6 = new GClass132(owner, 13);
		base.method_0(9, layer6, true);
		this.Class103_0 = new Class103(owner, 12);
		base.method_0(7, this.Class103_0, true);
		this.Gclass138_0 = new GClass138(owner, 11, true);
		base.method_0(2, this.Gclass138_0, true);
		this.Owner.GetPlayer.ActiveHealthController.DoPainKiller();
		this.Owner.GetPlayer.ActiveHealthController.DoPermanentHealthBoost(1f);
		this.Owner.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Attack, false, -1f);
		this.Subscribe();
		this.CultistEventsClass = new CultistEventsClass(this.Owner);
	}

	// Token: 0x06001DD6 RID: 7638 RVA: 0x0018AB8C File Offset: 0x00188D8C
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 120, 55, -1, -1, -1);
	}

	// Token: 0x06001DD7 RID: 7639 RVA: 0x0018AB9B File Offset: 0x00188D9B
	public override void SetCorePosition(Vector3 pos)
	{
		this.Gclass138_0.SetCorePosition(pos);
		this.Gclass153_0.SetCorePosition(pos);
		this.Gclass155_0.SetCorePosition(pos);
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x0018ABC1 File Offset: 0x00188DC1
	public override bool IsCurShootAndRun()
	{
		return base.method_2(this.Gclass154_0);
	}

	// Token: 0x06001DD9 RID: 7641 RVA: 0x0018ABCF File Offset: 0x00188DCF
	public void ActivateMelee()
	{
		base.method_1(1);
		base.method_3(8);
		base.method_3(6);
	}

	// Token: 0x06001DDA RID: 7642 RVA: 0x002EC704 File Offset: 0x002EA904
	public void Subscribe()
	{
		this.Owner.Memory.OnGoalEnemyChanged += this.method_10;
		this.Owner.Memory.OnBulletNear += this.method_16;
		this.Owner.GetPlayer.GetPlayer.BeingHitAction += this.method_14;
		this.Owner.Memory.OnPeaceChange += this.method_13;
		this.Owner.Memory.OnSpottedByHit += this.method_11;
		this.Owner.ShootData.OnTriggerPressed += this.method_12;
	}

	// Token: 0x06001DDB RID: 7643 RVA: 0x002EC7C0 File Offset: 0x002EA9C0
	public override void SetBoss(GClass448 sectantPriest)
	{
		this.Gclass448_0 = sectantPriest;
		this.Gclass448_0.Owner.GetPlayer.HealthController.DiedEvent += this.method_7;
		this.Gclass448_0.Owner.LeaveData.OnLeave += this.method_18;
		this.Gclass153_0.SetBoss(sectantPriest);
		this.Gclass155_0.SetBoss(sectantPriest);
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x002EC834 File Offset: 0x002EAA34
	public override void SetAttackWithDelay(float delay)
	{
		if (this.method_17(new Action(this.method_8)))
		{
			this.Owner.BotTalk.Say(EPhraseTrigger.NeedHelp, false, null);
			this.Gclass155_0.SetDelay(delay);
		}
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x002EC880 File Offset: 0x002EAA80
	public override void ManualUpdate()
	{
		if (this.Bool_0 && this.Float_2 < Time.time)
		{
			this.Bool_0 = false;
			this.SetAttackWithDelay(0f);
		}
		if (this.Float_1 < Time.time)
		{
			this.Float_1 = Time.time + 2f;
			this.method_6();
		}
		if (this.IsCurShootAndRun() && Time.time - this.Float_4 > 30f && this.TryChangeToMelee())
		{
			this.Gclass153_0.SetRavangeMode();
		}
		this.CultistEventsClass.ManualUpdate();
		base.ManualUpdate();
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x0018ABE6 File Offset: 0x00188DE6
	public override bool TryChangeToMelee()
	{
		return this.method_17(new Action(this.ActivateMelee));
	}

	// Token: 0x06001DDF RID: 7647 RVA: 0x0018ABFA File Offset: 0x00188DFA
	public bool CanRunToEnemyWithShortPath()
	{
		return this.Gclass153_0.CanRunToEnemyWithShortPath();
	}

	// Token: 0x06001DE0 RID: 7648 RVA: 0x0018AC07 File Offset: 0x00188E07
	public void ReturnToSupportShoot(float secPeriod)
	{
		this.Bool_0 = true;
		this.Float_2 = Time.time + secPeriod;
	}

	// Token: 0x06001DE1 RID: 7649 RVA: 0x0018AC1D File Offset: 0x00188E1D
	public override string ShortName()
	{
		return "SectantWarrior";
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x002EC918 File Offset: 0x002EAB18
	public void method_6()
	{
		this.Bool_1 = (this.Owner.AIData.PlaceInfo != null && this.Owner.AIData.PlaceInfo.IsInside);
		this.Gclass153_0.SetInside(this.Bool_1);
		this.Gclass155_0.SetInside(this.Bool_1);
		this.Gclass138_0.SetInside(this.Bool_1);
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x0018AC24 File Offset: 0x00188E24
	public void method_7(EDamageType obj)
	{
		this.SetAttackWithDelay(0f);
		base.method_1(10);
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x0018AC39 File Offset: 0x00188E39
	public void method_8()
	{
		base.method_3(1);
		base.method_1(8);
		base.method_3(6);
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x0018AC50 File Offset: 0x00188E50
	public void method_9()
	{
		base.method_3(1);
		base.method_3(8);
		base.method_1(6);
	}

	// Token: 0x06001DE6 RID: 7654 RVA: 0x0018AC67 File Offset: 0x00188E67
	public void method_10(BotOwner obj)
	{
		GClass448 gclass448_ = this.Gclass448_0;
		if (gclass448_ == null)
		{
			return;
		}
		gclass448_.FollowerTalkCheck();
	}

	// Token: 0x06001DE7 RID: 7655 RVA: 0x0018AC79 File Offset: 0x00188E79
	public void method_11(Vector3? obj)
	{
		if (this.Gclass448_0 == null)
		{
			return;
		}
		this.method_15();
		this.Gclass448_0.FollowerUnderAttack(this.Owner);
	}

	// Token: 0x06001DE8 RID: 7656 RVA: 0x0018AC9B File Offset: 0x00188E9B
	public void method_12()
	{
		this.Gclass448_0.TriggerPressedBy(this.Owner);
	}

	// Token: 0x06001DE9 RID: 7657 RVA: 0x0018ACAE File Offset: 0x00188EAE
	public void method_13(bool isPeace)
	{
		if (isPeace)
		{
			this.TryChangeToMelee();
		}
	}

	// Token: 0x06001DEA RID: 7658 RVA: 0x0018ACBA File Offset: 0x00188EBA
	public void method_14(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x0018ACBC File Offset: 0x00188EBC
	public void method_15()
	{
		if (!this.IsCurShootAndRun())
		{
			this.Float_4 = Time.time;
			this.method_17(new Action(this.method_9));
		}
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x0018ACE4 File Offset: 0x00188EE4
	public void method_16(BotOwner bot, IPlayer source)
	{
		if (this.Owner.Memory.IsInCover)
		{
			GClass448 gclass448_ = this.Gclass448_0;
			if (gclass448_ != null)
			{
				gclass448_.FollowerUnderAttack(this.Owner);
			}
			this.method_15();
		}
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x0018AD15 File Offset: 0x00188F15
	public bool method_17(Action changeAction)
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + 15f;
			changeAction();
			return true;
		}
		return false;
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x0018AD40 File Offset: 0x00188F40
	public void method_18(BotOwner obj)
	{
		base.method_1(10);
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x002EC990 File Offset: 0x002EAB90
	public override void Dispose()
	{
		try
		{
			if (this.Gclass448_0 != null && this.Gclass448_0.Owner != null)
			{
				this.Gclass448_0.Owner.GetPlayer.HealthController.DiedEvent -= this.method_7;
				if (this.Gclass448_0.Owner.LeaveData != null)
				{
					this.Gclass448_0.Owner.LeaveData.OnLeave -= this.method_18;
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			this.Owner.Memory.OnPeaceChange -= this.method_13;
			this.Owner.GetPlayer.GetPlayer.BeingHitAction -= this.method_14;
			this.Owner.Memory.OnBulletNear -= this.method_16;
			this.Owner.Memory.OnSpottedByHit -= this.method_11;
			this.Owner.ShootData.OnTriggerPressed -= this.method_12;
			this.Owner.Memory.OnGoalEnemyChanged -= this.method_10;
		}
		catch (Exception)
		{
		}
		try
		{
			base.Dispose();
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x04001595 RID: 5525
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001596 RID: 5526
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001597 RID: 5527
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001598 RID: 5528
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x04001599 RID: 5529
	[NonSerialized]
	public const int Int_4 = 6;

	// Token: 0x0400159A RID: 5530
	[NonSerialized]
	public const int Int_5 = 7;

	// Token: 0x0400159B RID: 5531
	[NonSerialized]
	public const int Int_6 = 8;

	// Token: 0x0400159C RID: 5532
	[NonSerialized]
	public const int Int_7 = 9;

	// Token: 0x0400159D RID: 5533
	[NonSerialized]
	public const int Int_8 = 10;

	// Token: 0x0400159E RID: 5534
	[NonSerialized]
	public const int Int_9 = 11;

	// Token: 0x0400159F RID: 5535
	[NonSerialized]
	public const int Int_10 = 12;

	// Token: 0x040015A0 RID: 5536
	[NonSerialized]
	public const float Float_0 = 30f;

	// Token: 0x040015A1 RID: 5537
	[NonSerialized]
	public GClass138 Gclass138_0;

	// Token: 0x040015A2 RID: 5538
	[NonSerialized]
	public GClass153 Gclass153_0;

	// Token: 0x040015A3 RID: 5539
	[NonSerialized]
	public GClass154 Gclass154_0;

	// Token: 0x040015A4 RID: 5540
	[NonSerialized]
	public GClass155 Gclass155_0;

	// Token: 0x040015A5 RID: 5541
	[NonSerialized]
	public float Float_1;

	// Token: 0x040015A6 RID: 5542
	[NonSerialized]
	public float Float_2;

	// Token: 0x040015A7 RID: 5543
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040015A8 RID: 5544
	[NonSerialized]
	public GClass448 Gclass448_0;

	// Token: 0x040015A9 RID: 5545
	[NonSerialized]
	public float Float_3;

	// Token: 0x040015AA RID: 5546
	[NonSerialized]
	public float Float_4;

	// Token: 0x040015AB RID: 5547
	[NonSerialized]
	public Class103 Class103_0;

	// Token: 0x040015AC RID: 5548
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040015AD RID: 5549
	[NonSerialized]
	public CultistEventsClass CultistEventsClass;

	// Token: 0x020022AD RID: 8877
	[CompilerGenerated]
	[Serializable]
	public class Class237
	{
		// Token: 0x06010ED1 RID: 69329 RVA: 0x0023020B File Offset: 0x0022E40B
		public bool method_0()
		{
			return true;
		}

		// Token: 0x0400D158 RID: 53592
		public static readonly GClass360.Class237 class237_0 = new GClass360.Class237();

		// Token: 0x0400D159 RID: 53593
		public static Func<bool> func_0;
	}
}
