using System;
using EFT;
using UnityEngine;

// Token: 0x0200018F RID: 399
public class GClass272 : GClass177<GClass26>
{
	// Token: 0x06000990 RID: 2448 RVA: 0x0017BD69 File Offset: 0x00179F69
	public GClass272(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x0028CE20 File Offset: 0x0028B020
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.SetPose(0.1f);
		this.BotOwner_0.StopMove();
		if (!this.BotOwner_0.MinesData.Planting && this.BotOwner_0.MinesData.CurrentActive != null)
		{
			Vector3 vector = this.BotOwner_0.MinesData.CurrentActive.Position - this.BotOwner_0.Position;
			vector.y = 0f;
			if (vector.sqrMagnitude > 0.01f)
			{
				this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.MinesData.CurrentActive.Position);
			}
			this.BotOwner_0.MinesData.StartPlant(this.BotOwner_0.MinesData.CurrentActive);
		}
	}
}
