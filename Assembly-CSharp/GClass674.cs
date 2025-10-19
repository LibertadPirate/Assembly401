using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000573 RID: 1395
public class GClass674
{
	// Token: 0x170007A6 RID: 1958
	// (get) Token: 0x06002D06 RID: 11526 RVA: 0x00194AFD File Offset: 0x00192CFD
	public IPlayer Target
	{
		get
		{
			return this.Iplayer_0;
		}
	}

	// Token: 0x170007A7 RID: 1959
	// (get) Token: 0x06002D07 RID: 11527 RVA: 0x00194B05 File Offset: 0x00192D05
	public Vector3 CallerPosition
	{
		get
		{
			return this.Iplayer_1.Position;
		}
	}

	// Token: 0x170007A8 RID: 1960
	// (get) Token: 0x06002D08 RID: 11528 RVA: 0x00194B12 File Offset: 0x00192D12
	public Vector3 CurPosition
	{
		get
		{
			return this.Iplayer_0.Position;
		}
	}

	// Token: 0x170007A9 RID: 1961
	// (get) Token: 0x06002D09 RID: 11529 RVA: 0x003292FC File Offset: 0x003274FC
	public Vector3 TargetLastSeenPosition
	{
		get
		{
			if (this.Iplayer_1.AIData.BotOwner.Memory.HaveEnemy)
			{
				return this.Iplayer_1.AIData.BotOwner.Memory.GoalEnemy.EnemyLastPositionReal;
			}
			return this.Iplayer_0.Position;
		}
	}

	// Token: 0x170007AA RID: 1962
	// (get) Token: 0x06002D0A RID: 11530 RVA: 0x00194B1F File Offset: 0x00192D1F
	public float Single_0
	{
		get
		{
			return this.Gclass1425_0.ZombieCallRadiusLimit;
		}
	}

	// Token: 0x170007AB RID: 1963
	// (get) Token: 0x06002D0B RID: 11531 RVA: 0x00194B2C File Offset: 0x00192D2C
	public float Single_1
	{
		get
		{
			return this.Gclass1425_0.ZombieCallDeltaRadius;
		}
	}

	// Token: 0x170007AC RID: 1964
	// (get) Token: 0x06002D0C RID: 11532 RVA: 0x00194B39 File Offset: 0x00192D39
	// (set) Token: 0x06002D0D RID: 11533 RVA: 0x00194B41 File Offset: 0x00192D41
	public bool Disposed { get; set; }

	// Token: 0x170007AD RID: 1965
	// (get) Token: 0x06002D0E RID: 11534 RVA: 0x00194B4A File Offset: 0x00192D4A
	public bool TargetAllowToSpawnCrowd
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x06002D0F RID: 11535 RVA: 0x00329350 File Offset: 0x00327550
	public GClass674(IPlayer curTarget, BotOwner zombieCaller, Action<GClass674> OnStop, LocationSettingsClass.Location.GClass1425 halloweenParams)
	{
		this.Iplayer_0 = curTarget;
		this.Iplayer_1 = zombieCaller.GetPlayer;
		this.Iplayer_1.OnIPlayerDeadOrUnspawn += this.FindNextCallerOrDisposePursuit;
		this.Action_0 = OnStop;
		this.Gclass1425_0 = halloweenParams;
		this.Bool_0 = this.method_0(curTarget);
		this.Iplayer_0.OnIPlayerDeadOrUnspawn += this.method_3;
		this.Gclass25_0 = new GClass25(this.Gclass1425_0.ZombieCallPeriodSec, new Action(this.method_1), false);
	}

	// Token: 0x06002D10 RID: 11536 RVA: 0x003293F0 File Offset: 0x003275F0
	public bool method_0(IPlayer trg)
	{
		return !trg.IsAI || trg.AIData.BotOwner.Profile.Info.Settings.Role == WildSpawnType.pmcBEAR || trg.AIData.BotOwner.Profile.Info.Settings.Role == WildSpawnType.pmcUSEC;
	}

