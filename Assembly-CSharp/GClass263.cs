using System;
using EFT;
using UnityEngine;

// Token: 0x0200017E RID: 382
public class GClass263 : GClass177<GClass26>
{
	// Token: 0x0600096C RID: 2412 RVA: 0x0017BBAA File Offset: 0x00179DAA
	public GClass263(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600096D RID: 2413 RVA: 0x0028C6A4 File Offset: 0x0028A8A4
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.Mover.Stop();
		if (this.BotOwner_0.Gesture.CurRequestExecuting())
		{
			Vector3 vector = this.BotOwner_0.Gesture.CurRequest.Requester.Transform.position - this.BotOwner_0.Transform.position;
			if (this.BotOwner_0.Gesture.CurRequest.Executing == AIRequestStage.lookAt && GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(this.BotOwner_0.LookDirection), GClass855.NormalizeFastSelf(vector), this.VISIBLE_SECTOR))
			{
				this.BotOwner_0.Gesture.StartSecondPart();
			}
			this.BotOwner_0.Steering.LookToDirection(vector);
			return;
		}
		this.BotOwner_0.Gesture.StartExecuteCur();
	}

	// Token: 0x040007FB RID: 2043
	public readonly float VISIBLE_SECTOR = 0.7660444f;
}
