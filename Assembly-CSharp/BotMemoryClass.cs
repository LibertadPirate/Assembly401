using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000F28 RID: 3880
public class BotMemoryClass
{
	// Token: 0x1400019A RID: 410
	// (add) Token: 0x060078CE RID: 30926 RVA: 0x004630A4 File Offset: 0x004612A4
	// (remove) Token: 0x060078CF RID: 30927 RVA: 0x004630DC File Offset: 0x004612DC
	public event Action<IPlayer> OnAddEnemy
	{
		[CompilerGenerated]
		add
		{
			Action<IPlayer> action = this.action_0;
			Action<IPlayer> action2;
			do
			{
				action2 = action;
				Action<IPlayer> value2 = (Action<IPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayer>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPlayer> action = this.action_0;
			Action<IPlayer> action2;
			do
			{
				action2 = action;
				Action<IPlayer> value2 = (Action<IPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayer>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400019B RID: 411
	// (add) Token: 0x060078D0 RID: 30928 RVA: 0x00463114 File Offset: 0x00461314
	// (remove) Token: 0x060078D1 RID: 30929 RVA: 0x0046314C File Offset: 0x0046134C
	public event Action<BotOwner> OnGoalEnemyChanged
	{
		[CompilerGenerated]
		add
		{
			Action<BotOwner> action = this.action_1;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BotOwner> action = this.action_1;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400019C RID: 412
	// (add) Token: 0x060078D2 RID: 30930 RVA: 0x00463184 File Offset: 0x00461384
	// (remove) Token: 0x060078D3 RID: 30931 RVA: 0x004631BC File Offset: 0x004613BC
	public event Action<bool, CustomNavigationPoint> OnInCoverChange
	{
		[CompilerGenerated]
		add
		{
			Action<bool, CustomNavigationPoint> action = this.action_2;
			Action<bool, CustomNavigationPoint> action2;
			do
			{
				action2 = action;
				Action<bool, CustomNavigationPoint> value2 = (Action<bool, CustomNavigationPoint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool, CustomNavigationPoint>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool, CustomNavigationPoint> action = this.action_2;
			Action<bool, CustomNavigationPoint> action2;
			do
			{
				action2 = action;
				Action<bool, CustomNavigationPoint> value2 = (Action<bool, CustomNavigationPoint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool, CustomNavigationPoint>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400019D RID: 413
	// (add) Token: 0x060078D4 RID: 30932 RVA: 0x004631F4 File Offset: 0x004613F4
	// (remove) Token: 0x060078D5 RID: 30933 RVA: 0x0046322C File Offset: 0x0046142C
	public event Action<bool> OnPeaceChange
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_3;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_3;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400019E RID: 414
	// (add) Token: 0x060078D6 RID: 30934 RVA: 0x00463264 File Offset: 0x00461464
	// (remove) Token: 0x060078D7 RID: 30935 RVA: 0x0046329C File Offset: 0x0046149C
	public event Action<Vector3?> OnSpottedByHit
	{
		[CompilerGenerated]
		add
		{
			Action<Vector3?> action = this.action_4;
			Action<Vector3?> action2;
			do
			{
				action2 = action;
				Action<Vector3?> value2 = (Action<Vector3?>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3?>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Vector3?> action = this.action_4;
			Action<Vector3?> action2;
			do
			{
				action2 = action;
				Action<Vector3?> value2 = (Action<Vector3?>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3?>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400019F RID: 415
	// (add) Token: 0x060078D8 RID: 30936 RVA: 0x004632D4 File Offset: 0x004614D4
	// (remove) Token: 0x060078D9 RID: 30937 RVA: 0x0046330C File Offset: 0x0046150C
	public event Action<BotOwner, IPlayer> OnBulletNear
	{
		[CompilerGenerated]
		add
		{
			Action<BotOwner, IPlayer> action = this.action_5;
			Action<BotOwner, IPlayer> action2;
			do
			{
				action2 = action;
				Action<BotOwner, IPlayer> value2 = (Action<BotOwner, IPlayer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner, IPlayer>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BotOwner, IPlayer> action = this.action_5;
			Action<BotOwner, IPlayer> action2;
			do
			{
				action2 = action;
				Action<BotOwner, IPlayer> value2 = (Action<BotOwner, IPlayer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner, IPlayer>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001117 RID: 4375
	// (get) Token: 0x060078DA RID: 30938 RVA: 0x001C90C6 File Offset: 0x001C72C6
	public CustomNavigationPoint CurCustomCoverPoint
	{
		get
		{
			return this.BotCurrentCoverInfo.CovPoint;
		}
	}

	// Token: 0x17001118 RID: 4376
	// (get) Token: 0x060078DB RID: 30939 RVA: 0x001C90D3 File Offset: 0x001C72D3
	// (set) Token: 0x060078DC RID: 30940 RVA: 0x001C90DB File Offset: 0x001C72DB
	public GClass579 LastDamageData { get; set; }

	// Token: 0x17001119 RID: 4377
	// (get) Token: 0x060078DD RID: 30941 RVA: 0x001C90E4 File Offset: 0x001C72E4
	public bool LastDamageDataActive
	{
		get
		{
			return this.LastDamageData != null && this.LastDamageData.IsActive();
		}
	}

	// Token: 0x1700111A RID: 4378
	// (get) Token: 0x060078DE RID: 30942 RVA: 0x001C90FB File Offset: 0x001C72FB
	public bool IsDamaged
	{
		get
		{
			return this.Float_1 > Time.time;
		}
	}

	// Token: 0x1700111B RID: 4379
	// (get) Token: 0x060078DF RID: 30943 RVA: 0x001C910A File Offset: 0x001C730A
	// (set) Token: 0x060078E0 RID: 30944 RVA: 0x001C9112 File Offset: 0x001C7312
	public float ComeToCoverTime { get; set; }

	// Token: 0x1700111C RID: 4380
	// (get) Token: 0x060078E1 RID: 30945 RVA: 0x001C911B File Offset: 0x001C731B
	public float LeaveCoverTime
	{
		get
		{
			return this.BotCurrentCoverInfo.LeaveCoverTime;
		}
	}

	// Token: 0x1700111D RID: 4381
	// (get) Token: 0x060078E2 RID: 30946 RVA: 0x001C9128 File Offset: 0x001C7328
	// (set) Token: 0x060078E3 RID: 30947 RVA: 0x001C9130 File Offset: 0x001C7330
	public float LastTimeHit { get; set; } = -1000f;

	// Token: 0x1700111E RID: 4382
	// (get) Token: 0x060078E4 RID: 30948 RVA: 0x001C9139 File Offset: 0x001C7339
	// (set) Token: 0x060078E5 RID: 30949 RVA: 0x001C9141 File Offset: 0x001C7341
	public Vector3 LastHitPos { get; set; }

	// Token: 0x1700111F RID: 4383
	// (get) Token: 0x060078E6 RID: 30950 RVA: 0x001C914A File Offset: 0x001C734A
	// (set) Token: 0x060078E7 RID: 30951 RVA: 0x001C9152 File Offset: 0x001C7352
	public float EnemySetTime { get; set; }

	// Token: 0x17001120 RID: 4384
	// (get) Token: 0x060078E8 RID: 30952 RVA: 0x001C915B File Offset: 0x001C735B
	// (set) Token: 0x060078E9 RID: 30953 RVA: 0x001C9163 File Offset: 0x001C7363
	public bool ShallRunIfNoAmmo { get; set; }

	// Token: 0x17001121 RID: 4385
	// (get) Token: 0x060078EA RID: 30954 RVA: 0x001C916C File Offset: 0x001C736C
	public bool ShallChangeCoverToFindEnemy
	{
		get
		{
			return Time.time - this.ComeToCoverTime > this.BotOwner_0.Settings.FileSettings.Cover.WAIT_INT_COVER_FINDING_ENEMY;
		}
	}

	// Token: 0x17001122 RID: 4386
	// (get) Token: 0x060078EB RID: 30955 RVA: 0x001C9196 File Offset: 0x001C7396
	// (set) Token: 0x060078EC RID: 30956 RVA: 0x001C919E File Offset: 0x001C739E
	public EnemyInfo LastEnemy { get; set; }

	// Token: 0x17001123 RID: 4387
	// (get) Token: 0x060078ED RID: 30957 RVA: 0x001C91A7 File Offset: 0x001C73A7
	// (set) Token: 0x060078EE RID: 30958 RVA: 0x00463344 File Offset: 0x00461544
	public bool IsInCover
	{
		get
		{
			return this.CurCustomCoverPoint != null && this.Bool_0;
		}
		set
		{
			if (value == this.Bool_0)
			{
				return;
			}
			if (value)
			{
				if (this.CurCustomCoverPoint == null)
				{
					return;
				}
				this.ComeToCoverTime = Time.time;
				this.BotOwner_0.DangerPointsData.SetAllDangerNull();
				this.BotOwner_0.Sprint(false, true);
				this.BotCurrentCoverInfo.ComeToCover();
			}
			else if (this.Bool_0)
			{
				this.BotOwner_0.BotPersonalStats.LeaveCover();
				this.BotCurrentCoverInfo.Leaved();
			}
			this.Bool_0 = value;
			if (this.Bool_0)
			{
				Action<bool, CustomNavigationPoint> action = this.action_2;
				if (action == null)
				{
					return;
				}
				action(this.Bool_0, this.CurCustomCoverPoint);
			}
		}
	}

	// Token: 0x17001124 RID: 4388
	// (get) Token: 0x060078EF RID: 30959 RVA: 0x001C91B9 File Offset: 0x001C73B9
	// (set) Token: 0x060078F0 RID: 30960 RVA: 0x004633EC File Offset: 0x004615EC
	public EnemyInfo GoalEnemy
	{
		get
		{
			return this.EnemyInfo_0;
		}
		set
		{
			if (this.EnemyInfo_0 == value)
			{
				return;
			}
			if (value == null || (this.EnemyInfo_0 != value && this.BotOwner_0.HealthController.IsAlive))
			{
				this.BotOwner_0.AimingManager.CurrentAiming.LoseTarget();
			}
			if (this.EnemyInfo_0 != null)
			{
				Singleton<GameWorld>.Instance.GetEverExistedPlayerByID(this.EnemyInfo_0.Person.ProfileId).BeingHitAction -= this.method_4;
				this.LastEnemy = this.EnemyInfo_0;
			}
			bool flag = this.EnemyInfo_0 != value;
			this.EnemyInfo_0 = value;
			if (this.EnemyInfo_0 != null)
			{
				Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.EnemyInfo_0.Person.ProfileId).BeingHitAction += this.method_4;
				this.method_0();
			}
			if (this.action_1 != null && flag)
			{
				this.action_1(this.BotOwner_0);
			}
			if (this.EnemyInfo_0 != null)
			{
				this.EnemySetTime = Time.time;
				if (!this.EnemyInfo_0.IsVisible)
				{
					this.BotOwner_0.AimingManager.CurrentAiming.LoseTarget();
				}
			}
			if (value != null)
			{
				this.DangerData.TargetNull();
				return;
			}
			this.method_6();
		}
	}

	// Token: 0x060078F1 RID: 30961 RVA: 0x0046352C File Offset: 0x0046172C
	public void method_0()
	{
		if (this.EnemyInfo_0 == null)
		{
			return;
		}
		if (Time.time - this.EnemyInfo_0.PersonalLastSeenTime >= 5f)
		{
			return;
		}
		foreach (BotOwner botOwner in this.BotOwner_0.BotsGroup.BotGame.BotsController.Bots.BotOwners)
		{
			if (this.BotOwner_0.SDistTo(botOwner.Position) < this.BotOwner_0.Settings.FileSettings.Mind.SDIST_TO_DELIVER_INFO_WHEN_ENEMY)
			{
				botOwner.BotsGroup.ReportAboutEnemy(this.EnemyInfo_0.Person, EEnemyPartVisibleType.Visible, botOwner);
			}
		}
	}

	// Token: 0x17001125 RID: 4389
	// (get) Token: 0x060078F2 RID: 30962 RVA: 0x001C91C1 File Offset: 0x001C73C1
	// (set) Token: 0x060078F3 RID: 30963 RVA: 0x001C91C9 File Offset: 0x001C73C9
	public float LastEnemyTimeSeen { get; set; }

	// Token: 0x17001126 RID: 4390
	// (get) Token: 0x060078F4 RID: 30964 RVA: 0x001C91D2 File Offset: 0x001C73D2
	// (set) Token: 0x060078F5 RID: 30965 RVA: 0x001C91DA File Offset: 0x001C73DA
	public bool IsPeace { get; set; } = true;

	// Token: 0x17001127 RID: 4391
	// (get) Token: 0x060078F6 RID: 30966 RVA: 0x001C91E3 File Offset: 0x001C73E3
	// (set) Token: 0x060078F7 RID: 30967 RVA: 0x001C91EB File Offset: 0x001C73EB
	public bool AttackImmediately { get; set; }

	// Token: 0x17001128 RID: 4392
	// (get) Token: 0x060078F8 RID: 30968 RVA: 0x001C91F4 File Offset: 0x001C73F4
	// (set) Token: 0x060078F9 RID: 30969 RVA: 0x001C91FC File Offset: 0x001C73FC
	public float UnderFireTime { get; set; } = -900000f;

	// Token: 0x17001129 RID: 4393
	// (get) Token: 0x060078FA RID: 30970 RVA: 0x001C9205 File Offset: 0x001C7405
	public bool IsUnderFire
	{
		get
		{
			return this.Float_4 > Time.time;
		}
	}

	// Token: 0x1700112A RID: 4394
	// (get) Token: 0x060078FB RID: 30971 RVA: 0x001C9214 File Offset: 0x001C7414
	public bool HaveEnemy
	{
		get
		{
			return this.GoalEnemy != null;
		}
	}

	// Token: 0x1700112B RID: 4395
	// (get) Token: 0x060078FC RID: 30972 RVA: 0x001C921F File Offset: 0x001C741F
	public bool HaveGoal
	{
		get
		{
			return this.GoalTarget.HaveMainTarget();
		}
	}

	// Token: 0x060078FD RID: 30973 RVA: 0x004635F8 File Offset: 0x004617F8
	public BotMemoryClass(BotOwner owner, BotsGroup botsGroup)
	{
		this.GoalTarget = new GoalTargetClass(owner);
		this.BotLastBlindEffectModifierClass = new BotLastBlindEffectModifierClass(1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f);
		this.botObserveData = new BotObserveDataClass(owner);
		this.DangerData = new DangerDataClass();
		this.BotCurrentCoverInfo = new BotCurrentCoverInfoClass(owner);
		this.BotOwner_0 = owner;
		this.BotsGroup_0 = botsGroup;
	}

	// Token: 0x060078FE RID: 30974 RVA: 0x004636A0 File Offset: 0x004618A0
	public void method_1(IEffect obj)
	{
		if (obj is GInterface342)
		{
			EBodyPart bodyPart = obj.BodyPart;
			if (bodyPart - EBodyPart.LeftArm <= 1)
			{
				this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.HandBroken);
				return;
			}
			if (bodyPart - EBodyPart.LeftLeg > 1)
			{
				return;
			}
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.LegBroken);
		}
	}

	// Token: 0x060078FF RID: 30975 RVA: 0x004636F0 File Offset: 0x004618F0
	public void Spotted(bool byHit, Vector3? from = null, float? secToBeSpotted = null)
	{
		if (this.IsInCover)
		{
			if (this.CurCustomCoverPoint.AlwaysGood && this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.marksman)
			{
				return;
			}
			float period = secToBeSpotted ?? this.BotOwner_0.Settings.FileSettings.Cover.MAX_SPOTTED_TIME_SEC;
			foreach (CustomNavigationPoint customNavigationPoint in this.BotOwner_0.BotsGroup.CoverPointMaster.GetClosePoints(this.BotOwner_0.Transform.position, this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Cover.SPOTTED_COVERS_RADIUS))
			{
				customNavigationPoint.Spotted(period);
			}
			this.IsInCover = false;
			this.BotCurrentCoverInfo.Spotted();
			if (byHit && from != null && (this.GoalEnemy == null || this.GoalEnemy.Distance > this.BotOwner_0.LookSensor.MaxShootDist))
			{
				this.BotOwner_0.DangerPointsData.AddPointOfDanger(new PlaceForCheck(from.Value, PlaceForCheckType.simple), true);
			}
			if (byHit)
			{
				Action<Vector3?> action = this.action_4;
				if (action != null)
				{
					action(from);
				}
			}
		}
		this.BotOwner_0.WeaponManager.Stationary.Spotted();
	}

	// Token: 0x06007900 RID: 30976 RVA: 0x001C922C File Offset: 0x001C742C
	public bool LastEnemyVisionOld(float delta)
	{
		return Time.time - this.Float_0 > delta;
	}

	// Token: 0x06007901 RID: 30977 RVA: 0x00463870 File Offset: 0x00461A70
	public void SetCoverPoints(CustomNavigationPoint value, string debugdata = "")
	{
		if (value != null && value == this.CurCustomCoverPoint)
		{
			return;
		}
		this.BotCurrentCoverInfo.SetCover(value, true);
		if (this.CurCustomCoverPoint != null)
		{
			this.CurCustomCoverPoint.SetOwner(this.BotOwner_0);
			float sqrMagnitude = (this.CurCustomCoverPoint.Position - this.BotOwner_0.Transform.position).sqrMagnitude;
			this.IsInCover = (sqrMagnitude < 1f);
		}
	}

	// Token: 0x06007902 RID: 30978 RVA: 0x001C923D File Offset: 0x001C743D
	public void LoseVisionCurrentEnemy()
	{
		this.Float_0 = Time.time;
	}

	// Token: 0x06007903 RID: 30979 RVA: 0x004638E8 File Offset: 0x00461AE8
	public void CheckIsInCover2()
	{
		if (this.CurCustomCoverPoint != null)
		{
			float sqrMagnitude = (this.CurCustomCoverPoint.Position - this.BotOwner_0.Transform.position).sqrMagnitude;
			this.IsInCover = (sqrMagnitude < 1.6f);
			return;
		}
		this.IsInCover = false;
	}

	// Token: 0x06007904 RID: 30980 RVA: 0x001C924A File Offset: 0x001C744A
	public void ManualUpdate(float deltaTime)
	{
		this.method_7();
		this.method_2();
	}

	// Token: 0x06007905 RID: 30981 RVA: 0x001C9258 File Offset: 0x001C7458
	public void method_2()
	{
		if (this.Float_2 > Time.time)
		{
			return;
		}
		this.Float_2 = Time.time + 2f;
		this.CheckIsPeace();
	}

	// Token: 0x06007906 RID: 30982 RVA: 0x0046393C File Offset: 0x00461B3C
	public void DeleteInfoAboutEnemy(IPlayer gamePerson)
	{
		if (gamePerson == null)
		{
			return;
		}
		EnemyInfo enemyInfo;
		if (!this.BotOwner_0.EnemiesController.EnemyInfos.TryGetValue(gamePerson, out enemyInfo))
		{
			return;
		}
		if (enemyInfo != null)
		{
			this.BotOwner_0.EnemiesController.Remove(gamePerson);
		}
		if (this.GoalEnemy != null && this.GoalEnemy.Person == gamePerson)
		{
			this.GoalEnemy = null;
		}
		if (this.LastEnemy != null && this.LastEnemy.Person == gamePerson)
		{
			this.LastEnemy = null;
		}
		Player everExistedPlayerByID = Singleton<GameWorld>.Instance.GetEverExistedPlayerByID(gamePerson.ProfileId);
		this.BotOwner_0.Boss.DeletePlayer(everExistedPlayerByID);
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null)
		{
			curRequest.PlayerDestroy(everExistedPlayerByID);
		}
		this.BotOwner_0.PeacefulActions.RemovePlayer(gamePerson);
		if (everExistedPlayerByID != null)
		{
			string nickname = everExistedPlayerByID.Profile.Nickname;
		}
		if (this.BotOwner_0 != null)
		{
			this.BotOwner_0.Id.ToString();
		}
	}

	// Token: 0x06007907 RID: 30983 RVA: 0x00463A3C File Offset: 0x00461C3C
	public void AddEnemy([NotNull] IPlayer enemy, BotSettingsClass groupInfo, bool onActivation)
	{
		BotMemoryClass.Class1095 @class = new BotMemoryClass.Class1095();
		@class.BotMemoryClass = this;
		@class.enemy = enemy;
		if (@class.enemy.Id == this.BotOwner_0.GetPlayer.Id)
		{
			return;
		}
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			if (this.BotOwner_0.BotsGroup.Member(i).GetPlayer.Id == @class.enemy.Id)
			{
				return;
			}
		}
		if (this.BotOwner_0.EnemiesController.EnemyInfos.ContainsKey(@class.enemy))
		{
			return;
		}
		if (@class.enemy.Transform == null || !@class.enemy.HealthController.IsAlive)
		{
			return;
		}
		EnemyInfo enemyInfo = this.BotOwner_0.EnemiesController.AddNew(this.BotsGroup_0, @class.enemy, groupInfo);
		this.BotOwner_0.EnemiesController.SetInfo(@class.enemy, enemyInfo);
		this.BotOwner_0.BotRequestController.RemoveAllRequestByRequester(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(@class.enemy.ProfileId));
		@class.enemy.HealthController.DiedEvent += @class.method_0;
		float sqrMagnitude = (this.BotOwner_0.Position - @class.enemy.Position).sqrMagnitude;
		if (!onActivation && sqrMagnitude < 625f && !this.BotOwner_0.Memory.HaveEnemy && GClass369.CanShoot(this.BotOwner_0, enemyInfo))
		{
			enemyInfo.SetVisible(true);
			this.BotOwner_0.Memory.GoalEnemy = enemyInfo;
		}
		Action<IPlayer> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(@class.enemy);
	}

	// Token: 0x06007908 RID: 30984 RVA: 0x00463BFC File Offset: 0x00461DFC
	public string MessageInfo(bool withN = true)
	{
		string str = "";
		if (this.GoalTarget.HavePlaceTarget() && this.GoalEnemy == null)
		{
			str = "T: " + ((double)Time.time - this.GoalTarget.CreatedTime).ToString("0.00") + "  " + this.GoalTarget.Type.ToString();
		}
		if (this.GoalEnemy != null)
		{
			str = "E: " + this.GoalEnemy.CanShoot.ToString() + " Visible:" + this.GoalEnemy.IsVisible.ToString();
		}
		return str + "\n ComeTo:" + this.IsInCover.ToString();
	}

	// Token: 0x06007909 RID: 30985 RVA: 0x001C927F File Offset: 0x001C747F
	public void SetLastTimeSeeEnemy()
	{
		this.LastEnemyTimeSeen = Time.time;
	}

	// Token: 0x0600790A RID: 30986 RVA: 0x001C928C File Offset: 0x001C748C
	public void RemovePlaceForCheck(List<PlaceForCheck> list)
	{
		if (list.Contains(this.CurrentPlaceForCheck))
		{
			this.CurrentPlaceForCheck = null;
		}
	}

	// Token: 0x0600790B RID: 30987 RVA: 0x00463CC8 File Offset: 0x00461EC8
	public void Activate()
	{
		this.ActivatedPos = this.BotOwner_0.Transform.position;
		this.BotOwner_0.Memory.CheckIsPeace();
		this.ShallRunIfNoAmmo = GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Move.CHANCE_TO_RUN_IF_NO_AMMO_0_100);
		this.BotsGroup_0.AddMember(this.BotOwner_0, true);
		this.BotOwner_0.GetPlayer.HealthController.EffectStartedEvent += this.method_1;
	}

	// Token: 0x0600790C RID: 30988 RVA: 0x001C92A3 File Offset: 0x001C74A3
	public bool ComeToPoint()
	{
		this.IsInCover = true;
		return true;
	}

	// Token: 0x0600790D RID: 30989 RVA: 0x00463D54 File Offset: 0x00461F54
	public void GetHit(DamageInfoStruct damageInfo)
	{
		BotMemoryClass.Class1096 @class = new BotMemoryClass.Class1096();
		@class.BotMemoryClass = this;
		@class.damageInfo = damageInfo;
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			this.method_8(@class.damageInfo);
			return;
		}
		float num;
		if (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget())
		{
			num = this.BotOwner_0.Settings.FileSettings.Mind.HIT_DELAY_WHEN_HAVE_SMT;
		}
		else
		{
			num = this.BotOwner_0.Settings.FileSettings.Mind.HIT_DELAY_WHEN_PEACE;
		}
		if (num > 0f)
		{
			StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)num), false).OnTimer += @class.method_0;
			return;
		}
		this.method_8(@class.damageInfo);
	}

	// Token: 0x0600790E RID: 30990 RVA: 0x00463E20 File Offset: 0x00462020
	public void SetPanicPoint(PlaceForCheck placeForCheck, bool realDanger)
	{
		if (this.BotOwner_0.Boss.IamBoss)
		{
			return;
		}
		if (this.GoalEnemy == null)
		{
			float magnitude = (this.BotOwner_0.Transform.position - placeForCheck.BasePoint).magnitude;
			if (magnitude < this.BotOwner_0.Settings.FileSettings.Hearing.BOT_CLOSE_PANIC_DIST)
			{
				if (!Physics.Raycast(new Ray(this.BotOwner_0.MyHead.position, placeForCheck.BasePoint), magnitude, LayerMaskClass.HighPolyWithTerrainMask))
				{
					this.DangerData.SetTarget(placeForCheck, this.BotOwner_0);
					return;
				}
			}
			else
			{
				float num = Time.time - this.LastEnemyTimeSeen;
				if ((this.LastEnemyTimeSeen <= 60f || num > 60f) && Time.time - this.LastEnemyTimeSeen > this.BotOwner_0.Settings.FileSettings.Mind.TIME_TO_RUN_TO_COVER_CAUSE_SHOOT_SEC)
				{
					this.BotOwner_0.DangerPointsData.AddPointOfDanger(placeForCheck, realDanger);
				}
			}
		}
	}

	// Token: 0x0600790F RID: 30991 RVA: 0x001C92AD File Offset: 0x001C74AD
	public void TryGetInCoverSay()
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + 20f;
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.GetInCover);
		}
	}

	// Token: 0x06007910 RID: 30992 RVA: 0x00463F28 File Offset: 0x00462128
	public void BodyFound(GClass386 body)
	{
		this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.LootBody, true);
		if (body.IsEnemiesBody(this.BotOwner_0.Side))
		{
			this.BotOwner_0.DeadBodyData.SetBody(body);
			return;
		}
		ETagStatus value = (ETagStatus)0;
		if (body.Player != null && body.Player.AIData.IsAI)
		{
			value = BotSettingsRepoClass.GetPhraseTagFromRole(body.Player.AIData.BotOwner.Profile.Info.Settings.Role);
		}
		this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnFriendlyDown, new ETagStatus?(value), true);
	}

	// Token: 0x06007911 RID: 30993 RVA: 0x00463FD4 File Offset: 0x004621D4
	public void CheckIsPeace()
	{
		bool flag = !this.BotOwner_0.BewareGrenade.ShallRunAway() && !this.DangerData.HaveCloseDanger && this.BotOwner_0.ArtilleryDangerPlace.ShallEnd() && this.GoalEnemy == null && !this.BotOwner_0.DangerPointsData.HaveDangePoints && !this.GoalTarget.HaveMainTarget() && !this.BotOwner_0.DeadBodyData.HaveBodyToCheck() && !this.BotOwner_0.BotRequestController.HaveActivatedRequests();
		if (this.IsPeace != flag)
		{
			if (flag)
			{
				this.BotOwner_0.Settings.Current.Dismiss(this.BotLastBlindEffectModifierClass);
				this.BotLastBlindEffectModifierClass = new BotLastBlindEffectModifierClass(1f, 1f, 1f, this.BotOwner_0.Settings.FileSettings.Patrol.VISION_DIST_COEF_PEACE, 1f, 1f, 1f, 1f, 1f);
				this.BotOwner_0.Settings.Current.Apply(this.BotLastBlindEffectModifierClass, -1f);
			}
			else
			{
				this.BotOwner_0.Settings.Current.Dismiss(this.BotLastBlindEffectModifierClass);
			}
		}
		this.method_3(flag);
	}

	// Token: 0x06007912 RID: 30994 RVA: 0x00464120 File Offset: 0x00462320
	public void SetUnderFire(IPlayer source)
	{
		this.BotOwner_0.BotTalk.Say(EPhraseTrigger.UnderFire, false, null);
		float under_FIRE_PERIOD = this.BotOwner_0.Settings.FileSettings.Mind.UNDER_FIRE_PERIOD;
		Action<BotOwner, IPlayer> action = this.action_5;
		if (action != null)
		{
			action(this.BotOwner_0, source);
		}
		this.UnderFireTime = Time.time;
		this.Float_4 = this.UnderFireTime + under_FIRE_PERIOD;
		if (this.BotOwner_0.Settings.FileSettings.Mind.AMBUSH_WHEN_UNDER_FIRE && this.Float_5 < Time.time)
		{
			this.Float_5 = Time.time + this.BotOwner_0.Settings.FileSettings.Mind.AMBUSH_WHEN_UNDER_FIRE_TIME_RESIST;
			this.BotOwner_0.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Ambush, true, under_FIRE_PERIOD);
		}
	}

	// Token: 0x06007913 RID: 30995 RVA: 0x001C92DF File Offset: 0x001C74DF
	public void UseDogFightOut()
	{
		this.BotCurrentCoverInfo.method_0();
	}

	// Token: 0x06007914 RID: 30996 RVA: 0x004641F8 File Offset: 0x004623F8
	public void method_3(bool toChange)
	{
		if (!this.Bool_1)
		{
			if (this.IsPeace != toChange)
			{
				this.IsPeace = toChange;
				Action<bool> action = this.action_3;
				if (action != null)
				{
					action(this.IsPeace);
				}
				if (this.IsPeace)
				{
					this.BotOwner_0.PatrollingData.RefreshStatus();
					this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.Clear, true);
					this.BotOwner_0.BotLight.TurnOn(false);
				}
				return;
			}
		}
	}

	// Token: 0x06007915 RID: 30997 RVA: 0x00464274 File Offset: 0x00462474
	public void method_4(DamageInfoStruct damageInfo, EBodyPart eBodyPart, float val)
	{
		if (damageInfo.Player != null && damageInfo.Player.iPlayer.Id == this.BotOwner_0.Id && damageInfo.DamageType == EDamageType.Melee)
		{
			this.BotOwner_0.WeaponManager.Melee.HitCurrentEnemy(damageInfo, val, Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.GoalEnemy.Person.ProfileId));
		}
	}

	// Token: 0x06007916 RID: 30998 RVA: 0x004642E4 File Offset: 0x004624E4
	public void method_5()
	{
		if (this.CurrentPlaceForCheck != null && (this.CurrentPlaceForCheck.Position - this.BotOwner_0.Transform.position).magnitude < this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST)
		{
			this.BotsGroup_0.PlaceChecked(this.CurrentPlaceForCheck);
		}
	}

	// Token: 0x06007917 RID: 30999 RVA: 0x00464350 File Offset: 0x00462550
	public void method_6()
	{
		if (this.LastEnemy == null)
		{
			this.AttackImmediately = true;
			return;
		}
		if (GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Mind.ATTACK_IMMEDIATLY_CHANCE_0_100))
		{
			this.AttackImmediately = true;
			return;
		}
		float powerOfEquipment = this.LastEnemy.Person.AIData.PowerOfEquipment;
		if (this.BotOwner_0.AIData.PowerOfEquipment * this.BotOwner_0.Tactic.AggressionCoef > powerOfEquipment)
		{
			this.AttackImmediately = true;
			return;
		}
		this.AttackImmediately = false;
	}

	// Token: 0x06007918 RID: 31000 RVA: 0x004643E0 File Offset: 0x004625E0
	public void method_7()
	{
		if (this.IsInCover)
		{
			if (this.CurCustomCoverPoint == null)
			{
				this.IsInCover = false;
				return;
			}
			if ((this.CurCustomCoverPoint.Position - this.BotOwner_0.Transform.position).sqrMagnitude > this.BotOwner_0.Settings.FileSettings.Cover.MAX_DIST_OF_COVER_SQR)
			{
				this.IsInCover = false;
			}
		}
	}

	// Token: 0x06007919 RID: 31001 RVA: 0x00464450 File Offset: 0x00462650
	public void method_8(DamageInfoStruct damageInfo)
	{
		IPlayerOwner player = damageInfo.Player;
		this.SetUnderFire((player != null) ? player.iPlayer : null);
		bool flag = true;
		bool flag2 = false;
		if (player != null && player.IsAI)
		{
			flag2 = player.IsAI;
			if (!this.BotOwner_0.EnemiesController.EnemyInfos.ContainsKey(player.iPlayer))
			{
				flag = false;
			}
		}
		Vector3 vector = (player == null) ? damageInfo.MasterOrigin : player.iPlayer.Position;
		Vector3 lhs = this.BotOwner_0.Transform.position - vector;
		float magnitude = lhs.magnitude;
		if (flag)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.HitInCoverByEnemy(vector);
		}
		else
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.HitInCoverByUnknown(vector);
		}
		bool flag3 = damageInfo.Damage > this.BotOwner_0.Settings.FileSettings.Aiming.MIN_DAMAGE_TO_GET_HIT_AFFETS;
		if (this.BotOwner_0.Settings.FileSettings.Mind.IGNORE_ANOTHER_BOTS_BEING_HIT && player != null && player.IsAI)
		{
			return;
		}
		if (flag3)
		{
			this.LastTimeHit = Time.time;
			this.LastHitPos = damageInfo.Player.iPlayer.Position;
			this.BotOwner_0.Medecine.GetDamaged();
			this.BotOwner_0.AimingManager.CurrentAiming.GetHit(damageInfo);
			if (this.BotOwner_0.BotLay.IsLay)
			{
				this.BotOwner_0.BotLay.Damaged();
			}
			if (Vector3.Dot(lhs, this.BotOwner_0.LookDirection) > 0f)
			{
				this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnSix);
			}
			ValueStruct bodyPartHealth = this.BotOwner_0.GetPlayer.HealthController.GetBodyPartHealth(EBodyPart.Common, false);
			if (bodyPartHealth.Current / bodyPartHealth.Maximum < 0.2f)
			{
				this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.HurtNearDeath);
			}
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnBeingHurt);
		}
		if ((!this.IsDamaged || this.BotOwner_0.Memory.GoalEnemy == null) && flag3)
		{
			this.Float_1 = Time.time + this.BotOwner_0.Settings.FileSettings.Aiming.DAMAGE_PANIC_TIME;
			if (damageInfo.Damage > this.BotOwner_0.Settings.FileSettings.Mind.MIN_DAMAGE_SCARE)
			{
				PlaceForCheck placeForCheck = new PlaceForCheck(vector, PlaceForCheckType.danger);
				this.BotOwner_0.DangerPointsData.AddPointOfDanger(placeForCheck, true);
				Vector3 suspectedPoint = (vector + this.BotOwner_0.Position) / 2f;
				this.BotOwner_0.BotsGroup.AddPointToSearch(suspectedPoint, 160f, this.BotOwner_0, false, true);
			}
		}
		if (player != null)
		{
			if (this.BotOwner_0.Settings.FileSettings.Mind.REVENGE_TO_GROUP && !string.IsNullOrEmpty(player.iPlayer.GroupId))
			{
				foreach (IPlayer player2 in this.BotsGroup_0.Neutrals.Keys.ToList<IPlayer>())
				{
					if (player2.GroupId == player.iPlayer.GroupId)
					{
						this.BotsGroup_0.CheckAndAddEnemy(player2, true);
					}
				}
				int num = 0;
				for (int i = 0; i < this.BotsGroup_0.Allies.Count; i++)
				{
					IPlayer player3 = this.BotsGroup_0.Allies[i];
					if (player3.GroupId == player.iPlayer.GroupId)
					{
						if (this.BotsGroup_0.CheckAndAddEnemy(player3, true))
						{
							i--;
							num++;
						}
						if (num > 1000)
						{
							break;
						}
					}
				}
			}
			else
			{
				this.BotsGroup_0.CheckAndAddEnemy(player.iPlayer, true);
			}
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.iPlayer.ProfileId);
			if ((this.BotOwner_0.IsAI && this.BotOwner_0.AIData.IsBossOrFollowerRequireRevenge() && !flag2 && (alivePlayerByProfileID == null || !alivePlayerByProfileID.Loyalty.CanBeFreeKilled)) || (!this.BotOwner_0.IsAI && !flag2 && (alivePlayerByProfileID == null || !alivePlayerByProfileID.Loyalty.CanBeFreeKilled)))
			{
				this.BotOwner_0.BotsController.AddEnemyToAllGroupsInBotZone(player.iPlayer, this.BotOwner_0, this.BotOwner_0);
			}
			if (!(damageInfo.Weapon is ThrowWeapItemClass) && this.BotOwner_0.BotsGroup.IsEnemy(player.iPlayer))
			{
				this.LastDamageData = new GClass579(vector);
			}
			bool flag4;
			if ((flag4 = (this.GoalEnemy != null && this.GoalEnemy.IsVisible)) && Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.GoalEnemy.Person.ProfileId) == player)
			{
				return;
			}
			if (flag4 && magnitude < this.BotOwner_0.Settings.FileSettings.Mind.DIST_TO_ENEMY_SPOTTED_ON_HIT)
			{
				this.BotOwner_0.BotsGroup.ReportAboutEnemy(player.iPlayer, EEnemyPartVisibleType.Visible, this.BotOwner_0);
			}
		}
		float num2 = magnitude / this.BotOwner_0.Settings.FileSettings.Mind.HIT_POINT_DETECTION;
		float num3 = GClass856.Random(-num2, num2);
		float num4 = GClass856.Random(-num2, num2);
		vector.x += num3;
		vector.z += num4;
		PlaceForCheck placeForCheck2 = this.BotsGroup_0.AddPointToSearch(vector, 5550f, this.BotOwner_0, true, true);
		if (placeForCheck2 == null)
		{
			return;
		}
		this.SetPanicPoint(placeForCheck2, true);
		this.BotOwner_0.CalcGoal();
	}

