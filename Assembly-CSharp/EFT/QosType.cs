using System;

namespace EFT
{
	// Token: 0x02000F50 RID: 3920
	public enum QosType
	{
		// Token: 0x04006720 RID: 26400
		Unreliable,
		// Token: 0x04006721 RID: 26401
		UnreliableFragmented,
		// Token: 0x04006722 RID: 26402
		UnreliableSequenced,
		// Token: 0x04006723 RID: 26403
		Reliable,
		// Token: 0x04006724 RID: 26404
		ReliableFragmented,
		// Token: 0x04006725 RID: 26405
		ReliableSequenced,
		// Token: 0x04006726 RID: 26406
		StateUpdate,
		// Token: 0x04006727 RID: 26407
		ReliableStateUpdate,
		// Token: 0x04006728 RID: 26408
		AllCostDelivery,
		// Token: 0x04006729 RID: 26409
		UnreliableFragmentedSequenced,
		// Token: 0x0400672A RID: 26410
		ReliableFragmentedSequenced
	}
}
