using System;
using EFT;

// Token: 0x02000152 RID: 338
public class GClass199 : GClass177<GClass26>
{
	// Token: 0x060008B3 RID: 2227 RVA: 0x0017B247 File Offset: 0x00179447
	public GClass199(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x0017B250 File Offset: 0x00179450
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.method_0();
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x0017B258 File Offset: 0x00179458
	public void method_0()
	{
		this.BotOwner_0.DeadBodyData.EndInspection();
	}
}
