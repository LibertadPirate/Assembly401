using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000576 RID: 1398
public class BotsForceAttackEvent : GClass670
{
	// Token: 0x06002D3D RID: 11581 RVA: 0x00194D11 File Offset: 0x00192F11
	public BotsForceAttackEvent(GameDateTime gameDateTime, BotsClass botsList, ZoneLeaveControllerClass botZonesLeaveController) : base(botsList)
	{
		this.BotZonesLeaveController = botZonesLeaveController;
		this.GameTime = gameDateTime;
	}

	// Token: 0x170007B9 RID: 1977
	// (get) Token: 0x06002D3E RID: 11582 RVA: 0x00194D49 File Offset: 0x00192F49
	public override List<int> LayersToActivate
	{
		get
		{
			return new List<int>
			{
				501,
				502
			};
		}
	}

	// Token: 0x170007BA RID: 1978
	// (get) Token: 0x06002D3F RID: 11583 RVA: 0x00194D66 File Offset: 0x00192F66
	public override List<int> LayersToDeActivate
	{
		get
		{
			return new List<int>();
		}
	}

	// Token: 0x06002D40 RID: 11584 RVA: 0x00194D6D File Offset: 0x00192F6D
	public override bool Start(string cause)
	{
		if (base.Start(cause))
		{
			this.BotZonesLeaveController.NoZoneBlocks = true;
			return true;
		}
		return false;
	}

	// Token: 0x06002D41 RID: 11585 RVA: 0x00194D87 File Offset: 0x00192F87
	public override bool CanActivate(BotOwner bot)
	{
		return bot.Settings.FileSettings.Mind.ACTIVE_FORCE_ATTACK_EVENTS;
	}

	// Token: 0x06002D42 RID: 11586 RVA: 0x00194D9E File Offset: 0x00192F9E
	public override void BotEventActive(BotOwner bot)
	{
		bot.PriorityAxeTarget.AllPursuit = true;
		bot.LeaveData.BlockLeave();
		base.BotEventActive(bot);
	}

	// Token: 0x06002D43 RID: 11587 RVA: 0x00194DBE File Offset: 0x00192FBE
	public void ExternalStart()
	{
		this.Start("external");
	}

