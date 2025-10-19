using System;
using EFT;

// Token: 0x020002AD RID: 685
public class BotTradersServices
{
	// Token: 0x1700044C RID: 1100
	// (get) Token: 0x060012F8 RID: 4856 RVA: 0x001827CC File Offset: 0x001809CC
	public BotLighthouseKeeperServices LighthouseKeeperServices
	{
		get
		{
			return this.LighthouseKeeperServices_1;
		}
	}

	// Token: 0x1700044D RID: 1101
	// (get) Token: 0x060012F9 RID: 4857 RVA: 0x001827D4 File Offset: 0x001809D4
	public BotBTRService BTRServices
	{
		get
		{
			return this.BtrServices;
		}
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x001827DC File Offset: 0x001809DC
	public BotTradersServices(BotsController botController)
	{
		this.LighthouseKeeperServices_1 = new BotLighthouseKeeperServices(botController);
		this.BtrServices = new BotBTRService(botController);
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x001827FC File Offset: 0x001809FC
	public void Dispose()
	{
		this.LighthouseKeeperServices_1.Dispose();
		this.BtrServices.Dispose();
		this.LighthouseKeeperServices_1 = null;
		this.BtrServices = null;
	}

	// Token: 0x04000EC3 RID: 3779
	[NonSerialized]
	public BotLighthouseKeeperServices LighthouseKeeperServices_1;

	// Token: 0x04000EC4 RID: 3780
	[NonSerialized]
	public BotBTRService BtrServices;
}
