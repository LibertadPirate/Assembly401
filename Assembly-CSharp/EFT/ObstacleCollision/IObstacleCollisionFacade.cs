using System;

namespace EFT.ObstacleCollision
{
	// Token: 0x020016C3 RID: 5827
	public interface IObstacleCollisionFacade
	{
		// Token: 0x0600B750 RID: 46928
		bool CanMove();

		// Token: 0x0600B751 RID: 46929
		void RecalculateCollision(float velocityThreshold);

		// Token: 0x0600B752 RID: 46930
		void Tick();

		// Token: 0x0600B753 RID: 46931
		void Reset();

		// Token: 0x0600B754 RID: 46932
		void Dispose();
	}
}
