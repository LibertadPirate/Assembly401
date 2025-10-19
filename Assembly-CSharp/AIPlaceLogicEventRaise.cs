using System;
using Comfort.Common;
using EFT;

// Token: 0x020004EC RID: 1260
public class AIPlaceLogicEventRaise : AIPlaceInfoLogic
{
	// Token: 0x060029D3 RID: 10707 RVA: 0x0019261E File Offset: 0x0019081E
	public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
	{
		base.Init(aiPlaceInfo, botsController);
		this.aiplaceInfo_0 = aiPlaceInfo;
		this.aiplaceInfo_0.OnPlayerEnter += this.method_1;
		this.aiplaceInfo_0.OnPlayerExit += this.method_0;
	}

	// Token: 0x060029D4 RID: 10708 RVA: 0x0019265D File Offset: 0x0019085D
	public void method_0(Player player)
	{
		if (this.ExitRaise)
		{
			Singleton<BotEventHandler>.Instance.AnyEvent(this.EventName);
		}
	}

	// Token: 0x060029D5 RID: 10709 RVA: 0x00192677 File Offset: 0x00190877
	public void method_1(Player player)
	{
		if (this.EnterRaise)
		{
			Singleton<BotEventHandler>.Instance.AnyEvent(this.EventName);
		}
	}

	// Token: 0x060029D6 RID: 10710 RVA: 0x0031DDE0 File Offset: 0x0031BFE0
	public override void Dispose()
	{
		if (this.aiplaceInfo_0 != null)
		{
			this.aiplaceInfo_0.OnPlayerEnter -= this.method_1;
			this.aiplaceInfo_0.OnPlayerExit -= this.method_0;
		}
		base.Dispose();
	}

	// Token: 0x04002163 RID: 8547
	public string EventName = "none";

	// Token: 0x04002164 RID: 8548
	private AIPlaceInfo aiplaceInfo_0;

	// Token: 0x04002165 RID: 8549
	public bool EnterRaise = true;

	// Token: 0x04002166 RID: 8550
	public bool ExitRaise;
}
