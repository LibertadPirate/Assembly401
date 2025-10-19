using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019B3 RID: 6579
public class KnifeItemClass : Item
{
	// Token: 0x0600CA47 RID: 51783 RVA: 0x005584DC File Offset: 0x005566DC
	public KnifeItemClass(string id, KnifeTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.Repairable = new RepairableComponent(this, template));
		this.Components.Add(this.KnifeComponent = new KnifeComponent(this, template));
		if (!string.IsNullOrEmpty(template.StimulatorBuffs))
		{
			this.Components.Add(this.SideEffect = new SideEffectComponent(this, template));
		}
	}

	// Token: 0x17002180 RID: 8576
	// (get) Token: 0x0600CA48 RID: 51784 RVA: 0x001FD86B File Offset: 0x001FBA6B
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_5().GetEnumerator();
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

	// Token: 0x0600CA49 RID: 51785 RVA: 0x001FD87B File Offset: 0x001FBA7B
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_5()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x04009E48 RID: 40520
	[GAttribute26]
	public readonly SideEffectComponent SideEffect;

	// Token: 0x04009E49 RID: 40521
	[GAttribute26]
	public readonly RepairableComponent Repairable;

	// Token: 0x04009E4A RID: 40522
	[GAttribute26]
	public readonly KnifeComponent KnifeComponent;
}
