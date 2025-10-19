using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001A06 RID: 6662
public class SearchableItemItemClass : CompoundItem, GInterface171
{
	// Token: 0x1700221B RID: 8731
	// (get) Token: 0x0600CB98 RID: 52120 RVA: 0x001FE592 File Offset: 0x001FC792
	public string SearchSound
	{
		get
		{
			return this.SearchableItemTemplateClass.SearchSound;
		}
	}

	// Token: 0x1700221C RID: 8732
	// (get) Token: 0x0600CB99 RID: 52121 RVA: 0x001FE59F File Offset: 0x001FC79F
	public override bool IsContainer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600CB9A RID: 52122 RVA: 0x0055A0B8 File Offset: 0x005582B8
	public SearchableItemItemClass(string id, SearchableItemTemplateClass template) : base(id, template)
	{
		this.SearchableItemTemplateClass = template;
		StashGridClass[] grids = Array.ConvertAll<StashGridClass, GClass3117>(template.Grids, new Converter<StashGridClass, GClass3117>(this.method_10));
		this.Grids = grids;
		if (template.BlocksArmorVest)
		{
			this.Components.Add(new SlotBlockerComponent(this, template));
		}
	}

	// Token: 0x0600CB9B RID: 52123 RVA: 0x0055A110 File Offset: 0x00558310
	public GClass1802 GetSearchableInfo()
	{
		XYCellSizeStruct xycellSizeStruct = this.CalculateCellSize();
		return new GClass1802(base.Id, xycellSizeStruct.X, xycellSizeStruct.Y, this.TotalWeight, this.method_9());
	}

	// Token: 0x0600CB9C RID: 52124 RVA: 0x0055A14C File Offset: 0x0055834C
	public int method_9()
	{
		int num = 7703;
		foreach (GInterface215 ginterface in this.Containers.OfType<GInterface215>())
		{
			num = num * 23 + ginterface.GetHashSum();
		}
		return num;
	}

	// Token: 0x0600CB9D RID: 52125 RVA: 0x0055A1AC File Offset: 0x005583AC
	public override int GetContainersHashSum()
	{
		int num = 6389;
		foreach (EFT.InventoryLogic.IContainer container in this.Containers.Where(new Func<EFT.InventoryLogic.IContainer, bool>(SearchableItemItemClass.Class2378.class2378_0.method_0)))
		{
			num = num * 23 + container.GetHashSum();
		}
		GClass1802 gclass1802_ = this.Gclass1802_0;
		int num2 = (gclass1802_ != null) ? gclass1802_.Hash : this.method_9();
		num = num * 23 + num2;
		return num;
	}

	// Token: 0x1700221D RID: 8733
	// (get) Token: 0x0600CB9E RID: 52126 RVA: 0x001FE5A2 File Offset: 0x001FC7A2
	public override int Width
	{
		get
		{
			GClass1802 gclass1802_ = this.Gclass1802_0;
			if (gclass1802_ == null)
			{
				return base.Width;
			}
			return gclass1802_.Width;
		}
	}

	// Token: 0x1700221E RID: 8734
	// (get) Token: 0x0600CB9F RID: 52127 RVA: 0x001FE5BA File Offset: 0x001FC7BA
	public override int Height
	{
		get
		{
			GClass1802 gclass1802_ = this.Gclass1802_0;
			if (gclass1802_ == null)
			{
				return base.Height;
			}
			return gclass1802_.Height;
		}
	}

	// Token: 0x1700221F RID: 8735
	// (get) Token: 0x0600CBA0 RID: 52128 RVA: 0x001FE5D2 File Offset: 0x001FC7D2
	public override float TotalWeight
	{
		get
		{
			GClass1802 gclass1802_ = this.Gclass1802_0;
			if (gclass1802_ == null)
			{
				return base.TotalWeight;
			}
			return gclass1802_.TotalWeight;
		}
	}

	// Token: 0x17002220 RID: 8736
	// (get) Token: 0x0600CBA1 RID: 52129 RVA: 0x001FE5EA File Offset: 0x001FC7EA
	public bool IsSearched
	{
		get
		{
			return this.Gclass1802_0 == null;
		}
	}

	// Token: 0x17002221 RID: 8737
	// (get) Token: 0x0600CBA2 RID: 52130 RVA: 0x001FE5F8 File Offset: 0x001FC7F8
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_11().GetEnumerator();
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
			yield return EItemInfoButton.Open;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600CBA3 RID: 52131 RVA: 0x001FE608 File Offset: 0x001FC808
	public void SetItemInfo(GClass1802 itemInfo)
	{
		this.Gclass1802_0 = itemInfo;
		base.RaiseRefreshEvent(false, false);
	}

	// Token: 0x0600CBA4 RID: 52132 RVA: 0x001FE619 File Offset: 0x001FC819
	[CompilerGenerated]
	public GClass3117 method_10(StashGridClass x)
	{
		return new GClass3117(x, this);
	}

	// Token: 0x0600CBA5 RID: 52133 RVA: 0x001FE622 File Offset: 0x001FC822
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_11()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x04009EE2 RID: 40674
	[NonSerialized]
	public SearchableItemTemplateClass SearchableItemTemplateClass;

	// Token: 0x04009EE3 RID: 40675
	[NonSerialized]
	public GClass1802 Gclass1802_0;

	// Token: 0x02003155 RID: 12629
	[CompilerGenerated]
	[Serializable]
	public class Class2378
	{
		// Token: 0x06014085 RID: 82053 RVA: 0x00251ADA File Offset: 0x0024FCDA
		public bool method_0(EFT.InventoryLogic.IContainer container)
		{
			return !(container is GInterface215);
		}

		// Token: 0x04010AD9 RID: 68313
		public static readonly SearchableItemItemClass.Class2378 class2378_0 = new SearchableItemItemClass.Class2378();

		// Token: 0x04010ADA RID: 68314
		public static Func<EFT.InventoryLogic.IContainer, bool> func_0;
	}
}
