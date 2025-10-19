using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001A12 RID: 6674
public class RandomLootContainerItemClass : CompoundItem
{
	// Token: 0x1700222F RID: 8751
	// (get) Token: 0x0600CBC0 RID: 52160 RVA: 0x001FE6FC File Offset: 0x001FC8FC
	public override float TotalWeight
	{
		get
		{
			return this.Weight * (float)this.StackObjectsCount;
		}
	}

	// Token: 0x0600CBC1 RID: 52161 RVA: 0x0055A408 File Offset: 0x00558608
	public RandomLootContainerItemClass(string id, RandomLootContainerTemplateClass template) : base(id, template)
	{
		for (int i = this.Attributes.Count - 1; i >= 0; i--)
		{
			if (object.Equals(this.Attributes[i].Id, EItemAttributeId.ContainerSize))
			{
				this.Attributes.RemoveAt(i);
			}
		}
		List<ItemAttributeClass> attributes = this.Attributes;
		ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.DestroyedAfterUnpacking);
		itemAttributeClass.Name = EItemAttributeId.DestroyedAfterUnpacking.GetName();
		itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(RandomLootContainerItemClass.Class2383.class2383_0.method_0);
		attributes.Add(itemAttributeClass);
	}

	// Token: 0x17002230 RID: 8752
	// (get) Token: 0x0600CBC2 RID: 52162 RVA: 0x001FE70C File Offset: 0x001FC90C
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_9().GetEnumerator();
			for (;;)
			{
				EItemInfoButton eitemInfoButton;
				try
				{
					IL_6C:
					while (enumerator.MoveNext())
					{
						eitemInfoButton = enumerator.Current;
						if (eitemInfoButton - EItemInfoButton.Equip > 1 && eitemInfoButton != EItemInfoButton.Open)
						{
							goto IL_99;
						}
					}
					break;
					IL_49:
					goto IL_6C;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_99:
				yield return eitemInfoButton;
				goto IL_49;
			}
			enumerator = null;
			yield return EItemInfoButton.Unpack;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600CBC3 RID: 52163 RVA: 0x001FE71C File Offset: 0x001FC91C
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_9()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x0200315A RID: 12634
	[CompilerGenerated]
	[Serializable]
	public class Class2383
	{
		// Token: 0x060140A0 RID: 82080 RVA: 0x00251BDE File Offset: 0x0024FDDE
		public EItemAttributeDisplayType method_0()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010AE9 RID: 68329
		public static readonly RandomLootContainerItemClass.Class2383 class2383_0 = new RandomLootContainerItemClass.Class2383();

		// Token: 0x04010AEA RID: 68330
		public static Func<EItemAttributeDisplayType> func_0;
	}
}
