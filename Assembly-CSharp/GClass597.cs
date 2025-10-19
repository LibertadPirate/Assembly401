using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200048B RID: 1163
public class GClass597 : BotRequest
{
	// Token: 0x1700069A RID: 1690
	// (get) Token: 0x060026C5 RID: 9925 RVA: 0x001907E6 File Offset: 0x0018E9E6
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Fight;
		}
	}

	// Token: 0x060026C6 RID: 9926 RVA: 0x001907E9 File Offset: 0x0018E9E9
	public GClass597(Player requester, EnemyInfo info) : base(requester, BotRequestType.suppressionFire)
	{
		this.DisposeOtherRequestsWhenTaken = true;
		this.Gclass602_0 = new GClass602(info);
	}

	// Token: 0x060026C7 RID: 9927 RVA: 0x00190806 File Offset: 0x0018EA06
	public GClass597(Player requester, Vector3 point) : base(requester, BotRequestType.suppressionFire)
	{
		this.Gclass602_0 = new GClass602(point);
	}

	// Token: 0x060026C8 RID: 9928 RVA: 0x0019081C File Offset: 0x0018EA1C
	public override bool CanStartExecute(BotOwner executor)
	{
		return this.Gclass602_0.EnemyByRequester != null && base.CanStartExecute(executor);
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x00190834 File Offset: 0x0018EA34
	public override void Activate()
	{
		base.Activate();
		if (this.Requester.AIData.IsAI)
		{
			this.Requester.AIData.BotOwner.Memory.OnGoalEnemyChanged += this.method_0;
		}
	}

	// Token: 0x060026CA RID: 9930 RVA: 0x0030E430 File Offset: 0x0030C630
	public override bool CanRequest(BotOwner requester)
	{
		GClass597.Class282 @class = new GClass597.Class282();
		@class.requester = requester;
		return @class.requester.Memory.GoalEnemy != null && (@class.requester.Memory.IsInCover || @class.requester.BotLay.IsLay) && @class.requester.BotsGroup.Enemies.Count(new Func<KeyValuePair<IPlayer, BotSettingsClass>, bool>(@class.method_0)) <= 1;
	}

	// Token: 0x060026CB RID: 9931 RVA: 0x0030E4AC File Offset: 0x0030C6AC
	public override bool CanProceed()
	{
		EnemyInfo goalEnemy = this.Executor.Memory.GoalEnemy;
		return goalEnemy == null || !goalEnemy.CanShoot || !goalEnemy.IsVisible;
	}

	// Token: 0x060026CC RID: 9932 RVA: 0x00190874 File Offset: 0x0018EA74
	public override void PlayerDestroy(Player player)
	{
		if (this.Gclass602_0.IsTarget(player))
		{
			this.Dispose();
		}
	}

	// Token: 0x060026CD RID: 9933 RVA: 0x0030E4E0 File Offset: 0x0030C6E0
	public override void Take(BotOwner executor)
	{
		base.Take(executor);
		executor.SuppressShoot.Init(this.Gclass602_0.EnemyByRequester, null);
		this.Int_3 = (int)GClass856.GreateRandom(15);
		executor.ShootData.OnTriggerPressed += this.method_1;
	}

	// Token: 0x060026CE RID: 9934 RVA: 0x0019088A File Offset: 0x0018EA8A
	public ShootPointClass GetShootPos()
	{
		return new ShootPointClass(this.Gclass602_0.ShootPos(), 0.8f);
	}

	// Token: 0x060026CF RID: 9935 RVA: 0x0030E534 File Offset: 0x0030C734
	public bool CanShootNow()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1f;
			this.Bool_1 = GClass369.CanShootToTarget(this.GetShootPos(), this.Executor.WeaponRoot.position, this.Executor.LookSensor.Mask, false);
		}
		return this.Bool_1;
	}

	// Token: 0x060026D0 RID: 9936 RVA: 0x001908A1 File Offset: 0x0018EAA1
	public void method_0(BotOwner obj)
	{
		if (obj.Memory.GoalEnemy == null)
		{
			this.Complete();
		}
	}

	// Token: 0x060026D1 RID: 9937 RVA: 0x0030E598 File Offset: 0x0030C798
	public void method_1()
	{
		if (!this.Bool_0)
		{
			this.Bool_0 = true;
			this.Executor.BotTalk.TrySay(EPhraseTrigger.Covering, true);
		}
		this.Int_2++;
		if (this.Int_2 > this.Int_3)
		{
			this.Complete();
		}
	}

	// Token: 0x060026D2 RID: 9938 RVA: 0x0030E5EC File Offset: 0x0030C7EC
	public override void Dispose()
	{
		base.Dispose();
		if (this.Requester.AIData.IsAI)
		{
			this.Requester.AIData.BotOwner.Memory.OnGoalEnemyChanged -= this.method_0;
		}
		if (this.Executor != null)
		{
			this.Executor.ShootData.OnTriggerPressed -= this.method_1;
		}
	}

	// Token: 0x04001AF0 RID: 6896
	[NonSerialized]
	public const int Int_0 = 15;

	// Token: 0x04001AF1 RID: 6897
	[NonSerialized]
	public const int Int_1 = 2500;

	// Token: 0x04001AF2 RID: 6898
	[NonSerialized]
	public GClass602 Gclass602_0;

	// Token: 0x04001AF3 RID: 6899
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001AF4 RID: 6900
	[NonSerialized]
	public int Int_2;

	// Token: 0x04001AF5 RID: 6901
	[NonSerialized]
	public int Int_3;

	// Token: 0x04001AF6 RID: 6902
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001AF7 RID: 6903
	[NonSerialized]
	public float Float_0;

	// Token: 0x020022E1 RID: 8929
	[CompilerGenerated]
	public class Class282
	{
		// Token: 0x06010F4E RID: 69454 RVA: 0x00646B04 File Offset: 0x00644D04
		public bool method_0(KeyValuePair<IPlayer, BotSettingsClass> x)
		{
			return x.Value.IsHaveSeen && (x.Value.EnemyLastPosition - this.requester.Transform.position).sqrMagnitude < 2500f;
		}

		// Token: 0x0400D1E5 RID: 53733
		public BotOwner requester;
	}
}