	// Token: 0x0600791A RID: 31002 RVA: 0x001C92EC File Offset: 0x001C74EC
	public void Dispose()
	{
		this.action_5 = null;
		this.action_2 = null;
		this.SetCoverPoints(null, "");
	}

	// Token: 0x0400661A RID: 26138
	public const float SDIST_TO_AFFECT_CLOSE_ENEMY = 625f;

	// Token: 0x0400661B RID: 26139
	public const float SDIST_CLOSE_COVER = 1.6f;

	// Token: 0x0400661C RID: 26140
	public PlaceForCheck CurrentPlaceForCheck;

	// Token: 0x0400661D RID: 26141
	public DangerDataClass DangerData;

	// Token: 0x0400661E RID: 26142
	public BotCurrentCoverInfoClass BotCurrentCoverInfo;

	// Token: 0x0400661F RID: 26143
	public Vector3 ActivatedPos;

	// Token: 0x04006620 RID: 26144
	public BotObserveDataClass botObserveData;

	// Token: 0x04006621 RID: 26145
	public GoalTargetClass GoalTarget;

	// Token: 0x04006622 RID: 26146
	[NonSerialized]
	public BotsGroup BotsGroup_0;

	// Token: 0x04006623 RID: 26147
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04006624 RID: 26148
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006625 RID: 26149
	[NonSerialized]
	public EnemyInfo EnemyInfo_0;

