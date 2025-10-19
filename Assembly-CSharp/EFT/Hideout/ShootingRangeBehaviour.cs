using System;

namespace EFT.Hideout
{
	// Token: 0x02001400 RID: 5120
	public class ShootingRangeBehaviour : GClass2447
	{
		// Token: 0x0600A486 RID: 42118 RVA: 0x001E5371 File Offset: 0x001E3571
		public void ManualEnterLocation(HideoutPlayerOwner player)
		{
			this.HideoutPlayerOwner_0 = player;
			AreaData data = base.Data;
			if (data != null && data.CurrentLevel <= 0)
			{
				return;
			}
			this.HideoutPlayerOwner_0.EnterShootingRange();
		}

		// Token: 0x0600A487 RID: 42119 RVA: 0x004EE984 File Offset: 0x004ECB84
		public override void BehaviourUpdate()
		{
			base.BehaviourUpdate();
			AreaData data = base.Data;
			if (data != null && data.CurrentLevel <= 0)
			{
				return;
			}
			if (this.HideoutPlayerOwner_0 == null)
			{
				return;
			}
			if (!this.HideoutPlayerOwner_0.InShootingRange)
			{
				this.HideoutPlayerOwner_0 = null;
				return;
			}
			this.HideoutPlayerOwner_0.DecidePatrolStatus(false);
		}

		// Token: 0x0600A488 RID: 42120 RVA: 0x004EE9E4 File Offset: 0x004ECBE4
		public override void OnExitLocation()
		{
			base.OnExitLocation();
			if (this.HideoutPlayerOwner_0 == null)
			{
				return;
			}
			if (!this.HideoutPlayerOwner_0.InShootingRange)
			{
				this.HideoutPlayerOwner_0 = null;
				return;
			}
			this.HideoutPlayerOwner_0.ExitShootingRange().HandleExceptions();
			this.HideoutPlayerOwner_0 = null;
		}

		// Token: 0x0400852A RID: 34090
		[NonSerialized]
		public HideoutPlayerOwner HideoutPlayerOwner_0;
	}
}
