using System;

namespace EFT.Interactive
{
	// Token: 0x02001CBA RID: 7354
	public interface IExfiltrationRequirement
	{
		// Token: 0x0600E0C3 RID: 57539
		bool Met(Player player, ExfiltrationPoint point);

		// Token: 0x0600E0C4 RID: 57540
		void Enter(Player player, ExfiltrationPoint point);

		// Token: 0x0600E0C5 RID: 57541
		void Exit(Player player, ExfiltrationPoint point);

		// Token: 0x0600E0C6 RID: 57542
		void Start(ExfiltrationPoint point);

		// Token: 0x0600E0C7 RID: 57543
		void OnDestroy();
	}
}
