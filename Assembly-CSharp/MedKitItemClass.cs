using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019CB RID: 6603
public class MedKitItemClass : MedsItemClass
{
	// Token: 0x0600CACB RID: 51915 RVA: 0x001FDE2E File Offset: 0x001FC02E
	public MedKitItemClass(string id, MedKitTemplateClass template) : base(id, template)
	{
	}

	// Token: 0x170021B9 RID: 8633
	// (get) Token: 0x0600CACC RID: 51916 RVA: 0x001FDE38 File Offset: 0x001FC038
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
					goto IL_82;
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
				IL_82:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_4D;
			}
			enumerator = null;
			yield return EItemInfoButton.Use;
			yield return EItemInfoButton.HealAll;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600CACD RID: 51917 RVA: 0x001FDE48 File Offset: 0x001FC048
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_5()
	{
		return base.ItemInteractionButtons;
	}
}
