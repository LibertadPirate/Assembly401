using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001987 RID: 6535
public class EquipmentItemClass : CompoundItem
{
	// Token: 0x0600C974 RID: 51572 RVA: 0x001FCFE9 File Offset: 0x001FB1E9
	public EquipmentItemClass(string id, EquipmentTemplateClass template) : base(id, template)
	{
		if (template.BlocksEarpiece || template.BlocksEyewear || template.BlocksFaceCover || template.BlocksHeadwear)
		{
			this.Components.Add(new SlotBlockerComponent(this, template));
		}
	}

	// Token: 0x1700210C RID: 8460
	// (get) Token: 0x0600C975 RID: 51573 RVA: 0x001FD025 File Offset: 0x001FB225
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_9().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_55:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_81;
					IL_4D:
					goto IL_55;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_81:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_4D;
			}
			enumerator = null;
			yield return EItemInfoButton.Equip;
			yield return EItemInfoButton.Unequip;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600C976 RID: 51574 RVA: 0x001FD035 File Offset: 0x001FB235
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_9()
	{
		return base.ItemInteractionButtons;
	}
}
