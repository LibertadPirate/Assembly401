using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200025E RID: 606
public class GClass444 : ABossLogic
{
	// Token: 0x170003B5 RID: 949
	// (get) Token: 0x06000F94 RID: 3988 RVA: 0x00180095 File Offset: 0x0017E295
	public BotHalloweenEvent BotHalloweenEvent_0
	{
		get
		{
			return this.BotOwner_0.BotsController.EventsController.BotHalloweenEvent;
		}
	}

	// Token: 0x170003B6 RID: 950
	// (get) Token: 0x06000F95 RID: 3989 RVA: 0x001800AC File Offset: 0x0017E2AC
	public AIPlaceInfoHalloweenCircle AIPlaceInfoHalloweenCircle_0
	{
		get
		{
			return this.BotHalloweenEvent_0.TargetCircle;
		}
	}

	// Token: 0x170003B7 RID: 951
	// (get) Token: 0x06000F96 RID: 3990 RVA: 0x001800B9 File Offset: 0x0017E2B9
	public Vector3 Vector3_0
	{
		get
		{
			return this.AIPlaceInfoHalloweenCircle_0.CenterPoint.position;
		}
	}

	// Token: 0x170003B8 RID: 952
	// (get) Token: 0x06000F97 RID: 3991 RVA: 0x001800CB File Offset: 0x0017E2CB
	public bool Boolean_0
	{
		get
		{
			return this.BotHalloweenEvent_0.IsEventRaised;
		}
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x001800D8 File Offset: 0x0017E2D8
	public GClass444(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x001800F8 File Offset: 0x0017E2F8
	public void StartRitual()
	{
		this.BotHalloweenEvent_0.StartRitual();
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x00180105 File Offset: 0x0017E305
	public override void SetPatrolMode()
	{
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x00180107 File Offset: 0x0017E307
	public override void Activate()
	{
		this.BotOwner_0.Boss.OnFollowerStatusChange += this.method_0;
		this.BotHalloweenEvent_0.SetupGroup(this.BotOwner_0.BotsGroup.Id);
		this.method_1();
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x002A73B4 File Offset: 0x002A55B4
	public override void BossLogicUpdate()
	{
		if (this.Float_0 > Time.time)
		{
			return;
		}
		bool bool_;
		if ((bool_ = (Time.time - this.BotOwner_0.BotsGroup.EnemyLastSeenTimeReal < 5f)) != this.Bool_0)
		{
			this.Bool_0 = bool_;
			this.method_1();
		}
		this.Float_0 = Time.time + (this.Bool_0 ? 30f : 3f);
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x002A7424 File Offset: 0x002A5624
	public bool ShouldCast(int id)
	{
		bool flag;
		return !this.Boolean_0 && this.Dictionary_0.TryGetValue(id, out flag) && flag;
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00180146 File Offset: 0x0017E346
	public Vector3 GetSummonCenter()
	{
		return this.Vector3_0;
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x0018014E File Offset: 0x0017E34E
	public Vector3 GetPosition(int ownerId)
	{
		return this.Dictionary_1[ownerId];
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x0018015C File Offset: 0x0017E35C
	public void method_0(BotOwner bot, FollowerStatusChange status)
	{
		this.method_1();
		if (status == FollowerStatusChange.Remove)
		{
			this.BotHalloweenEvent_0.KillFirstSectant();
		}
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x002A7450 File Offset: 0x002A5650
	public void method_1()
	{
		if (!this.BotHalloweenEvent_0.IsMyGroup(this.BotOwner_0.BotsGroup.Id))
		{
			return;
		}
		int placeIndex = 0;
		int isHolder = this.method_3(0, this.BotOwner_0, 0);
		foreach (BotOwner bot in this.BotOwner_0.Boss.Followers)
		{
			isHolder = this.method_3(isHolder, bot, placeIndex);
		}
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x00180173 File Offset: 0x0017E373
	public int method_2()
	{
		if (!this.Bool_0)
		{
			return this.BotHalloweenEvent_0.ToCircle;
		}
		if (this.BotOwner_0.BotsGroup.MembersCount == 1)
		{
			return 0;
		}
		return Mathf.Min(this.BotHalloweenEvent_0.ToCircle, 1);
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x002A74E4 File Offset: 0x002A56E4
	public int method_3(int isHolder, BotOwner bot, int placeIndex)
	{
		bool flag = isHolder < this.method_2();
		if (this.Dictionary_0.ContainsKey(bot.Id))
		{
			this.Dictionary_0[bot.Id] = flag;
		}
		else
		{
			this.Dictionary_0.Add(bot.Id, flag);
		}
		if (flag)
		{
			Vector3 position = this.AIPlaceInfoHalloweenCircle_0.CastPoints[isHolder].position;
			if (this.Dictionary_1.ContainsKey(bot.Id))
			{
				this.Dictionary_1[bot.Id] = position;
			}
			else
			{
				this.Dictionary_1.Add(bot.Id, position);
			}
			isHolder++;
		}
		return isHolder;
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x001801AF File Offset: 0x0017E3AF
	public override void Dispose()
	{
		if (!this.BotOwner_0.HealthController.IsAlive)
		{
			this.BotHalloweenEvent_0.KillFirstSectant();
		}
		this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_0;
	}

	// Token: 0x04000D03 RID: 3331
	[NonSerialized]
	public Dictionary<int, bool> Dictionary_0 = new Dictionary<int, bool>();

	// Token: 0x04000D04 RID: 3332
	[NonSerialized]
	public Dictionary<int, Vector3> Dictionary_1 = new Dictionary<int, Vector3>();

	// Token: 0x04000D05 RID: 3333
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000D06 RID: 3334
	[NonSerialized]
	public bool Bool_0;
}
