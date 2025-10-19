using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;

// Token: 0x020004EB RID: 1259
public class AIPlaceLogicAgroTagilla : AIPlaceInfoLogic
{
	// Token: 0x060029CB RID: 10699 RVA: 0x0031DB9C File Offset: 0x0031BD9C
	public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
	{
		this.gclass25_0 = new GClass25(10f, new Action(this.method_1), false);
		base.Init(aiPlaceInfo, botsController);
		this.aiplaceInfo_0 = aiPlaceInfo;
		List<AIPlaceInfo> places = botsController.CoversData.AIPlaceInfoHolder.Places;
		this.IsEnableTimeTest = true;
		Singleton<BotEventHandler>.Instance.OnEvent += this.method_0;
		this.aiplaceInfo_0.OnPlayerEnter += this.method_3;
		this.aiplaceInfo_0.OnPlayerExit += this.method_2;
	}

	// Token: 0x060029CC RID: 10700 RVA: 0x0031DC34 File Offset: 0x0031BE34
	public void method_0(string obj)
	{
		if (this._isEventStopped)
		{
			return;
		}
		if (this.bool_0)
		{
			return;
		}
		if (obj.Equals("alarm"))
		{
			this.bool_0 = true;
			return;
		}
		if (obj.Equals("alarm_stop"))
		{
			Singleton<BotEventHandler>.Instance.OnEvent -= this.method_0;
			this._isEventStopped = true;
			this.IdsOfVisitedPlayers.Clear();
		}
	}

	// Token: 0x060029CD RID: 10701 RVA: 0x0031DCA0 File Offset: 0x0031BEA0
	public void method_1()
	{
		foreach (BotOwner botOwner in Singleton<IBotGame>.Instance.BotsController.Bots.BotOwners)
		{
			if (botOwner.Profile.Info.Settings.Role == WildSpawnType.bossTagillaAgro)
			{
				foreach (IPlayer player in this.IdsOfVisitedPlayers)
				{
					if (!botOwner.EnemiesController.IsEnemy(player))
					{
						botOwner.BotsGroup.AddEnemy(player, EBotEnemyCause.tagillaAlarm);
					}
					botOwner.BotsGroup.ReportAboutEnemy(player, EEnemyPartVisibleType.Visible, botOwner);
				}
			}
		}
	}

	// Token: 0x060029CE RID: 10702 RVA: 0x001925CD File Offset: 0x001907CD
	public void method_2(Player player)
	{
	}

	// Token: 0x060029CF RID: 10703 RVA: 0x001925CF File Offset: 0x001907CF
	public void Update()
	{
		if (this._isEventStopped)
		{
			return;
		}
		GClass25 gclass = this.gclass25_0;
		if (gclass == null)
		{
			return;
		}
		gclass.Update();
	}

	// Token: 0x060029D0 RID: 10704 RVA: 0x001925EA File Offset: 0x001907EA
	public void method_3(Player player)
	{
		if (this._isEventStopped)
		{
			return;
		}
		if (player.IsAI)
		{
			return;
		}
		this.IdsOfVisitedPlayers.Add(player);
	}

	// Token: 0x060029D1 RID: 10705 RVA: 0x0031DD78 File Offset: 0x0031BF78
	public override void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnEvent -= this.method_0;
		if (this.aiplaceInfo_0 != null)
		{
			this.aiplaceInfo_0.OnPlayerEnter -= this.method_3;
			this.aiplaceInfo_0.OnPlayerExit -= this.method_2;
		}
		base.Dispose();
	}

	// Token: 0x0400215A RID: 8538
	private AIPlaceInfo aiplaceInfo_0;

	// Token: 0x0400215B RID: 8539
	public HashSet<IPlayer> IdsOfVisitedPlayers = new HashSet<IPlayer>();

	// Token: 0x0400215C RID: 8540
	private float float_0;

	// Token: 0x0400215D RID: 8541
	public bool IsEnableTimeTest;

	// Token: 0x0400215E RID: 8542
	public bool _isEventStopped;

	// Token: 0x0400215F RID: 8543
	private GClass25 gclass25_0;

	// Token: 0x04002160 RID: 8544
	private const string string_0 = "alarm_stop";

	// Token: 0x04002161 RID: 8545
	private const string string_1 = "alarm";

	// Token: 0x04002162 RID: 8546
	private bool bool_0;
}
