using System;
using EFT;
using UnityEngine;

// Token: 0x02000492 RID: 1170
public class WarnPlayerRequest
{
	// Token: 0x170006A4 RID: 1700
	// (get) Token: 0x060026FC RID: 9980 RVA: 0x00190ACA File Offset: 0x0018ECCA
	public Player playerToWarn { get; }

	// Token: 0x170006A5 RID: 1701
	// (get) Token: 0x060026FD RID: 9981 RVA: 0x00190AD2 File Offset: 0x0018ECD2
	// (set) Token: 0x060026FE RID: 9982 RVA: 0x00190ADA File Offset: 0x0018ECDA
	public StateWarnPlayer StateWarnPlayer { get; set; }

	// Token: 0x170006A6 RID: 1702
	// (get) Token: 0x060026FF RID: 9983 RVA: 0x00190AE3 File Offset: 0x0018ECE3
	public float EndTime
	{
		get
		{
			return this.TakenTime + 25f;
		}
	}

	// Token: 0x06002700 RID: 9984 RVA: 0x0030EEF0 File Offset: 0x0030D0F0
	public WarnPlayerRequest(BotOwner executor, Player player, GClass428 dataWarn)
	{
		this.DataWarn = dataWarn;
		this.Executor = executor;
		this.StateWarnPlayer = StateWarnPlayer.goTo;
		this.CanExecuteByMyself = true;
		this.playerToWarn = player;
		this.EndIfCantExecute = false;
		this.TakenTime = Time.time;
		executor.ShootData.OnTriggerPressed += this.method_6;
		EPlayerSide side = this.playerToWarn.Profile.Side;
		float num;
		if (side != EPlayerSide.Usec)
		{
			if (side != EPlayerSide.Bear)
			{
				num = this.method_3(executor, this.playerToWarn);
			}
			else
			{
				num = this.method_2(executor, this.playerToWarn);
			}
		}
		else
		{
			num = this.method_1(executor, this.playerToWarn);
		}
		this.OutDist = num + this.method_0(executor, this.playerToWarn);
	}

	// Token: 0x06002701 RID: 9985 RVA: 0x00190AF1 File Offset: 0x0018ECF1
	public void SetWarnStarted()
	{
		this.DataWarn.SetStartWarnTime();
	}

	// Token: 0x06002702 RID: 9986 RVA: 0x00190AFE File Offset: 0x0018ECFE
	public Vector3 PointToShoot()
	{
		return this.CachedPointToShoot;
	}

	// Token: 0x06002703 RID: 9987 RVA: 0x00190B06 File Offset: 0x0018ED06
	public float method_0(BotOwner executor, Player playerToWarn)
	{
		if (executor.BotsGroup.IsAlly(playerToWarn))
		{
			return executor.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_OUT_DELTA_ALLY;
		}
		return executor.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_OUT_DELTA;
	}

	// Token: 0x06002704 RID: 9988 RVA: 0x00190B41 File Offset: 0x0018ED41
	public float method_1(BotOwner executor, Player playerToWarn)
	{
		if (executor.BotsGroup.IsAlly(playerToWarn))
		{
			return executor.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_USEC_ALLY;
		}
		return executor.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_USEC;
	}

	// Token: 0x06002705 RID: 9989 RVA: 0x00190B7C File Offset: 0x0018ED7C
	public float method_2(BotOwner executor, Player playerToWarn)
	{
		if (executor.BotsGroup.IsAlly(playerToWarn))
		{
			return executor.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_BEAR_ALLY;
		}
		return executor.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_BEAR;
	}

	// Token: 0x06002706 RID: 9990 RVA: 0x00190BB7 File Offset: 0x0018EDB7
	public float method_3(BotOwner executor, Player playerToWarn)
	{
		if (executor.BotsGroup.IsAlly(playerToWarn))
		{
			return executor.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_ALLY;
		}
		return executor.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING;
	}

