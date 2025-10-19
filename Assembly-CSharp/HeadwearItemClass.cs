using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019A3 RID: 6563
public class HeadwearItemClass : ArmoredEquipmentItemClass
{
	// Token: 0x0600C9A7 RID: 51623 RVA: 0x0055509C File Offset: 0x0055329C
	public HeadwearItemClass(string id, HeadwearTemplateClass template) : base(id, template)
	{
		this.Components.Add(new HelmetComponent(this));
		if (template.armorClass <= 0)
		{
			if (!this.Slots.Any(new Func<Slot, bool>(HeadwearItemClass.Class2347.class2347_0.method_0)))
			{
				return;
			}
		}
		this.Components.Add(new ArmorHolderComponent(this, template));
	}

	// Token: 0x1700211D RID: 8477
	// (get) Token: 0x0600C9A8 RID: 51624 RVA: 0x001FD237 File Offset: 0x001FB437
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_13().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_51:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_7D;
					IL_49:
					goto IL_51;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_7D:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_49;
			}
			enumerator = null;
			yield return EItemInfoButton.Modding;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600C9A9 RID: 51625 RVA: 0x001FD247 File Offset: 0x001FB447
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_13()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x02003132 RID: 12594
	[CompilerGenerated]
	[Serializable]
	public class Class2347
	{
		// Token: 0x06013F41 RID: 81729 RVA: 0x00250CA6 File Offset: 0x0024EEA6
		public bool method_0(Slot slot)
		{
			return slot is GClass3125;
		}

		// Token: 0x04010A4D RID: 68173
		public static readonly HeadwearItemClass.Class2347 class2347_0 = new HeadwearItemClass.Class2347();

		// Token: 0x04010A4E RID: 68174
		public static Func<Slot, bool> func_0;
	}
}
