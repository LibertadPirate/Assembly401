using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A6A RID: 6762
	public interface IAmmoContainer
	{
		// Token: 0x1700230F RID: 8975
		// (get) Token: 0x0600CE26 RID: 52774
		StackSlot Cartridges { get; }

		// Token: 0x17002310 RID: 8976
		// (get) Token: 0x0600CE27 RID: 52775
		int Count { get; }

		// Token: 0x17002311 RID: 8977
		// (get) Token: 0x0600CE28 RID: 52776
		IEnumerable<IContainer> Containers { get; }

		// Token: 0x0600CE29 RID: 52777
		[CanBeNull]
		IContainer GetContainer(string containerId);

		// Token: 0x0600CE2A RID: 52778
		AmmoItemClass GetBulletAtPosition(int index);
	}
}
