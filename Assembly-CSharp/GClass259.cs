using System;
using EFT;

// Token: 0x0200017A RID: 378
public class GClass259 : GClass177<GClass26>
{
	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06000963 RID: 2403 RVA: 0x0017BB3F File Offset: 0x00179D3F
	public GClass596 GClass596_0
	{
		get
		{
			return this.BotOwner_0.BotRequestController.CurRequest as GClass596;
		}
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x0017BB56 File Offset: 0x00179D56
	public GClass259(BotOwner bot) : base(bot)
	{
		this.Gclass214_0 = new GClass214(bot);
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x0028C578 File Offset: 0x0028A778
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if ((this.BotOwner_0.Position - this.GClass596_0.Door.transform.position).sqrMagnitude < 2f)
		{
			this.BotOwner_0.DoorOpener.Interact(this.GClass596_0.Door, EInteractionType.Open);
			return;
		}
		this.Gclass214_0.UpdateNodeByBrain(data);
	}

	// Token: 0x040007FA RID: 2042
	[NonSerialized]
	public GClass214 Gclass214_0;
}
