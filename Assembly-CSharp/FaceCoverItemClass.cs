using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001989 RID: 6537
public class FaceCoverItemClass : ArmoredEquipmentItemClass
{
	// Token: 0x0600C978 RID: 51576 RVA: 0x00554E8C File Offset: 0x0055308C
	public FaceCoverItemClass(string id, FaceCoverTemplateClass template) : base(id, template)
	{
		if (template.armorClass <= 0)
		{
			if (!this.Slots.Any(new Func<Slot, bool>(FaceCoverItemClass.Class2345.class2345_0.method_0)))
			{
				return;
			}
		}
		this.Components.Add(new ArmorHolderComponent(this, template));
	}

	// Token: 0x02003130 RID: 12592
	[CompilerGenerated]
	[Serializable]
	public class Class2345
	{
		// Token: 0x06013F35 RID: 81717 RVA: 0x00250C2D File Offset: 0x0024EE2D
		public bool method_0(Slot slot)
		{
			return slot is GClass3125;
		}

		// Token: 0x04010A46 RID: 68166
		public static readonly FaceCoverItemClass.Class2345 class2345_0 = new FaceCoverItemClass.Class2345();

		// Token: 0x04010A47 RID: 68167
		public static Func<Slot, bool> func_0;
	}
}