	// Token: 0x06002707 RID: 9991 RVA: 0x0030EFC8 File Offset: 0x0030D1C8
	public bool ShouldWarnFromCurrentPosition()
	{
		if (Time.time - this.TakenTime > 4f && !this.Executor.Mover.HasPathAndNoComplete)
		{
			return true;
		}
		if (this.LastWarnTargetVisionCheck + this.WARN_TARGET_VISION_CHECK_PERIOD < Time.time && (this.Executor.Position - this.playerToWarn.Position).sqrMagnitude < this.SDIST_TO_POSSIBLE_START_WARNING)
		{
			this.CachedCheckLookToWarnTarget = this.Executor.LookSensor.CheckLookSimple(this.Executor.GetPlayer, this.playerToWarn);
			return this.CachedCheckLookToWarnTarget;
		}
		return this.CachedCheckLookToWarnTarget;
	}

	// Token: 0x06002708 RID: 9992 RVA: 0x00190BF2 File Offset: 0x0018EDF2
	public bool ShallEndStay()
	{
		this.Executor.Steering.LookToPoint(this.playerToWarn.Position);
		return this.StayEndTime < Time.time;
	}

	// Token: 0x06002709 RID: 9993 RVA: 0x0030F070 File Offset: 0x0030D270
	public bool CanProceed()
	{
		return this.Executor != null && !this.method_4() && (this.Executor.Memory.GoalEnemy == null || !this.Executor.Memory.GoalEnemy.IsVisible);
	}

	// Token: 0x0600270A RID: 9994 RVA: 0x0030F0C4 File Offset: 0x0030D2C4
	public bool UpdateSay(bool onlyRoger = false)
	{
		this.Executor.StopMove();
		this.Executor.Steering.LookToPoint(this.playerToWarn.Position);
		if (this.SayTime2 > 0f && Time.time - this.SayTime2 > 3f)
		{
			return true;
		}
		if (this.SayTime > 0f && this.SayTime2 <= 0f)
		{
			if (Time.time - this.SayTime > 3f)
			{
				if (!this.IsStopSays)
				{
					this.IsStopSays = true;
					this.SayTime2 = Time.time;
					this.method_7(onlyRoger);
					this.Executor.Gesture.TryGestus(EInteraction.ThereGesture, false);
					this.method_8();
				}
				return false;
			}
		}
		else if (!this.IsStopSays2)
		{
			this.IsStopSays2 = true;
			this.SayTime = Time.time;
			this.method_7(false);
			this.Executor.Gesture.TryGestus(EInteraction.GetOffGesture, false);
			this.method_8();
		}
		return false;
	}

	// Token: 0x0600270B RID: 9995 RVA: 0x00190C1C File Offset: 0x0018EE1C
	public void Complete()
	{
		this.Executor.AIData.BotOwner.BotsGroup.BotGroupWarnData.WarnComplete(this.playerToWarn);
		this.ActionsDone = 0;
	}

