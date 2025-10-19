using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT.InventoryLogic;

// Token: 0x02001A2E RID: 6702
public class VestItemClass : SearchableItemItemClass
{
	// Token: 0x0600CC30 RID: 52272 RVA: 0x0055A8A0 File Offset: 0x00558AA0
	public VestItemClass(string id, VestTemplateClass template) : base(id, template)
	{
		if (!string.IsNullOrEmpty(template.RigLayoutName))
		{
			this.Components.Add(new GridLayoutComponent(this, template));
		}
		bool flag = template.Slots.Any(new Func<Slot, bool>(VestItemClass.Class2388.class2388_0.method_0));
		if (template.speedPenaltyPercent != 0f || template.mousePenalty != 0f || template.weaponErgonomicPenalty != 0f || flag)
		{
			this.Components.Add(new EquipmentPenaltyComponent(this, template, flag));
		}
		if (template.MaxDurability > 0 && template.armorClass > 0)
		{
			this.Components.Add(this.Repairable = new RepairableComponent(this, template));
			this.Components.Add(this.Buff = new BuffComponent(this));
			this.Components.Add(new ArmorComponent(this, template, this.Repairable, this.Buff));
		}
		if (template.armorClass <= 0)
		{
			if (!this.Slots.Any(new Func<Slot, bool>(VestItemClass.Class2388.class2388_0.method_1)))
			{
				return;
			}
		}
		this.Components.Add(new ArmorHolderComponent(this, template));
	}

	// Token: 0x17002275 RID: 8821
	// (get) Token: 0x0600CC31 RID: 52273 RVA: 0x001FEBA1 File Offset: 0x001FCDA1
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_13().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_59:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_85;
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
				IL_85:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_51;
			}
			enumerator = null;
			yield return EItemInfoButton.Equip;
			yield return EItemInfoButton.Unequip;
			yield return EItemInfoButton.Modding;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600CC32 RID: 52274 RVA: 0x001FEBB1 File Offset: 0x001FCDB1
	[OnDeserializing]
	public void method_12(StreamingContext context)
	{
		this.Buff.DisableComponent();
	}

	// Token: 0x0600CC33 RID: 52275 RVA: 0x001FEBBE File Offset: 0x001FCDBE
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_13()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x04009F39 RID: 40761
	[GAttribute26]
	public readonly RepairableComponent Repairable;

	// Token: 0x04009F3A RID: 40762
	[GAttribute26]
	public BuffComponent Buff;

	// Token: 0x0200315F RID: 12639
	[CompilerGenerated]
	[Serializable]
	public class Class2388
	{
		// Token: 0x060140BE RID: 82110 RVA: 0x00251CD3 File Offset: 0x0024FED3
		public bool method_0(Slot slot)
		{
			return slot is GClass3125;
		}

		// Token: 0x060140BF RID: 82111 RVA: 0x00251CDE File Offset: 0x0024FEDE
		public bool method_1(Slot slot)
		{
			return slot is GClass3125;
		}

		// Token: 0x04010AFD RID: 68349
		public static readonly VestItemClass.Class2388 class2388_0 = new VestItemClass.Class2388();

		// Token: 0x04010AFE RID: 68350
		public static Func<Slot, bool> func_0;

		// Token: 0x04010AFF RID: 68351
		public static Func<Slot, bool> func_1;
	}
}
