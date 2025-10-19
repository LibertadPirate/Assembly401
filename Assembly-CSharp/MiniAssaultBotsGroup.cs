using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000463 RID: 1123
public class MiniAssaultBotsGroup
{
	// Token: 0x170005F5 RID: 1525
	// (get) Token: 0x060024CE RID: 9422 RVA: 0x0018F55B File Offset: 0x0018D75B
	// (set) Token: 0x060024CF RID: 9423 RVA: 0x0018F563 File Offset: 0x0018D763
	public AIDangerArea AreaToAssaut { get; set; }

	// Token: 0x060024D0 RID: 9424 RVA: 0x0030ADB0 File Offset: 0x00308FB0
	public MiniAssaultBotsGroup(AIDangerArea area, List<BotOwner> botForAssault)
	{
		this.AreaToAssaut = area;
		foreach (BotOwner key in botForAssault)
		{
			this.BotForAssault.Add(key, EBotAssaultAreaStatus.shallGoClose);
		}
		foreach (KeyValuePair<BotOwner, EBotAssaultAreaStatus> keyValuePair in this.BotForAssault)
		{
			keyValuePair.Key.AssaultDangerArea.SetActivaArea(this);
			this.method_1(keyValuePair.Key);
		}
	}

	// Token: 0x060024D1 RID: 9425 RVA: 0x0018F56C File Offset: 0x0018D76C
	public void BotStartAssault(BotOwner bot)
	{
		if (this.method_0(bot, EBotAssaultAreaStatus.completed))
		{
			bot.BotsGroup.BotZone.ZoneDangerAreas.Complete(this.AreaToAssaut);
		}
	}

	// Token: 0x060024D2 RID: 9426 RVA: 0x0018F593 File Offset: 0x0018D793
	public void BotIsReady(BotOwner bot)
	{
		if (this.method_0(bot, EBotAssaultAreaStatus.assault))
		{
			this.Status = EBotAssaultAreaStatus.assault;
		}
	}

	// Token: 0x060024D3 RID: 9427 RVA: 0x0030AE78 File Offset: 0x00309078
	public bool method_0(BotOwner bot, EBotAssaultAreaStatus status)
	{
		if (this.BotForAssault.ContainsKey(bot))
		{
			this.BotForAssault[bot] = status;
		}
		bool result = true;
		foreach (KeyValuePair<BotOwner, EBotAssaultAreaStatus> keyValuePair in this.BotForAssault)
		{
			if (keyValuePair.Value != status)
			{
				result = false;
			}
		}
		return result;
	}

	// Token: 0x060024D4 RID: 9428 RVA: 0x0030AEF0 File Offset: 0x003090F0
	public void method_1(BotOwner bot)
	{
		MiniAssaultBotsGroup.Class276 @class = new MiniAssaultBotsGroup.Class276();
		@class.miniAssaultBotsGroup_0 = this;
		@class.bot = bot;
		@class.bot.GetPlayer.OnPlayerDeadOrUnspawn += @class.method_0;
	}

	// Token: 0x060024D5 RID: 9429 RVA: 0x0018F5A6 File Offset: 0x0018D7A6
	public void Dispose()
	{
		this.AreaToAssaut = null;
		this.BotForAssault.Clear();
	}

	// Token: 0x04001A01 RID: 6657
	public EBotAssaultAreaStatus Status;

	// Token: 0x04001A02 RID: 6658
	[NonSerialized]
	public Dictionary<BotOwner, EBotAssaultAreaStatus> BotForAssault = new Dictionary<BotOwner, EBotAssaultAreaStatus>();

	// Token: 0x020022DD RID: 8925
	[CompilerGenerated]
	public class Class276
	{
		// Token: 0x06010F45 RID: 69445 RVA: 0x002306D4 File Offset: 0x0022E8D4
		public void method_0(Player player)
		{
			this.miniAssaultBotsGroup_0.BotForAssault.Remove(this.bot);
		}

		// Token: 0x0400D1DF RID: 53727
		public MiniAssaultBotsGroup miniAssaultBotsGroup_0;

		// Token: 0x0400D1E0 RID: 53728
		public BotOwner bot;
	}
}
