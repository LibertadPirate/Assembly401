using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200029C RID: 668
public class BotLeaveData : GClass429
{
	// Token: 0x14000031 RID: 49
	// (add) Token: 0x06001247 RID: 4679 RVA: 0x002B1D30 File Offset: 0x002AFF30
	// (remove) Token: 0x06001248 RID: 4680 RVA: 0x002B1D68 File Offset: 0x002AFF68
	public event Action<BotOwner> OnLeave;

	// Token: 0x17000438 RID: 1080
	// (get) Token: 0x06001249 RID: 4681 RVA: 0x00181E7E File Offset: 0x0018007E
	// (set) Token: 0x0600124A RID: 4682 RVA: 0x00181E86 File Offset: 0x00180086
	public bool WannaLeave { get; set; }

	// Token: 0x17000439 RID: 1081
	// (get) Token: 0x0600124B RID: 4683 RVA: 0x00181E8F File Offset: 0x0018008F
	// (set) Token: 0x0600124C RID: 4684 RVA: 0x00181E97 File Offset: 0x00180097
	public bool LeaveComplete { get; set; }

	// Token: 0x0600124D RID: 4685 RVA: 0x00181EA0 File Offset: 0x001800A0
	public BotLeaveData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x002B1DA0 File Offset: 0x002AFFA0
	public void Activate(float leaveDist)
	{
		this.DistToCanLeave = leaveDist;
		this.CanLeaveByMyself = (this.DistToCanLeave > 1f);
		this.GotoPeriod = new GClass25(5f, new Action(this.method_0), false);
		this.CheckPeriod = new GClass25(10f, new Action(this.CheckCanLeave), false);
		bool flag = false;
		WildSpawnType role = this.BotOwner_0.Profile.Info.Settings.Role;
		if (role <= WildSpawnType.assault)
		{
			flag = true;
		}
		this.CanLeaveByMyself = (flag && this.CanLeaveByMyself);
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00181EC6 File Offset: 0x001800C6
	public void DoLeaveExternal()
	{
		this.method_1();
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x002B1E38 File Offset: 0x002B0038
	public void CheckCanLeave()
	{
		if (!this.CanLeaveByMyself)
		{
			return;
		}
		if (this.WannaLeave)
		{
			return;
		}
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			return;
		}
		if (Time.time - this.BotOwner_0.ActivateTime < this.MinLeaveTime)
		{
			return;
		}
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (keyValuePair.Value.Distance < this.DistToCanLeave)
			{
				return;
			}
		}
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair2 in this.BotOwner_0.BotsGroup.Neutrals)
		{
			if ((keyValuePair2.Key.Position - this.BotOwner_0.Position).sqrMagnitude < this.DistToCanLeave * this.DistToCanLeave)
			{
				return;
			}
		}
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			if (this.BotOwner_0.BotsGroup.Member(i).Profile.Info.Settings.IsBossOrFollower())
			{
				return;
			}
		}
		if (this.BotOwner_0.BotRequestController.CurRequest != null)
		{
			GClass592 gclass = this.BotOwner_0.BotRequestController.CurRequest as GClass592;
			if (gclass != null && !gclass.Requester.IsAI)
			{
				return;
			}
		}
		this.method_1();
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00181ECE File Offset: 0x001800CE
	public void UpdateByNode()
	{
		if (this.WannaLeave)
		{
			this.GotoPeriod.Update();
		}
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00181EE3 File Offset: 0x001800E3
	public void UpdateFromLayer()
	{
		this.CheckPeriod.Update();
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x00181EF0 File Offset: 0x001800F0
	public void BlockLeave()
	{
		this.CanLeave = false;
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x002B1FF0 File Offset: 0x002B01F0
	public void RemoveFromMap()
	{
		Action<BotOwner> onLeave = this.OnLeave;
		if (onLeave != null)
		{
			onLeave(this.BotOwner_0);
		}
		this.OnLeave = null;
		this.BotOwner_0.Deactivate();
		this.BotOwner_0.Dispose();
		this.LeaveComplete = true;
		this.BotOwner_0.BotsGroup.BotGame.BotDespawn(this.BotOwner_0);
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x002B2054 File Offset: 0x002B0254
	public void method_0()
	{
		if ((this.BotOwner_0.Position - this.PointToLeave).sqrMagnitude < 4f)
		{
			this.RemoveFromMap();
			return;
		}
		this.BotOwner_0.Steering.LookToMovingDirection();
		this.BotOwner_0.GoToPoint(this.PointToLeave, true, -1f, false, true, true, false, false);
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x002B20BC File Offset: 0x002B02BC
	public void method_1()
	{
		if (!this.CanLeave)
		{
			return;
		}
		BotZone botZone = this.BotOwner_0.BotsGroup.BotZone;
		if (botZone.UnSpawnPoints != null && botZone.UnSpawnPoints.Length != 0)
		{
			Vector3 position = this.BotOwner_0.Position;
			IPositionPoint[] unSpawnPoints = this.BotOwner_0.BotsGroup.BotZone.UnSpawnPoints;
			int nearEntity = GClass369.GetNearEntity(position, unSpawnPoints);
			this.PointToLeave = this.BotOwner_0.BotsGroup.BotZone.UnSpawnPoints[nearEntity].transform.position;
		}
		else
		{
			int nearEntity2 = GClass369.GetNearEntity(botZone.SpawnPointMarkers.Count, new Func<int, Vector3>(this.method_2));
			this.PointToLeave = this.BotOwner_0.BotsGroup.BotZone.SpawnPointMarkers[nearEntity2].SpawnPoint.Position;
		}
		this.BotOwner_0.StandBy.Activate();
		this.WannaLeave = true;
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x00181EF9 File Offset: 0x001800F9
	public void Dispose()
	{
		this.CheckPeriod = null;
		this.OnLeave = null;
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x00181F09 File Offset: 0x00180109
	[CompilerGenerated]
	public Vector3 method_2(int i)
	{
		return this.BotOwner_0.Position - this.BotOwner_0.BotsGroup.BotZone.SpawnPointMarkers[i].SpawnPoint.Position;
	}

	// Token: 0x04000E49 RID: 3657
	[NonSerialized]
	public Vector3 PointToLeave;

	// Token: 0x04000E4A RID: 3658
	[NonSerialized]
	public GClass25 GotoPeriod;

	// Token: 0x04000E4B RID: 3659
	[NonSerialized]
	public GClass25 CheckPeriod;

	// Token: 0x04000E4C RID: 3660
	[NonSerialized]
	public bool CanLeave = true;

	// Token: 0x04000E4D RID: 3661
	[NonSerialized]
	public bool CanLeaveByMyself;

	// Token: 0x04000E4E RID: 3662
	[NonSerialized]
	public float DistToCanLeave = 300f;

	// Token: 0x04000E4F RID: 3663
	[NonSerialized]
	public float MinLeaveTime = 59940f;
}
