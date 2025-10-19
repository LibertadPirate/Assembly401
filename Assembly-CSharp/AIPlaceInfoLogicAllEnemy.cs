using System;
using System.Collections.Generic;
using EFT;

// Token: 0x020004E5 RID: 1253
public class AIPlaceInfoLogicAllEnemy : AIPlaceInfoLogic
{
	// Token: 0x060029B4 RID: 10676 RVA: 0x0031D76C File Offset: 0x0031B96C
	public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
	{
		this.botsController_0 = botsController;
		this.aiplaceInfo_0 = aiPlaceInfo;
		this.bool_0 = (this.EnemyList.Count > 0);
		foreach (WildSpawnType item in this.EnemyList)
		{
			this.hashSet_0.Add(item);
		}
		foreach (BotOwner botOwner in this.botsController_0.Bots.BotOwners)
		{
			if (this.hashSet_0.Contains(botOwner.Profile.Info.Settings.Role))
			{
				this.list_0.Add(botOwner);
			}
		}
		this.aiplaceInfo_0.OnPlayerEnter += this.method_2;
		this.botsController_0.Bots.OnBotAdd += this.method_1;
		this.botsController_0.Bots.OnBotRemove += this.method_0;
		base.Init(aiPlaceInfo, botsController);
	}

	// Token: 0x060029B5 RID: 10677 RVA: 0x0019243F File Offset: 0x0019063F
	public void method_0(BotOwner botOwner)
	{
		this.list_0.Remove(botOwner);
	}

	// Token: 0x060029B6 RID: 10678 RVA: 0x0019244E File Offset: 0x0019064E
	public void method_1(BotOwner botOwner)
	{
		if (this.hashSet_0.Contains(botOwner.Profile.Info.Settings.Role))
		{
			this.list_0.Add(botOwner);
		}
	}

	// Token: 0x060029B7 RID: 10679 RVA: 0x0031D8B0 File Offset: 0x0031BAB0
	public void method_2(Player player)
	{
		if (!this.bool_0)
		{
			return;
		}
		foreach (BotOwner botOwner in this.list_0)
		{
			botOwner.BotsGroup.CheckAndAddEnemy(player, false);
		}
	}

	// Token: 0x060029B8 RID: 10680 RVA: 0x0031D914 File Offset: 0x0031BB14
	public new void Dispose()
	{
		if (this.aiplaceInfo_0 != null)
		{
			this.aiplaceInfo_0.OnPlayerEnter -= this.method_2;
		}
		if (this.botsController_0 != null)
		{
			this.botsController_0.Bots.OnBotAdd -= this.method_1;
			this.botsController_0.Bots.OnBotRemove -= this.method_0;
		}
	}

	// Token: 0x04002145 RID: 8517
	public List<WildSpawnType> EnemyList = new List<WildSpawnType>();

	// Token: 0x04002146 RID: 8518
	private bool bool_0;

	// Token: 0x04002147 RID: 8519
	private readonly HashSet<WildSpawnType> hashSet_0 = new HashSet<WildSpawnType>();

	// Token: 0x04002148 RID: 8520
	private AIPlaceInfo aiplaceInfo_0;

	// Token: 0x04002149 RID: 8521
	private BotsController botsController_0;

	// Token: 0x0400214A RID: 8522
	private readonly List<BotOwner> list_0 = new List<BotOwner>();
}
