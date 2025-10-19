using System;

namespace EFT.Vaulting
{
	// Token: 0x020015EC RID: 5612
	public interface IBaseMoveSettings
	{
		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x0600B1DA RID: 45530
		bool IsActive { get; }

		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x0600B1DB RID: 45531
		float MaxWithoutHandHeight { get; }

		// Token: 0x17001B8A RID: 7050
		// (get) Token: 0x0600B1DC RID: 45532
		IMoveRestrictions MoveRestrictions { get; }

		// Token: 0x17001B8B RID: 7051
		// (get) Token: 0x0600B1DD RID: 45533
		IAutoMoveRestrictions AutoMoveRestrictions { get; }
	}
}
