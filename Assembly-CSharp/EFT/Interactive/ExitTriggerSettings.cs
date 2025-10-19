using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CA9 RID: 7337
	[Serializable]
	public class ExitTriggerSettings
	{
		// Token: 0x0600E05B RID: 57435 RVA: 0x00596900 File Offset: 0x00594B00
		public void Load(LocationExitClass settings, ExfiltrationPoint point)
		{
			this.Id = settings.Id;
			this.MinTime = settings.MinTime;
			this.MaxTime = settings.MaxTime;
			this.StartTime = UnityEngine.Random.Range((int)this.MinTime, (int)this.MaxTime);
			this.PlayersCount = settings.PlayersCount;
			this.ExfiltrationTime = settings.ExfiltrationTime;
			this.ExfiltrationType = settings.ExfiltrationType;
			this.Chance = settings.Chance;
			this.EventAvailable = settings.EventAvailable;
		}

		// Token: 0x0400A98C RID: 43404
		public string Id;

		// Token: 0x0400A98D RID: 43405
		public string Name;

		// Token: 0x0400A98E RID: 43406
		public EExfiltrationType ExfiltrationType;

		// Token: 0x0400A98F RID: 43407
		public float ExfiltrationTime;

		// Token: 0x0400A990 RID: 43408
		public int PlayersCount;

		// Token: 0x0400A991 RID: 43409
		[Header("Presence settings")]
		public float Chance;

		// Token: 0x0400A992 RID: 43410
		public float MinTime;

		// Token: 0x0400A993 RID: 43411
		public float MaxTime;

		// Token: 0x0400A994 RID: 43412
		public int StartTime;

		// Token: 0x0400A995 RID: 43413
		public string EntryPoints;

		// Token: 0x0400A996 RID: 43414
		public bool EventAvailable;
	}
}
