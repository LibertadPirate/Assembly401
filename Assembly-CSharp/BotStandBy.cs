using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020002B6 RID: 694
public class BotStandBy : GClass429
{
	// Token: 0x17000457 RID: 1111
	// (get) Token: 0x06001351 RID: 4945 RVA: 0x00182B72 File Offset: 0x00180D72
	// (set) Token: 0x06001352 RID: 4946 RVA: 0x00182B7A File Offset: 0x00180D7A
	public BotStandByType StandByType
	{
		get
		{
			return this.StandByType_1;
		}
		set
		{
			this.BotOwner_0.BotPersonalStats.SetStandByState(this.StandByType_1);
			this.StandByType_1 = value;
		}
	}

	// Token: 0x17000458 RID: 1112
	// (get) Token: 0x06001353 RID: 4947 RVA: 0x00182B99 File Offset: 0x00180D99
	// (set) Token: 0x06001354 RID: 4948 RVA: 0x00182BA1 File Offset: 0x00180DA1
	public bool CanDoStandBy { get; set; }

	// Token: 0x06001355 RID: 4949 RVA: 0x00182BAA File Offset: 0x00180DAA
	public BotStandBy(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001356 RID: 4950 RVA: 0x002B7130 File Offset: 0x002B5330
	public void InitPoints(float distToActivate, float distToSleep)
	{
		if (DebugBotData.UseDebugData && DebugBotData.Instance.NoSleepMode)
		{
			this.CanDoStandBy = false;
			return;
		}
		this.DIST_TO_SLEEP = distToSleep;
		this.DIST_TO_ACTIVATE = distToActivate;
		if (this.DIST_TO_SLEEP < 5f || this.DIST_TO_ACTIVATE < 5f)
		{
			this.CanDoStandBy = false;
			return;
		}
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_STAND_BY)
		{
			this.CanDoStandBy = false;
			return;
		}
		this.CanDoStandBy = true;
	}

	// Token: 0x06001357 RID: 4951 RVA: 0x002B71B4 File Offset: 0x002B53B4
	public void Update()
	{
		if (!this.CanDoStandBy)
		{
			return;
		}
		if (this.NextCheckTime < Time.time)
		{
			this.NextCheckTime = Time.time + 10f;
			float num = float.MaxValue;
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
			{
				if (keyValuePair.Value.Distance < num)
				{
					num = keyValuePair.Value.Distance;
				}
			}
			foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair2 in this.BotOwner_0.BotsGroup.Neutrals)
			{
				try
				{
					float magnitude = (keyValuePair2.Key.Transform.position - this.BotOwner_0.Position).magnitude;
					if (magnitude < num)
					{
						num = magnitude;
					}
				}
				catch (Exception)
				{
					this.BotOwner_0.BotsGroup.Neutrals.Remove(keyValuePair2.Key);
					return;
				}
			}
			BotStandByType standByType_ = this.StandByType_1;
			if (standByType_ - BotStandByType.paused > 1)
			{
				if (standByType_ != BotStandByType.active)
				{
					return;
				}
				if (num > this.DIST_TO_SLEEP)
				{
					this.method_0();
				}
			}
			else if (num < this.DIST_TO_ACTIVATE)
			{
				this.Activate();
				return;
			}
		}
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x00182BDB File Offset: 0x00180DDB
	public void Activate()
	{
		if (this.StandByType_1 == BotStandByType.active)
		{
			return;
		}
		this.CurPoint = null;
		this.StandByType = BotStandByType.active;
		this.BotOwner_0.GetPlayer.Sleep(false);
	}

	// Token: 0x06001359 RID: 4953 RVA: 0x002B7338 File Offset: 0x002B5538
	public void UpdateNode()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_STAND_BY)
		{
			return;
		}
		if (!this.CanDoStandBy)
		{
			return;
		}
		if (this.StandByType_1 == BotStandByType.goToSave)
		{
			if (this.CurPoint == null)
			{
				this.CurPoint = new Vector3?(this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, null, false, 1000).Position);
			}
			if ((this.CurPoint.Value - this.BotOwner_0.Position).sqrMagnitude < 1f)
			{
				this.method_1();
				return;
			}
			if (this.NextTimePosibleGoTo < Time.time)
			{
				this.NextTimePosibleGoTo = Time.time + 15f;
				if (this.BotOwner_0.BotLay.IsLay)
				{
					this.BotOwner_0.BotLay.GetUp(false);
				}
				this.BotOwner_0.Mover.SetPose(1f);
				if (this.BotOwner_0.GoToPoint(this.CurPoint.Value, true, -1f, false, true, true, false, false) != NavMeshPathStatus.PathComplete)
				{
					this.BotOwner_0.Mover.Teleport(this.CurPoint.Value);
				}
			}
		}
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x00182C0B File Offset: 0x00180E0B
	public void GetHit()
	{
		this.NextCheckTime = Time.time + this.MIN_TIME_AFTER_HIT;
		this.Activate();
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x00182C25 File Offset: 0x00180E25
	public void DebugActivate(bool val)
	{
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x002B7480 File Offset: 0x002B5680
	public string DistancesInfo()
	{
		return string.Concat(new string[]
		{
			"(",
			this.DIST_TO_ACTIVATE.ToString("0"),
			"/",
			this.DIST_TO_SLEEP.ToString("0"),
			")"
		});
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x002B74D8 File Offset: 0x002B56D8
	public void method_0()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_STAND_BY)
		{
			return;
		}
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return;
		}
		if (this.StandByType_1 != BotStandByType.paused)
		{
			if (this.StandByType_1 != BotStandByType.goToSave)
			{
				this.CurPoint = null;
				this.StandByType = BotStandByType.goToSave;
				return;
			}
		}
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x002B7544 File Offset: 0x002B5744
	public void method_1()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_STAND_BY)
		{
			return;
		}
		this.CurPoint = null;
		this.StandByType = BotStandByType.paused;
		this.BotOwner_0.Mover.SetPose(0f);
		this.BotOwner_0.GetPlayer.Sleep(true);
	}

	// Token: 0x04000EE4 RID: 3812
	[NonSerialized]
	public float DIST_TO_SLEEP = 130f;

	// Token: 0x04000EE5 RID: 3813
	[NonSerialized]
	public float DIST_TO_ACTIVATE = 110f;

	// Token: 0x04000EE6 RID: 3814
	[NonSerialized]
	public float MIN_TIME_AFTER_HIT = 30f;

	// Token: 0x04000EE7 RID: 3815
	[NonSerialized]
	public float NextCheckTime;

	// Token: 0x04000EE8 RID: 3816
	[NonSerialized]
	public float NextTimePosibleGoTo;

	// Token: 0x04000EE9 RID: 3817
	[NonSerialized]
	public BotStandByType StandByType_1 = BotStandByType.active;

	// Token: 0x04000EEA RID: 3818
	[NonSerialized]
	public Vector3? CurPoint;
}
