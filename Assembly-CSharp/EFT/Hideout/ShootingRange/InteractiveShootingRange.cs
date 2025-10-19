using System;
using System.Collections.Generic;
using EFT.Interactive;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001483 RID: 5251
	public abstract class InteractiveShootingRange : InteractableObject
	{
		// Token: 0x0600A836 RID: 43062 RVA: 0x001E7E54 File Offset: 0x001E6054
		public virtual void Enable()
		{
			this._enabled = true;
		}

		// Token: 0x0600A837 RID: 43063 RVA: 0x001E7E5D File Offset: 0x001E605D
		public virtual void Disable()
		{
			this._enabled = false;
		}

		// Token: 0x0600A838 RID: 43064 RVA: 0x001E7E66 File Offset: 0x001E6066
		public virtual ActionsReturnClass InteractionStates(HideoutPlayerOwner owner)
		{
			return new ActionsReturnClass
			{
				Actions = new List<ActionsTypesClass>()
			};
		}

		// Token: 0x0600A839 RID: 43065 RVA: 0x001E7E78 File Offset: 0x001E6078
		public InteractiveShootingRange()
		{
		}

		// Token: 0x04008822 RID: 34850
		protected bool _enabled;
	}
}
