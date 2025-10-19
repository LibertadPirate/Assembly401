using System;
using EFT;
using UnityEngine;

// Token: 0x0200013B RID: 315
public class GClass190 : GClass177<GClass26>
{
	// Token: 0x0600086E RID: 2158 RVA: 0x0017AEDB File Offset: 0x001790DB
	public GClass190(BotOwner bot) : base(bot)
	{
		this.Gclass275_0 = new GClass275(bot);
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x00287EB8 File Offset: 0x002860B8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (!this.Bool_0)
		{
			this.BotOwner_0.SetPose(1f);
			this.Vector3_0 = this.BotOwner_0.DeadBodyData.GetPointToShoot();
			IBotAiming currentAiming = this.BotOwner_0.AimingManager.CurrentAiming;
			currentAiming.SetTarget(this.Vector3_0);
			currentAiming.NodeUpdate();
			if (currentAiming.IsReady)
			{
				this.Float_0 = Time.time + 1.7f;
				this.Bool_0 = true;
			}
			return;
		}
		if (this.Float_0 < Time.time)
		{
			this.Bool_0 = false;
			this.Gclass275_0.UpdateNodeByBrain(data);
			return;
		}
	}

	// Token: 0x04000777 RID: 1911
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000778 RID: 1912
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000779 RID: 1913
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400077A RID: 1914
	[NonSerialized]
	public GClass275 Gclass275_0;
}