	// Token: 0x0600270C RID: 9996 RVA: 0x0030F1BC File Offset: 0x0030D3BC
	public void NextState()
	{
		switch (this.StateWarnPlayer)
		{
		case StateWarnPlayer.goTo:
			this.method_11();
			return;
		case StateWarnPlayer.say1:
		case StateWarnPlayer.shoot:
		case StateWarnPlayer.stay:
			if (this.method_10())
			{
				this.Complete();
				return;
			}
			this.method_11();
			return;
		case StateWarnPlayer.wait:
			this.method_11();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600270D RID: 9997 RVA: 0x0030F210 File Offset: 0x0030D410
	public bool method_4()
	{
		if (this.NextCloseCheck > Time.time)
		{
			return this.IsClose;
		}
		this.NextCloseCheck = Time.time + 2f;
		float num = float.MaxValue;
		bool flag = false;
		for (int i = 0; i < this.Executor.BotsGroup.MembersCount; i++)
		{
			float sqrMagnitude = (this.Executor.BotsGroup.Member(i).Position - this.playerToWarn.Position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				flag = true;
				num = sqrMagnitude;
			}
		}
		if (!flag)
		{
			return false;
		}
		this.IsClose = (num > this.OutDist * this.OutDist);
		return this.IsClose;
	}

	// Token: 0x0600270E RID: 9998 RVA: 0x0030F2C0 File Offset: 0x0030D4C0
	public void method_5()
	{
		Vector3 b = new Vector3(GClass856.Random(-0.5f, 0.5f), GClass856.Random(0.3f, 1f), GClass856.Random(-0.5f, 0.5f));
		this.CachedPointToShoot = this.playerToWarn.PlayerBones.Head.position + b;
	}

	// Token: 0x0600270F RID: 9999 RVA: 0x00190C4A File Offset: 0x0018EE4A
	public void method_6()
	{
		this.method_5();
		if (this.StateWarnPlayer == StateWarnPlayer.shoot)
		{
			this.ShootsDone++;
			if (this.ShootsDone > 3)
			{
				this.NextState();
			}
		}
	}

	// Token: 0x06002710 RID: 10000 RVA: 0x00190C78 File Offset: 0x0018EE78
	public void method_7(bool onlyRoger = false)
	{
		if (!onlyRoger && !GClass856.RandomBool(50f))
		{
			this.Executor.BotTalk.TrySay(EPhraseTrigger.OnMutter, true);
			return;
		}
		this.Executor.BotTalk.TrySay(EPhraseTrigger.Roger, true);
	}

	// Token: 0x06002711 RID: 10001 RVA: 0x0030F324 File Offset: 0x0030D524
	public void method_8()
	{
		if (this.playerToWarn != null && this.playerToWarn.IsAI && this.playerToWarn.AIData.BotOwner.BotState == EBotState.Active)
		{
			this.playerToWarn.AIData.BotOwner.PatrollingData.FindNextPoint(true, false, new GDelegate4(this.method_9));
			this.playerToWarn.AIData.BotOwner.Gesture.TryGestus(EInteraction.OkGesture, true);
		}
	}

	// Token: 0x06002712 RID: 10002 RVA: 0x0030F3A8 File Offset: 0x0030D5A8
	public bool method_9(PatrolPoint point)
	{
		float num = this.Executor.Boss.Position.SqrDistance(point.Position);
		if (this.Executor.BotsGroup.IsAlly(this.playerToWarn))
		{
			return num > this.Executor.Boss.Owner.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_OUT_SQRT_ALLY;
		}
		return num > this.Executor.Boss.Owner.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_OUT_SQRT * 1.25f;
	}

	// Token: 0x06002713 RID: 10003 RVA: 0x00190CB0 File Offset: 0x0018EEB0
	public bool method_10()
	{
		return this.IsClose;
	}

	// Token: 0x06002714 RID: 10004 RVA: 0x0030F440 File Offset: 0x0030D640
	public void method_11()
	{
		this.ActionsDone++;
		if (this.ActionsDone > LocalBotSettingsProviderClass.Core.MAX_WARNS_BEFORE_KILL)
		{
			if (this.Executor.BotsGroup.Enemies.ContainsKey(this.playerToWarn))
			{
				this.Complete();
				return;
			}
			this.Executor.BotsGroup.AddEnemy(this.playerToWarn, EBotEnemyCause.rndWanrRequest);
			this.Complete();
			return;
		}
		else
		{
			if (this.ActionsDone != 1 && GClass856.IsTrue100(this.Executor.Settings.FileSettings.Mind.CHANCE_TO_STAY_WHEN_WARN_PLAYER_100))
			{
				this.StayEndTime = Time.time + 4f;
				this.StateWarnPlayer = StateWarnPlayer.stay;
				return;
			}
			if (GClass856.IsTrue100(this.Executor.Settings.FileSettings.Mind.CHANCE_SHOOT_WHEN_WARN_PLAYER_100))
			{
				this.StateWarnPlayer = StateWarnPlayer.shoot;
				this.method_5();
				return;
			}
			this.StateWarnPlayer = StateWarnPlayer.say1;
			return;
		}
	}

	// Token: 0x06002715 RID: 10005 RVA: 0x0030F52C File Offset: 0x0030D72C
	public void Dispose()
	{
		if (this.Executor != null)
		{
			this.Executor.ShootData.OnTriggerPressed -= this.method_6;
		}
		this.Executor.AIData.BotOwner.BotsGroup.BotGroupWarnData.DisposeCallback(this.playerToWarn);
	}

	// Token: 0x04001B0D RID: 6925
	[NonSerialized]
	public const float TIME_TO_SHOOT = 3f;

	// Token: 0x04001B0E RID: 6926
	[NonSerialized]
	public const float TIME_TO_SHOW_AND_SAY = 3f;

	// Token: 0x04001B0F RID: 6927
	[NonSerialized]
	public const int TRIGGER_DOWN_TO_COMPLETE = 3;

	// Token: 0x04001B10 RID: 6928
	[NonSerialized]
	public float ComeToPointTime;

	// Token: 0x04001B11 RID: 6929
	[NonSerialized]
	public float NextUpdTimer;

	// Token: 0x04001B12 RID: 6930
	[NonSerialized]
	public float SayTime;

	// Token: 0x04001B13 RID: 6931
	[NonSerialized]
	public float SayTime2;

	// Token: 0x04001B14 RID: 6932
	[NonSerialized]
	public int ActionsDone;

	// Token: 0x04001B15 RID: 6933
	[NonSerialized]
	public int ShootsDone;

	// Token: 0x04001B16 RID: 6934
	[NonSerialized]
	public Vector3 CachedPointToShoot;

	// Token: 0x04001B17 RID: 6935
	[NonSerialized]
	public float StayEndTime;

	// Token: 0x04001B18 RID: 6936
	[NonSerialized]
	public bool IsStopSays;

	// Token: 0x04001B19 RID: 6937
	[NonSerialized]
	public bool IsStopSays2;

	// Token: 0x04001B1A RID: 6938
	[NonSerialized]
	public EnemyInfo WarnTargetEnemyInfo;

	// Token: 0x04001B1B RID: 6939
	[NonSerialized]
	public float WARN_TARGET_VISION_CHECK_PERIOD = 1.17f;

	// Token: 0x04001B1C RID: 6940
	[NonSerialized]
	public float SDIST_TO_POSSIBLE_START_WARNING = 225f;

	// Token: 0x04001B1D RID: 6941
	[NonSerialized]
	public float LastWarnTargetVisionCheck;

	// Token: 0x04001B1E RID: 6942
	[NonSerialized]
	public bool CachedCheckLookToWarnTarget;

	// Token: 0x04001B1F RID: 6943
	[NonSerialized]
	public float OutDist;

	// Token: 0x04001B20 RID: 6944
	[NonSerialized]
	public float NextCloseCheck;

	// Token: 0x04001B21 RID: 6945
	[NonSerialized]
	public bool IsClose;

	// Token: 0x04001B22 RID: 6946
	[NonSerialized]
	public GClass428 DataWarn;

	// Token: 0x04001B23 RID: 6947
	[NonSerialized]
	public int PreferableExecuter = -1;

	// Token: 0x04001B24 RID: 6948
	[NonSerialized]
	public float EndPreferableExecuterPeriod;

	// Token: 0x04001B27 RID: 6951
	[NonSerialized]
	public bool CanExecuteByMyself;

	// Token: 0x04001B28 RID: 6952
	[NonSerialized]
	public bool EndIfCantExecute;

	// Token: 0x04001B29 RID: 6953
	[NonSerialized]
	public BotOwner Executor;

	// Token: 0x04001B2A RID: 6954
	[NonSerialized]
	public float TakenTime;
}