	// Token: 0x06002D44 RID: 11588 RVA: 0x0032A040 File Offset: 0x00328240
	public override void Activate()
	{
		this.method_2(this.IdsInteractableToActivate, LocalBotSettingsProviderClass.Core.ACTIVE_FORCE_ATTACK_EVENTS_INTERACTABLE_IDS);
		this.method_2(this.IdsZoneToActivate, LocalBotSettingsProviderClass.Core.ACTIVE_FORCE_ATTACK_EVENTS_ZONE_IDS);
		this.IdsEventsToActivate = new HashSet<string>
		{
			"weatherEvent"
		};
		this.BotsClass.OnBotAdd += this.method_1;
		DateTime dateTime = this.GameTime.Calculate();
		int active_FORCE_ATTACK_EVENTS_HOUR_START = LocalBotSettingsProviderClass.Core.ACTIVE_FORCE_ATTACK_EVENTS_HOUR_START;
		if (active_FORCE_ATTACK_EVENTS_HOUR_START > 0)
		{
			int num = dateTime.Hour * 3600 + dateTime.Minute * 60 + dateTime.Second - active_FORCE_ATTACK_EVENTS_HOUR_START * 3600;
			this.Timer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)num), false);
			this.Timer.OnTimer += this.method_6;
		}
		this.OnInteractObject = new BotEventHandler.GDelegate30(this.method_7);
		if (Singleton<BotEventHandler>.Instance != null)
		{
			Singleton<BotEventHandler>.Instance.OnInteractObject += this.OnInteractObject;
		}
		this.OnPlayerComeToZone = new Action<string>(this.method_8);
		if (Singleton<BotEventHandler>.Instance != null)
		{
			Singleton<BotEventHandler>.Instance.OnPlayerComeToPlace += this.OnPlayerComeToZone;
		}
		this.OnEvent = new Action<string>(this.method_9);
		if (Singleton<BotEventHandler>.Instance != null)
		{
			Singleton<BotEventHandler>.Instance.OnEvent += this.OnEvent;
		}
		if (LocalBotSettingsProviderClass.Core.START_ACTIVE_FORCE_ATTACK_PLAYER_EVENT)
		{
			this.Start("OnStart");
		}
	}

	// Token: 0x06002D45 RID: 11589 RVA: 0x00194DCC File Offset: 0x00192FCC
	public void method_1(BotOwner bot)
	{
		if (this.Bool_0)
		{
			base.method_0(bot);
		}
	}

	// Token: 0x06002D46 RID: 11590 RVA: 0x0032A1B4 File Offset: 0x003283B4
	public void method_2(HashSet<string> ids, string from)
	{
		foreach (string item in from.Split(',', StringSplitOptions.None))
		{
			ids.Add(item);
		}
	}

	// Token: 0x06002D47 RID: 11591 RVA: 0x00194DDD File Offset: 0x00192FDD
	public bool method_3(string id)
	{
		bool flag = this.IdsEventsToActivate.Contains(id);
		if (flag)
		{
			this.Start("event id:" + id);
		}
		return flag;
	}

	// Token: 0x06002D48 RID: 11592 RVA: 0x00194E00 File Offset: 0x00193000
	public bool method_4(string id)
	{
		bool flag = this.IdsZoneToActivate.Contains(id);
		if (flag)
		{
			this.Start("zone:" + id);
		}
		return flag;
	}

	// Token: 0x06002D49 RID: 11593 RVA: 0x00194E23 File Offset: 0x00193023
	public bool method_5(string doorId)
	{
		bool flag = this.IdsInteractableToActivate.Contains(doorId);
		if (flag)
		{
			this.Start("doorid:" + doorId);
		}
		return flag;
	}

	// Token: 0x06002D4A RID: 11594 RVA: 0x00194E46 File Offset: 0x00193046
	public void DebugActivate()
	{
		this.Start("debug");
	}

	// Token: 0x06002D4B RID: 11595 RVA: 0x0032A1E8 File Offset: 0x003283E8
	public new void Dispose()
	{
		this.BotsClass.OnBotAdd -= this.method_1;
		Singleton<BotEventHandler>.Instance.OnInteractObject -= this.OnInteractObject;
		Singleton<BotEventHandler>.Instance.OnEvent -= this.OnEvent;
		Singleton<BotEventHandler>.Instance.OnPlayerComeToPlace -= this.OnPlayerComeToZone;
	}

	// Token: 0x06002D4C RID: 11596 RVA: 0x00194E54 File Offset: 0x00193054
	[CompilerGenerated]
	public void method_6()
	{
		this.Start("hour");
	}

	// Token: 0x06002D4D RID: 11597 RVA: 0x00194E62 File Offset: 0x00193062
	[CompilerGenerated]
	public void method_7(string id, Vector3 position)
	{
		if (this.method_5(id))
		{
			Singleton<BotEventHandler>.Instance.OnInteractObject -= this.OnInteractObject;
		}
	}

	// Token: 0x06002D4E RID: 11598 RVA: 0x00194E7D File Offset: 0x0019307D
	[CompilerGenerated]
	public void method_8(string id)
	{
		if (this.method_4(id))
		{
			Singleton<BotEventHandler>.Instance.OnPlayerComeToPlace -= this.OnPlayerComeToZone;
		}
	}

	// Token: 0x06002D4F RID: 11599 RVA: 0x00194E98 File Offset: 0x00193098
	[CompilerGenerated]
	public void method_9(string id)
	{
		if (this.method_3(id))
		{
			Singleton<BotEventHandler>.Instance.OnEvent -= this.OnEvent;
		}
	}

	// Token: 0x04002440 RID: 9280
	[NonSerialized]
	public HashSet<string> IdsInteractableToActivate = new HashSet<string>();

	// Token: 0x04002441 RID: 9281
	[NonSerialized]
	public HashSet<string> IdsZoneToActivate = new HashSet<string>();

	// Token: 0x04002442 RID: 9282
	[NonSerialized]
	public HashSet<string> IdsEventsToActivate = new HashSet<string>();

	// Token: 0x04002443 RID: 9283
	[NonSerialized]
	public GClass641.IBotTimer Timer;

	// Token: 0x04002444 RID: 9284
	[NonSerialized]
	public GameDateTime GameTime;

	// Token: 0x04002445 RID: 9285
	[NonSerialized]
	public BotEventHandler.GDelegate30 OnInteractObject;

	// Token: 0x04002446 RID: 9286
	[NonSerialized]
	public Action<string> OnPlayerComeToZone;

	// Token: 0x04002447 RID: 9287
	[NonSerialized]
	public Action<string> OnEvent;

	// Token: 0x04002448 RID: 9288
	[NonSerialized]
	public ZoneLeaveControllerClass BotZonesLeaveController;
}
