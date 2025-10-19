using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001A10 RID: 6672
public class SimpleContainerItemClass : CompoundItem
{
	// Token: 0x1700222D RID: 8749
	// (get) Token: 0x0600CBBB RID: 52155 RVA: 0x001FE6D9 File Offset: 0x001FC8D9
	public override bool IsContainer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600CBBC RID: 52156 RVA: 0x0055A3D8 File Offset: 0x005585D8
	public SimpleContainerItemClass(string id, SimpleContainerTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.Tag = new TagComponent(this));
	}

	// Token: 0x1700222E RID: 8750
	// (get) Token: 0x0600CBBD RID: 52157 RVA: 0x001FE6DC File Offset: 0x001FC8DC
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_9().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_59:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_86;
					IL_51:
					goto IL_59;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_86:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_51;
			}
			enumerator = null;
			yield return EItemInfoButton.Open;
			yield return EItemInfoButton.Tag;
			if (!string.IsNullOrEmpty(this.Tag.Name))
			{
				yield return EItemInfoButton.ResetTag;
			}
			yield break;
			yield break;
		}
	}

	// Token: 0x0600CBBE RID: 52158 RVA: 0x001FE6EC File Offset: 0x001FC8EC
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_9()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x04009EF0 RID: 40688
	[GAttribute26]
	public readonly TagComponent Tag;
}