	// Token: 0x04006626 RID: 26150
	[NonSerialized]
	public PlaceForCheck PlaceForCheck_0;

	// Token: 0x04006627 RID: 26151
	[NonSerialized]
	public float Float_0;

	// Token: 0x04006628 RID: 26152
	[NonSerialized]
	public float Float_1;

	// Token: 0x04006629 RID: 26153
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400662A RID: 26154
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400662B RID: 26155
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400662C RID: 26156
	[NonSerialized]
	public BotLastBlindEffectModifierClass BotLastBlindEffectModifierClass;

	// Token: 0x0400662D RID: 26157
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400662E RID: 26158
	[NonSerialized]
	public float Float_5;

	// Token: 0x0400662F RID: 26159
	[CompilerGenerated]
	private Action<IPlayer> action_0;

	// Token: 0x04006630 RID: 26160
	[CompilerGenerated]
	private Action<BotOwner> action_1;

	// Token: 0x04006631 RID: 26161
	[CompilerGenerated]
	private Action<bool, CustomNavigationPoint> action_2;

	// Token: 0x04006632 RID: 26162
	[CompilerGenerated]
	private Action<bool> action_3;

	// Token: 0x04006633 RID: 26163
	[CompilerGenerated]
	private Action<Vector3?> action_4;

