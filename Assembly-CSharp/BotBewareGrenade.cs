using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000249 RID: 585
public class BotBewareGrenade : GClass429
{
	// Token: 0x06000E60 RID: 3680 RVA: 0x0017F4E9 File Offset: 0x0017D6E9
	public BotBewareGrenade(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x002A1408 File Offset: 0x0029F608
	public void TurnAwayFlash(Grenade grenade)
	{
		BotBewareGrenade.Class161 @class = new BotBewareGrenade.Class161();
		@class.grenade = grenade;
		this.BotOwner_0.BotTurnAwayLight.Activate(new Func<Vector3?>(@class.method_0), this.BotOwner_0.Settings.FileSettings.Grenade.WAIT_TIME_TURN_AWAY);
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x002A1458 File Offset: 0x0029F658
	public void AddGrenadeDanger(Vector3 danger, Grenade grenade)
	{
		BotBewareGrenade.Class162 @class = new BotBewareGrenade.Class162();
		@class.grenade = grenade;
		@class.botBewareGrenade_0 = this;
		@class.danger = danger;
		if (this.BotOwner_0.Settings.FileSettings.Mind.GRENADE_DAMAGE_IGNORE)
		{
			return;
		}
		if (@class.danger.IsAnyComponentNaN())
		{
			return;
		}
		@class.isMyFlash = false;
		if (@class.grenade == null)
		{
			return;
		}
		if (@class.grenade.Player != null && @class.grenade.Player.iPlayer != null && @class.grenade.Player.iPlayer.Id == this.BotOwner_0.GetPlayer.Id)
		{
			if (this.BotOwner_0.Settings.FileSettings.Grenade.NO_RUN_FROM_AI_GRENADES)
			{
				return;
			}
			@class.isMyFlash = (@class.grenade as StunGrenade != null);
			if (@class.isMyFlash)
			{
				this.TurnAwayFlash(@class.grenade);
			}
		}
		float magnitude = (this.BotOwner_0.Position - @class.danger).magnitude;
		@class.distToGrenade = (this.BotOwner_0.Position - @class.grenade.transform.position).magnitude;
		if (magnitude < this.BotOwner_0.Settings.FileSettings.Grenade.ADD_GRENADE_AS_DANGER || @class.distToGrenade < this.BotOwner_0.Settings.FileSettings.Grenade.ADD_GRENADE_AS_DANGER)
		{
			this.BotOwner_0.BotsGroup.AddPointToSearch(@class.danger, 140f, this.BotOwner_0, !(@class.grenade is SmokeGrenade), true);
			if (magnitude < this.BotOwner_0.Settings.FileSettings.Grenade.RUN_AWAY_SQR)
			{
				this.method_1(@class.grenade, @class.danger, @class.isMyFlash);
				return;
			}
			Debug.LogError(string.Format("danger still is too far TIMER ADDS:{0} pos:{1} dist:{2}", @class.danger, this.BotOwner_0.Position, magnitude));
			StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds(1.0), false).OnTimer += @class.method_0;
		}
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x002A16AC File Offset: 0x0029F8AC
	public bool ShallRunAway()
	{
		if (this.GrenadeDangerPoint == null)
		{
			return false;
		}
		if (this.method_4())
		{
			return false;
		}
		if (this.GrenadeDangerPoint.ShallDestroy())
		{
			this.GrenadeDangerPoint = null;
			return false;
		}
		return this.GrenadeDangerPoint.ShallRunAway() && !this.method_0(this.GrenadeDangerPoint.Grenade) && this.GrenadeDangerPoint.IsActive();
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x0017F508 File Offset: 0x0017D708
	public void DrawGizmosSelected()
	{
		if (this.GrenadeDangerPoint != null)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawSphere(this.GrenadeDangerPoint.DangerPoint, LocalBotSettingsProviderClass.Core.DELTA_GRENADE_RUN_DIST);
		}
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x0017F536 File Offset: 0x0017D736
	public void IgnoreGrenadesForSec(float sec)
	{
		this.EndPeriodOfIgnore = Time.time + sec;
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x0017F545 File Offset: 0x0017D745
	public void UpdateByNode()
	{
		this.method_5();
		this.BotOwner_0.BotRun.RunAwayGrenade(-1f);
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0017F563 File Offset: 0x0017D763
	public bool method_0(Grenade grenade)
	{
		return grenade is SmokeGrenade && this.BotOwner_0.Settings.FileSettings.Grenade.IGNORE_SMOKE_GRENADE;
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x002A1714 File Offset: 0x0029F914
	public void method_1(Grenade grenade, Vector3 danger, bool isMyFlash)
	{
		BotBewareGrenade.Class160 @class = new BotBewareGrenade.Class160();
		@class.botBewareGrenade_0 = this;
		@class.grenade = grenade;
		@class.danger = danger;
		if (!GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Grenade.CHANCE_TO_NOTIFY_ENEMY_GR_100))
		{
			return;
		}
		Action<Grenade> onBewareGrenade = this.OnBewareGrenade;
		if (onBewareGrenade != null)
		{
			onBewareGrenade(@class.grenade);
		}
		bool flag = @class.grenade as SmokeGrenade != null;
		bool flag2 = @class.grenade as StunGrenade != null;
		if (!flag && !flag2)
		{
			this.method_3(@class.danger);
			GClass641.IBotTimer botTimer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds(1.399999976158142), false);
			GClass641.IBotTimer botTimer2 = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds(3.0), false);
			botTimer.OnTimer += @class.method_0;
			botTimer2.OnTimer += @class.method_0;
		}
		if (isMyFlash)
		{
			return;
		}
		this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnEnemyGrenade, true);
		this.method_2(new GClass581(@class.danger, @class.grenade, this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Grenade.DELTA_GRENADE_START_TIME));
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x0017F589 File Offset: 0x0017D789
	public void method_2(GClass581 gdp)
	{
		this.GrenadeDangerPoint = gdp;
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x002A1858 File Offset: 0x0029FA58
	public void method_3(Vector3 pos)
	{
		foreach (CustomNavigationPoint customNavigationPoint in this.BotOwner_0.BotsGroup.CoverPointMaster.GetClosePoints(pos, this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Cover.SPOTTED_GRENADE_RADIUS))
		{
			customNavigationPoint.Spotted(this.BotOwner_0.Settings.FileSettings.Cover.SPOTTED_GRENADE_TIME);
		}
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x0017F592 File Offset: 0x0017D792
	public bool method_4()
	{
		return Time.time < this.EndPeriodOfIgnore;
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x002A18F4 File Offset: 0x0029FAF4
	public void method_5()
	{
		bool flag = false;
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo.HaveCover && this.GrenadeDangerPoint.SafePlaceFound)
		{
			CustomNavigationPoint covPoint = this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint;
			if (!(flag = !covPoint.IsFreeById(this.BotOwner_0.Id)) && this.GrenadeDangerPoint.IsCoverSafe(covPoint.Position))
			{
				if (!this.BotOwner_0.Mover.HasPathAndNoComplete || this.DeltaGoCheck < Time.time)
				{
					this.DeltaGoCheck = Time.time + 0.5f;
					this.BotOwner_0.GoToPoint(covPoint);
				}
				return;
			}
		}
		if (this.NextPosibleRunTime < Time.time || (!this.DoExtraSearch && flag))
		{
			CoverSearchData data = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 100f, 0f, CoverSearchType.distToBot, null, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(0f), PointsArrayType.allWithBush, true, null, null, "Default");
			this.NextPosibleRunTime = Time.time + ((!this.DoExtraSearch && flag) ? 0.5f : this.DELTA_CALC_TIME);
			CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
			this.DoExtraSearch = (customNavigationPoint == null || !this.GrenadeDangerPoint.IsCoverSafe(customNavigationPoint.Position) || !customNavigationPoint.IsFreeById(this.BotOwner_0.Id));
			if (this.DoExtraSearch)
			{
				customNavigationPoint = this.method_7();
			}
			this.GrenadeDangerPoint.SafePlaceFound = true;
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
			this.BotOwner_0.GoToPoint(customNavigationPoint);
		}
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x002A1AD8 File Offset: 0x0029FCD8
	public Vector3 method_6()
	{
		Vector3 vector = Vector3.zero;
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (keyValuePair.Value.Distance < 50f)
			{
				GClass369.DebugDrawArc(keyValuePair.Value.CurrPosition, this.BotOwner_0.Position, 20f, 2f, Color.yellow);
				vector += GClass855.NormalizeFastSelf(keyValuePair.Value.Direction);
			}
		}
		GClass369.DebugDrawArc(this.GrenadeDangerPoint.DangerPoint, this.BotOwner_0.Position, 20f, 2f, Color.red);
		Debug.DrawRay(this.GrenadeDangerPoint.DangerPoint, Vector3.up * 150f, Color.red, 20f);
		if (vector.sqrMagnitude > 0.1f)
		{
			Vector3 vector2 = this.BotOwner_0.Position - GClass855.NormalizeFastSelf(vector) * 5f;
			GClass369.DebugDrawArc(vector2, this.BotOwner_0.Position, 25f, 2f, Color.green);
			return vector2;
		}
		return this.BotOwner_0.Position;
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x002A1C38 File Offset: 0x0029FE38
	public CustomNavigationPoint method_7()
	{
		Vector3 dangerPoint = this.GrenadeDangerPoint.DangerPoint;
		Vector3 a = GClass855.NormalizeFastSelf(this.BotOwner_0.Position - dangerPoint);
		return this.BotOwner_0.Covers.FindHidePoint(this.BotOwner_0.Position + a * 12f, -1f, null, false, null, false);
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x0017F5A1 File Offset: 0x0017D7A1
	public bool SawGrenadeSoFar(float period)
	{
		return this.GrenadeDangerPoint != null && Time.time - this.GrenadeDangerPoint.EndTime < period;
	}

	// Token: 0x04000C4E RID: 3150
	public GClass581 GrenadeDangerPoint;

	// Token: 0x04000C4F RID: 3151
	public Action<Grenade> OnBewareGrenade;

	// Token: 0x04000C50 RID: 3152
	[NonSerialized]
	public float EndPeriodOfIgnore;

	// Token: 0x04000C51 RID: 3153
	[NonSerialized]
	public float NextPosibleRunTime;

	// Token: 0x04000C52 RID: 3154
	[NonSerialized]
	public float DELTA_CALC_TIME = 2f;

	// Token: 0x04000C53 RID: 3155
	[NonSerialized]
	public float DeltaGoCheck = 2f;

	// Token: 0x04000C54 RID: 3156
	[NonSerialized]
	public bool DoExtraSearch;

	// Token: 0x02002253 RID: 8787
	[CompilerGenerated]
	public class Class160
	{
		// Token: 0x06010E05 RID: 69125 RVA: 0x00644CCC File Offset: 0x00642ECC
		public void method_0()
		{
			if (this.botBewareGrenade_0.BotOwner_0.BotState == EBotState.Active && this.botBewareGrenade_0.BotOwner_0.HealthController.IsAlive && this.grenade != null)
			{
				this.botBewareGrenade_0.method_3(this.grenade.transform.position);
				this.botBewareGrenade_0.method_2(new GClass581(this.danger, this.grenade, this.botBewareGrenade_0.BotOwner_0, 0f));
			}
		}

		// Token: 0x0400D068 RID: 53352
		public BotBewareGrenade botBewareGrenade_0;

		// Token: 0x0400D069 RID: 53353
		public Grenade grenade;

		// Token: 0x0400D06A RID: 53354
		public Vector3 danger;
	}

	// Token: 0x02002254 RID: 8788
	[CompilerGenerated]
	public class Class161
	{
		// Token: 0x06010E07 RID: 69127 RVA: 0x00644D58 File Offset: 0x00642F58
		public Vector3? method_0()
		{
			if (this.grenade != null)
			{
				return new Vector3?(this.grenade.transform.position);
			}
			return null;
		}

		// Token: 0x0400D06B RID: 53355
		public Grenade grenade;
	}

	// Token: 0x02002255 RID: 8789
	[CompilerGenerated]
	public class Class162
	{
		// Token: 0x06010E09 RID: 69129 RVA: 0x00644D94 File Offset: 0x00642F94
		public void method_0()
		{
			if (this.grenade != null)
			{
				if (this.distToGrenade < this.botBewareGrenade_0.BotOwner_0.Settings.FileSettings.Grenade.RUN_AWAY || this.distToGrenade < this.botBewareGrenade_0.BotOwner_0.Settings.FileSettings.Grenade.ADD_GRENADE_AS_DANGER)
				{
					this.botBewareGrenade_0.method_1(this.grenade, this.danger, this.isMyFlash);
					return;
				}
				Debug.LogError(string.Format("grenade still is too far:  grenade:{0}  _owner.Position:{1}  distToGrenade:{2}", this.grenade.transform.position, this.botBewareGrenade_0.BotOwner_0.Position, this.distToGrenade));
			}
		}

		// Token: 0x0400D06C RID: 53356
		public Grenade grenade;

		// Token: 0x0400D06D RID: 53357
		public float distToGrenade;

		// Token: 0x0400D06E RID: 53358
		public BotBewareGrenade botBewareGrenade_0;

		// Token: 0x0400D06F RID: 53359
		public Vector3 danger;

		// Token: 0x0400D070 RID: 53360
		public bool isMyFlash;
	}
}
