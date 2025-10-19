using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019B9 RID: 6585
public class LockableContainerItemClass : CompoundItem
{
	// Token: 0x1700219E RID: 8606
	// (get) Token: 0x0600CA7C RID: 51836 RVA: 0x001FDB17 File Offset: 0x001FBD17
	public override bool IsContainer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600CA7D RID: 51837 RVA: 0x005588F4 File Offset: 0x00556AF4
	public LockableContainerItemClass(string id, LockableContainerTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.Lockable = new LockableComponent(this, template));
		this.Components.Add(this.Tag = new TagComponent(this));
	}

	// Token: 0x0600CA7E RID: 51838 RVA: 0x001FDB1A File Offset: 0x001FBD1A
	public override GStruct153 Apply(TraderControllerClass itemController, Item item, int count, bool simulate)
	{
		return this.Lockable.Apply(item, itemController, this.Grids, simulate);
	}

	// Token: 0x1700219F RID: 8607
	// (get) Token: 0x0600CA7F RID: 51839 RVA: 0x001FDB31 File Offset: 0x001FBD31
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

	// Token: 0x0600CA80 RID: 51840 RVA: 0x001FDB41 File Offset: 0x001FBD41
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_9()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x04009E61 RID: 40545
	[GAttribute26]
	public readonly LockableComponent Lockable;

	// Token: 0x04009E62 RID: 40546
	[GAttribute26]
	public readonly TagComponent Tag;
}