	// Token: 0x06002D11 RID: 11537 RVA: 0x00329450 File Offset: 0x00327650
	public bool Contains(IPlayer bot)
	{
		using (List<BotOwner>.Enumerator enumerator = this.List_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetPlayer.ProfileId == bot.ProfileId)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002D12 RID: 11538 RVA: 0x003294BC File Offset: 0x003276BC
	public void method_1()
	{
		this.Float_0 += this.Single_1;
		if (this.Float_0 >= this.Single_0)
		{
			this.Float_0 = this.Single_0;
		}
		float num = this.Float_0 * this.Float_0;
		if (!this.Iplayer_1.HealthController.IsAlive || !this.Iplayer_1.AIData.BotOwner.Memory.HaveEnemy || this.Iplayer_1.AIData.BotOwner.Memory.GoalEnemy.Person != this.Iplayer_0)
		{
			this.FindNextCallerOrDisposePursuit(this.Iplayer_1);
			if (this.Disposed)
			{
				return;
			}
		}
		foreach (BotOwner botOwner in this.List_0)
		{
			if (botOwner.HealthController.IsAlive && this.Iplayer_0.Position.SqrDistance(botOwner.Position) <= num)
			{
				botOwner.GameEventsData.HalloweenGameEvent.Call(this.TargetLastSeenPosition, num, this);
			}
		}
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x003295EC File Offset: 0x003277EC
	public void FindNextCallerOrDisposePursuit(IPlayer obj)
	{
		foreach (BotOwner botOwner in this.List_0)
		{
			if (botOwner != null && botOwner.GetPlayer.HealthController.IsAlive && botOwner.Memory.GoalEnemy != null && botOwner.Memory.GoalEnemy.Person == this.Target)
			{
				this.Iplayer_1 = botOwner;
				return;
			}
		}
		this.method_5();
	}

	// Token: 0x06002D14 RID: 11540 RVA: 0x00194B52 File Offset: 0x00192D52
	public void ManualUpdate()
	{
		this.Gclass25_0.Update();
	}

	// Token: 0x06002D15 RID: 11541 RVA: 0x00194B5F File Offset: 0x00192D5F
	public void AddZombie(BotOwner bot)
	{
		this.List_0.Add(bot);
		bot.OnIPlayerDeadOrUnspawn += this.method_2;
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x0032968C File Offset: 0x0032788C
	public void method_2(IPlayer obj)
	{
		if (obj.AIData.BotOwner != null)
		{
			BotOwner botOwner = obj.AIData.BotOwner;
			this.List_0.Remove(botOwner);
			botOwner.OnIPlayerDeadOrUnspawn -= this.method_2;
		}
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x00194B7F File Offset: 0x00192D7F
	public void method_3(IPlayer obj)
	{
		if (!this.method_4())
		{
			this.method_5();
		}
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x00194B8F File Offset: 0x00192D8F
	public bool method_4()
	{
		return false;
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x003296D8 File Offset: 0x003278D8
	public void method_5()
	{
		foreach (BotOwner botOwner in this.List_0)
		{
			botOwner.OnIPlayerDeadOrUnspawn -= this.method_2;
		}
		Action<GClass674> action_ = this.Action_0;
		if (action_ != null)
		{
			action_(this);
		}
		this.Disposed = true;
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x00194B92 File Offset: 0x00192D92
	public bool ReadyToSpawn()
	{
		return this.Float_0 >= this.Single_0;
	}

	// Token: 0x04002427 RID: 9255
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x04002428 RID: 9256
	[NonSerialized]
	public IPlayer Iplayer_1;

	// Token: 0x04002429 RID: 9257
	[NonSerialized]
	public List<BotOwner> List_0 = new List<BotOwner>();

	// Token: 0x0400242A RID: 9258
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x0400242B RID: 9259
	[NonSerialized]
	public Action<GClass674> Action_0;

	// Token: 0x0400242C RID: 9260
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400242D RID: 9261
	[NonSerialized]
	public LocationSettingsClass.Location.GClass1425 Gclass1425_0;

	// Token: 0x0400242E RID: 9262
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400242F RID: 9263
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
