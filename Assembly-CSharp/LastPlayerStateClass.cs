using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x0200117A RID: 4474
public class LastPlayerStateClass
{
	// Token: 0x06008D8C RID: 36236 RVA: 0x001D6E68 File Offset: 0x001D5068
	public LastPlayerStateClass(GClass1410 info, GClass2197 customization, InventoryEquipment equipment)
	{
		this.Info = info;
		this.Customization = customization;
		this.Equipment = equipment;
	}

	// Token: 0x06008D8D RID: 36237 RVA: 0x004A2CA0 File Offset: 0x004A0EA0
	public LastPlayerStateClass(GClass2214 descriptor)
	{
		this.Info = descriptor.Info;
		GClass2211 equipment = descriptor.Equipment;
		this.Equipment = ((equipment != null) ? equipment.ToEquipment() : null);
		if (descriptor.Customization != null)
		{
			this.Customization = new GClass2197(descriptor.Customization);
		}
	}

	// Token: 0x06008D8E RID: 36238 RVA: 0x001D6E85 File Offset: 0x001D5085
	public bool IsEmpty()
	{
		return this.Customization == null || this.Equipment == null;
	}

	// Token: 0x040074C0 RID: 29888
	public readonly GClass1410 Info;

	// Token: 0x040074C1 RID: 29889
	[CanBeNull]
	public readonly GClass2197 Customization;

	// Token: 0x040074C2 RID: 29890
	[CanBeNull]
	public readonly InventoryEquipment Equipment;
}
