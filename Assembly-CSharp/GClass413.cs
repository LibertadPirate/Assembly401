using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using UnityEngine;

// Token: 0x0200021D RID: 541
public class GClass413
{
	// Token: 0x1400000F RID: 15
	// (add) Token: 0x06000CF0 RID: 3312 RVA: 0x0029BD44 File Offset: 0x00299F44
	// (remove) Token: 0x06000CF1 RID: 3313 RVA: 0x0029BD7C File Offset: 0x00299F7C
	public event Action<GClass413> OnPairDataStops
	{
		[CompilerGenerated]
		add
		{
			Action<GClass413> action = this.action_0;
			Action<GClass413> action2;
			do
			{
				action2 = action;
				Action<GClass413> value2 = (Action<GClass413>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass413>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass413> action = this.action_0;
			Action<GClass413> action2;
			do
			{
				action2 = action;
				Action<GClass413> value2 = (Action<GClass413>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass413>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0017E319 File Offset: 0x0017C519
	// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0017E321 File Offset: 0x0017C521
	public float EndTime { get; set; }

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0017E32A File Offset: 0x0017C52A
	public IPlayer Person1 { get; }

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x0017E332 File Offset: 0x0017C532
	public IPlayer Person2 { get; }

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0017E33A File Offset: 0x0017C53A
	// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x0017E342 File Offset: 0x0017C542
	public float Dist { get; set; }

	// Token: 0x17000353 RID: 851
	// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0017E34B File Offset: 0x0017C54B
	// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x0017E353 File Offset: 0x0017C553
	public Vector3 Dir { get; set; }

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0017E35C File Offset: 0x0017C55C
	// (set) Token: 0x06000CFB RID: 3323 RVA: 0x0017E364 File Offset: 0x0017C564
	public EBotPairActionType ActionType { get; set; }

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0017E36D File Offset: 0x0017C56D
	// (set) Token: 0x06000CFD RID: 3325 RVA: 0x0017E375 File Offset: 0x0017C575
	public bool CanInteract { get; set; }

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0017E37E File Offset: 0x0017C57E
	// (set) Token: 0x06000CFF RID: 3327 RVA: 0x0017E386 File Offset: 0x0017C586
	public bool ShallStop { get; set; }

	// Token: 0x06000D00 RID: 3328 RVA: 0x0029BDB4 File Offset: 0x00299FB4
	public GClass413(IPlayer person1, IPlayer person2)
	{
		this.Person1 = person1;
		this.Person2 = person2;
		this.method_3();
		this.Bool_0 = ((this.Person1.IsAI && !this.Person2.IsAI) || (!this.Person1.IsAI && this.Person2.IsAI));
		this.CanInteract = true;
		if (this.Person1.IsAI && this.Person2.IsAI)
		{
			BotOwner botOwner = this.Person1.AIData.BotOwner;
			BotOwner botOwner2 = this.Person2.AIData.BotOwner;
			this.method_0(botOwner, botOwner2);
			this.method_0(botOwner2, botOwner);
		}
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x0029BE6C File Offset: 0x0029A06C
	public void ManualUpdate()
	{
		if (this.Bool_0)
		{
			this.method_1();
		}
		this.method_3();
		if (this.EndTime < Time.time && this.ActionType != EBotPairActionType.none)
		{
			this._nextUpdateTime = Time.time + LocalBotSettingsProviderClass.Core.PERIOD_NEXT_ACTION_SEC;
			this.ActionType = EBotPairActionType.none;
			Action<GClass413> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this);
		}
	}

	// Token: 0x06000D02 RID: 3330 RVA: 0x0017E38F File Offset: 0x0017C58F
	public IPlayer GetAnother(IPlayer gamePerson)
	{
		if (this.Person1 != gamePerson)
		{
			return this.Person1;
		}
		return this.Person2;
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x0017E3A7 File Offset: 0x0017C5A7
	public void SetAction(EBotPairActionType clap, float length, bool shallStop)
	{
		this.ShallStop = shallStop;
		this.ActionType = clap;
		this.EndTime = Time.time + length;
		this._nextUpdateTime = Time.time + LocalBotSettingsProviderClass.Core.PERIOD_NEXT_ACTION_SEC;
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x0017E3DA File Offset: 0x0017C5DA
	public bool CanDoSign()
	{
		return this._nextUpdateTime < Time.time;
	}

	// Token: 0x06000D05 RID: 3333 RVA: 0x0017E3E9 File Offset: 0x0017C5E9
	public void StopPosibleInteractions()
	{
		this.CanInteract = false;
	}

	// Token: 0x06000D06 RID: 3334 RVA: 0x0017E3F2 File Offset: 0x0017C5F2
	public bool AllAlive()
	{
		return this.Person1.HealthController.IsAlive && this.Person2.HealthController.IsAlive;
	}

	// Token: 0x06000D07 RID: 3335 RVA: 0x0017E418 File Offset: 0x0017C618
	public void method_0(BotOwner bot1, BotOwner bot2)
	{
		if (bot1.Boss.IamBoss && bot1.Boss.Followers.Contains(bot2))
		{
			this.CanInteract = false;
		}
	}

	// Token: 0x06000D08 RID: 3336 RVA: 0x0029BED0 File Offset: 0x0029A0D0
	public void method_1()
	{
		if (this.Dist > LocalBotSettingsProviderClass.Core.DIST_TO_BECOME_ENEMY)
		{
			return;
		}
		Vector3 vector = GClass855.NormalizeFastSelf(this.Dir);
		if (!GClass855.IsAngLessNormalized(this.Person1.LookDirection, -vector, 0.1736482f))
		{
			return;
		}
		if (!GClass855.IsAngLessNormalized(this.Person2.LookDirection, vector, 0.1736482f))
		{
			return;
		}
		if (this.Person1.IsAI)
		{
			this.method_2(this.Person1.AIData.BotOwner, this.Person2);
			return;
		}
		if (this.Person2.IsAI)
		{
			this.method_2(this.Person2.AIData.BotOwner, this.Person1);
		}
	}

	// Token: 0x06000D09 RID: 3337 RVA: 0x0029BF88 File Offset: 0x0029A188
	public void method_2(BotOwner bot, IPlayer person)
	{
		GClass413.Class155 @class = new GClass413.Class155();
		@class.person = person;
		if (bot.Memory.IsPeace && !bot.BotRequestController.HaveActivatedRequests())
		{
			GClass641.IBotTimer botTimer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)LocalBotSettingsProviderClass.Core.DELAY_BEFORE_ENEMY), false);
			bot.Gesture.TryGestus(EInteraction.GetOffGesture, false);
			@class.botGroup = bot.BotsGroup;
			botTimer.OnTimer += @class.method_0;
		}
	}

	// Token: 0x06000D0A RID: 3338 RVA: 0x0029C008 File Offset: 0x0029A208
	public void method_3()
	{
		this.Dir = this.Person1.Position - this.Person2.Position;
		this.Dist = this.Dir.magnitude;
	}

	// Token: 0x04000B52 RID: 2898
	public float _nextUpdateTime;

	// Token: 0x04000B53 RID: 2899
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000B54 RID: 2900
	[CompilerGenerated]
	private Action<GClass413> action_0;

	// Token: 0x04000B55 RID: 2901
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000B56 RID: 2902
	[CompilerGenerated]
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x04000B57 RID: 2903
	[CompilerGenerated]
	[NonSerialized]
	public IPlayer Iplayer_1;

	// Token: 0x04000B58 RID: 2904
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000B59 RID: 2905
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000B5A RID: 2906
	[CompilerGenerated]
	[NonSerialized]
	public EBotPairActionType EbotPairActionType_0;

	// Token: 0x04000B5B RID: 2907
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000B5C RID: 2908
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0200224C RID: 8780
	[CompilerGenerated]
	public class Class155
	{
		// Token: 0x06010DF9 RID: 69113 RVA: 0x0022F796 File Offset: 0x0022D996
		public void method_0()
		{
			this.botGroup.AddEnemy(this.person, EBotEnemyCause.pairLogic);
		}

		// Token: 0x0400D05B RID: 53339
		public IPlayer person;

		// Token: 0x0400D05C RID: 53340
		public BotsGroup botGroup;
	}
}
