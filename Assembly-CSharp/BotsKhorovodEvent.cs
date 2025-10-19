using System;
using System.Collections.Generic;
using EFT;

// Token: 0x02000577 RID: 1399
public class BotsKhorovodEvent : GClass670
{
	// Token: 0x170007BB RID: 1979
	// (get) Token: 0x06002D50 RID: 11600 RVA: 0x00194EB3 File Offset: 0x001930B3
	public override List<int> LayersToActivate
	{
		get
		{
			return new List<int>
			{
				503
			};
		}
	}

	// Token: 0x170007BC RID: 1980
	// (get) Token: 0x06002D51 RID: 11601 RVA: 0x00194EC5 File Offset: 0x001930C5
	public override List<int> LayersToDeActivate
	{
		get
		{
			return new List<int>();
		}
	}

	// Token: 0x06002D52 RID: 11602 RVA: 0x00194ECC File Offset: 0x001930CC
	public BotsKhorovodEvent(BotsEventsController botsEventsController, BotsClass botsList, LocationSettingsClass.Location.GClass1426 khorovodConfig) : base(botsList)
	{
		this.BotsEventsController = botsEventsController;
		this.Config = khorovodConfig;
		if (this.Config == null)
		{
			this.Config = new LocationSettingsClass.Location.GClass1426();
		}
	}

	// Token: 0x06002D53 RID: 11603 RVA: 0x00194EF6 File Offset: 0x001930F6
	public override bool CanActivate(BotOwner bot)
	{
		return true;
	}

	// Token: 0x06002D54 RID: 11604 RVA: 0x00194EF9 File Offset: 0x001930F9
	public override void Activate()
	{
		this.IsActive = true;
		this.BotsClass.OnBotAdd += this.method_1;
	}

	// Token: 0x06002D55 RID: 11605 RVA: 0x00194F19 File Offset: 0x00193119
	public override void Dispose()
	{
		this.BotsClass.OnBotAdd -= this.method_1;
		this.IsActive = false;
	}

	// Token: 0x06002D56 RID: 11606 RVA: 0x0032A23C File Offset: 0x0032843C
	public void ManualUpdate()
	{
		BotsPatrolGeneratorGameEvent botPatrolGeneratorGameEvent = this.BotsEventsController.BotPatrolGeneratorGameEvent;
		if (!this.IsActive && botPatrolGeneratorGameEvent.EventObjectCompleteSuccess)
		{
			this.Activate();
			this.Start("GeneratorCompleteSuccess");
		}
	}

	// Token: 0x06002D57 RID: 11607 RVA: 0x00194F39 File Offset: 0x00193139
	public void method_1(BotOwner botOwner)
	{
		if (this.IsActive)
		{
			base.method_0(botOwner);
		}
	}

	// Token: 0x04002449 RID: 9289
	public bool IsActive;

	// Token: 0x0400244A RID: 9290
	public readonly LocationSettingsClass.Location.GClass1426 Config;

	// Token: 0x0400244B RID: 9291
	[NonSerialized]
	public BotsEventsController BotsEventsController;
}