	// Token: 0x04006634 RID: 26164
	[CompilerGenerated]
	private Action<BotOwner, IPlayer> action_5;

	// Token: 0x04006635 RID: 26165
	public float nextTryMoveToEnemyLogTime;

	// Token: 0x04006636 RID: 26166
	[CompilerGenerated]
	[NonSerialized]
	public GClass579 Gclass579_0;

	// Token: 0x04006637 RID: 26167
	[CompilerGenerated]
	[NonSerialized]
	public float Float_6;

	// Token: 0x04006638 RID: 26168
	[CompilerGenerated]
	[NonSerialized]
	public float Float_7;

	// Token: 0x04006639 RID: 26169
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400663A RID: 26170
	[CompilerGenerated]
	[NonSerialized]
	public float Float_8;

	// Token: 0x0400663B RID: 26171
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400663C RID: 26172
	[CompilerGenerated]
	[NonSerialized]
	public EnemyInfo EnemyInfo_1;

	// Token: 0x0400663D RID: 26173
	[CompilerGenerated]
	[NonSerialized]
	public float Float_9;

	// Token: 0x0400663E RID: 26174
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400663F RID: 26175
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04006640 RID: 26176
	[CompilerGenerated]
	[NonSerialized]
	public float Float_10;

	// Token: 0x0200288C RID: 10380
	[CompilerGenerated]
	public class Class1095
	{
		// Token: 0x06012093 RID: 73875 RVA: 0x0023C06C File Offset: 0x0023A26C
		public void method_0(EDamageType health)
		{
			this.BotMemoryClass.DeleteInfoAboutEnemy(this.enemy);
		}

		// Token: 0x0400E8F0 RID: 59632
		public BotMemoryClass BotMemoryClass;

		// Token: 0x0400E8F1 RID: 59633
		public IPlayer enemy;
	}

	// Token: 0x0200288D RID: 10381
	[CompilerGenerated]
	public class Class1096
	{
		// Token: 0x06012095 RID: 73877 RVA: 0x0023C087 File Offset: 0x0023A287
		public void method_0()
		{
			if (!this.BotMemoryClass.BotOwner_0.IsDead)
			{
				this.BotMemoryClass.method_8(this.damageInfo);
			}
		}

		// Token: 0x0400E8F2 RID: 59634
		public BotMemoryClass BotMemoryClass;

		// Token: 0x0400E8F3 RID: 59635
		public DamageInfoStruct damageInfo;
	}
}
