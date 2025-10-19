using System;

namespace EFT.Interactive
{
	// Token: 0x02001CD5 RID: 7381
	public class InteractionResult
	{
		// Token: 0x0600E1BD RID: 57789 RVA: 0x0020E28A File Offset: 0x0020C48A
		public InteractionResult(EInteractionType interactionType)
		{
			this.InteractionType = interactionType;
		}

		// Token: 0x0400AA5E RID: 43614
		public readonly EInteractionType InteractionType;
	}
}
