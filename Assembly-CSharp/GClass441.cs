using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

// Token: 0x02000258 RID: 600
public class GClass441 : ABossLogic
{
	// Token: 0x1400001C RID: 28
	// (add) Token: 0x06000F4F RID: 3919 RVA: 0x002A5C54 File Offset: 0x002A3E54
	// (remove) Token: 0x06000F50 RID: 3920 RVA: 0x002A5C8C File Offset: 0x002A3E8C
	public event Action<PatrolPointContainer> OnPatrolChanged
	{
		[CompilerGenerated]
		add
		{
			Action<PatrolPointContainer> action = this.action_0;
			Action<PatrolPointContainer> action2;
			do
			{
				action2 = action;
				Action<PatrolPointContainer> value2 = (Action<PatrolPointContainer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<PatrolPointContainer>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PatrolPointContainer> action = this.action_0;
			Action<PatrolPointContainer> action2;
			do
			{
				action2 = action;
				Action<PatrolPointContainer> value2 = (Action<PatrolPointContainer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<PatrolPointContainer>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170003AB RID: 939
	// (get) Token: 0x06000F51 RID: 3921 RVA: 0x0017FE18 File Offset: 0x0017E018
	// (set) Token: 0x06000F52 RID: 3922 RVA: 0x0017FE20 File Offset: 0x0017E020
	public bool AssaultCanKill { get; set; }

	// Token: 0x170003AC RID: 940
	// (get) Token: 0x06000F53 RID: 3923 RVA: 0x0017FE29 File Offset: 0x0017E029
	// (set) Token: 0x06000F54 RID: 3924 RVA: 0x0017FE31 File Offset: 0x0017E031
	public bool SecutiryMovingClose
	{
		get
		{
			return this._secutiryMovingClose;
		}
		set
		{
			this._secutiryMovingClose = value;
		}
	}

	// Token: 0x170003AD RID: 941
	// (get) Token: 0x06000F55 RID: 3925 RVA: 0x0017FE3A File Offset: 0x0017E03A
	public float DistanceToEnemy
	{
		get
		{
			if (!this.BotOwner_0.Memory.HaveEnemy)
			{
				return 999f;
			}
			return this.BotOwner_0.Memory.GoalEnemy.Distance;
		}
	}

	// Token: 0x170003AE RID: 942
	// (get) Token: 0x06000F56 RID: 3926 RVA: 0x0017FE69 File Offset: 0x0017E069
	// (set) Token: 0x06000F57 RID: 3927 RVA: 0x0017FE71 File Offset: 0x0017E071
	public PatrolPointContainer LastPatrol { get; set; }

	// Token: 0x170003AF RID: 943
	// (get) Token: 0x06000F58 RID: 3928 RVA: 0x0017FE7A File Offset: 0x0017E07A
	// (set) Token: 0x06000F59 RID: 3929 RVA: 0x0017FE82 File Offset: 0x0017E082
	public int? AreaId { get; set; }

	// Token: 0x06000F5A RID: 3930 RVA: 0x002A5CC4 File Offset: 0x002A3EC4
	public GClass441(BotOwner owner, BotBoss bossLogic)
	{
		GClass441.Class170 @class = new GClass441.Class170();
		base..ctor(owner, bossLogic);
		@class.gclass441_0 = this;
		this.BotOwner_0.PatrollingData.PointControl.OnTargetPatrolPointSetted += this.method_3;
		@class.possibleAreas = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places.Where(new Func<AIPlaceInfo, bool>(GClass441.Class169.class169_0.method_0)).ToList<AIPlaceInfo>();
		if (@class.possibleAreas.Count > 0)
		{
			int nearEntity = GClass369.GetNearEntity(@class.possibleAreas.Count, new Func<int, Vector3>(@class.method_0));
			this.AreaId = new int?(@class.possibleAreas[nearEntity].AreaId);
		}
		this.BotOwner_0.GetPlayer.BeingHitAction += this.method_2;
		this.BotOwner_0.WeaponManager.Melee.OnEnemyHitted += this.method_1;
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_0;
	}

	// Token: 0x06000F5B RID: 3931 RVA: 0x002A5E14 File Offset: 0x002A4014
	public void method_0(BotOwner obj)
	{
		if (this.Float_2 > Time.time)
		{
			return;
		}
		this.Float_2 = Time.time + 180f;
		using (IEnumerator<BotOwner> enumerator = this.BotOwner_0.BotsController.Bots.BotOwners.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass441.Class171 @class = new GClass441.Class171();
				@class.gclass441_0 = this;
				@class.bot = enumerator.Current;
				if ((@class.bot.Position - this.BotOwner_0.Position).sqrMagnitude < 10000f && @class.bot.Settings.FileSettings.Mind.MAY_BE_CALLED_FOR_HELP)
				{
					this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 2f, new Action(@class.method_0));
				}
			}
		}
	}

	// Token: 0x06000F5C RID: 3932 RVA: 0x002A5F10 File Offset: 0x002A4110
	public void method_1(BotOwner arg1, Player person)
	{
		ActiveHealthController activeHealthController = person.HealthController as ActiveHealthController;
		if (activeHealthController != null)
		{
			activeHealthController.AddMisfireEffect(new float?(5f), true);
			activeHealthController.AddStaminaZeroffect(new float?(0.2f));
		}
	}

	// Token: 0x06000F5D RID: 3933 RVA: 0x0017FE8B File Offset: 0x0017E08B
	public void method_2(DamageInfoStruct info, EBodyPart arg2, float arg3)
	{
		if (!info.HaveOwner)
		{
			return;
		}
		if (!info.Player.IsAI)
		{
			return;
		}
		info.Player.AIData.BotOwner.ShootData.BlockFor(1f);
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x002A5F50 File Offset: 0x002A4150
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossCoverScouts, this.BotOwner_0.SpawnProfileData);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossCoverScouts, pointChooser);
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x0017FEC4 File Offset: 0x0017E0C4
	public override void Activate()
	{
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x0017FEC6 File Offset: 0x0017E0C6
	public override void BossLogicUpdate()
	{
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x0017FEC8 File Offset: 0x0017E0C8
	public Vector3 GetOffset()
	{
		this.Vector3_0 = GClass855.Rotate90(this.Vector3_0, GClass855.SideTurn.right);
		return this.Vector3_0;
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x0017FEE2 File Offset: 0x0017E0E2
	public void method_3(PatrolPointContainer point)
	{
		this.LastPatrol = point;
		Action<PatrolPointContainer> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(point);
	}

	// Token: 0x06000F63 RID: 3939 RVA: 0x002A5F88 File Offset: 0x002A4188
	public override void Dispose()
	{
		if (this.BotOwner_0 == null)
		{
			return;
		}
		if (this.BotOwner_0.GetPlayer != null)
		{
			this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_2;
		}
		if (this.BotOwner_0.WeaponManager != null && this.BotOwner_0.WeaponManager.Melee != null)
		{
			this.BotOwner_0.WeaponManager.Melee.OnEnemyHitted -= this.method_1;
		}
		if (this.BotOwner_0.Memory != null)
		{
			this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_0;
		}
		PatrollingData patrollingData = this.BotOwner_0.PatrollingData;
		if (((patrollingData != null) ? patrollingData.PointControl : null) != null)
		{
			this.BotOwner_0.PatrollingData.PointControl.OnTargetPatrolPointSetted -= this.method_3;
		}
	}

	// Token: 0x06000F64 RID: 3940 RVA: 0x002A6078 File Offset: 0x002A4278
	public void MyAssaultCheckProtect(bool protectBoss)
	{
		if (protectBoss == this.Bool_1)
		{
			return;
		}
		if (this.Float_1 > Time.time)
		{
			return;
		}
		this.Bool_1 = protectBoss;
		this.Float_1 = Time.time + 20f;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			GClass344 gclass = this.BotOwner_0.BotsGroup.Member(i).Brain.BaseBrain as GClass344;
			if (gclass != null)
			{
				gclass.SetProtect(this.Bool_1);
			}
		}
	}

	// Token: 0x04000CD0 RID: 3280
	public bool _secutiryMovingClose;

	// Token: 0x04000CD1 RID: 3281
	[NonSerialized]
	public Vector3 Vector3_0 = new Vector3(1f, 0f, 0f);

	// Token: 0x04000CD2 RID: 3282
	[CompilerGenerated]
	private Action<PatrolPointContainer> action_0;

	// Token: 0x04000CD3 RID: 3283
	[NonSerialized]
	public const float Float_0 = 10000f;

	// Token: 0x04000CD4 RID: 3284
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000CD5 RID: 3285
	[CompilerGenerated]
	[NonSerialized]
	public PatrolPointContainer PatrolPointContainer_0;

	// Token: 0x04000CD6 RID: 3286
	[CompilerGenerated]
	[NonSerialized]
	public int? Nullable_0;

	// Token: 0x04000CD7 RID: 3287
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000CD8 RID: 3288
	[NonSerialized]
	public float Float_2;

	// Token: 0x04000CD9 RID: 3289
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0200225C RID: 8796
	[CompilerGenerated]
	[Serializable]
	public class Class169
	{
		// Token: 0x06010E1F RID: 69151 RVA: 0x0022F95F File Offset: 0x0022DB5F
		public bool method_0(AIPlaceInfo x)
		{
			return x.InfoLogicAllEnemy is AIPlaceInfoLogicKolontay;
		}

		// Token: 0x0400D081 RID: 53377
		public static readonly GClass441.Class169 class169_0 = new GClass441.Class169();

		// Token: 0x0400D082 RID: 53378
		public static Func<AIPlaceInfo, bool> func_0;
	}

	// Token: 0x0200225D RID: 8797
	[CompilerGenerated]
	public class Class170
	{
		// Token: 0x06010E21 RID: 69153 RVA: 0x0022F977 File Offset: 0x0022DB77
		public Vector3 method_0(int i)
		{
			return this.possibleAreas[i].transform.position - this.gclass441_0.BotOwner_0.Position;
		}

		// Token: 0x0400D083 RID: 53379
		public GClass441 gclass441_0;

		// Token: 0x0400D084 RID: 53380
		public List<AIPlaceInfo> possibleAreas;
	}

	// Token: 0x0200225E RID: 8798
	[CompilerGenerated]
	public class Class171
	{
		// Token: 0x06010E23 RID: 69155 RVA: 0x0022F9AC File Offset: 0x0022DBAC
		public void method_0()
		{
			this.bot.CalledData.TryCall(new CallEnemyTargetInfo(), this.gclass441_0.BotOwner_0, false);
		}

		// Token: 0x0400D085 RID: 53381
		public BotOwner bot;

		// Token: 0x0400D086 RID: 53382
		public GClass441 gclass441_0;
	}
}
