using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019BE RID: 6590
public class MagazineTemplateClass : GearModTemplateClass
{
	// Token: 0x170021A1 RID: 8609
	// (get) Token: 0x0600CA86 RID: 51846 RVA: 0x001FDB70 File Offset: 0x001FBD70
	// (set) Token: 0x0600CA87 RID: 51847 RVA: 0x001FDB77 File Offset: 0x001FBD77
	public static float MaxMalfunctionChance { get; set; }

	// Token: 0x170021A2 RID: 8610
	// (get) Token: 0x0600CA88 RID: 51848 RVA: 0x00558940 File Offset: 0x00556B40
	public List<MagazineTemplateClass.GStruct421> VisibleAmmoRanges
	{
		get
		{
			if (this.List_0 == null)
			{
				this.List_0 = MagazineTemplateClass.smethod_0(this.VisibleAmmoRangesString, new List<MagazineTemplateClass.GStruct421>(new MagazineTemplateClass.GStruct421[]
				{
					new MagazineTemplateClass.GStruct421
					{
						Start = 1,
						End = 2
					}
				}));
			}
			return this.List_0;
		}
	}

	// Token: 0x0600CA89 RID: 51849 RVA: 0x001FDB7F File Offset: 0x001FBD7F
	public override void OnInit()
	{
		MagazineTemplateClass.MaxMalfunctionChance = Math.Max(this.MalfunctionChance, MagazineTemplateClass.MaxMalfunctionChance);
	}

	// Token: 0x0600CA8A RID: 51850 RVA: 0x00558998 File Offset: 0x00556B98
	public static List<MagazineTemplateClass.GStruct421> smethod_0(string visibleAmmoRangesString, List<MagazineTemplateClass.GStruct421> defaultVisibleRanges)
	{
		if (!string.IsNullOrEmpty(visibleAmmoRangesString) && !string.IsNullOrWhiteSpace(visibleAmmoRangesString))
		{
			string[] array = visibleAmmoRangesString.Trim().Split(';', StringSplitOptions.None);
			List<MagazineTemplateClass.GStruct421> result;
			try
			{
				List<MagazineTemplateClass.GStruct421> list = new List<MagazineTemplateClass.GStruct421>();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Split('-', StringSplitOptions.None);
					list.Add(new MagazineTemplateClass.GStruct421
					{
						Start = int.Parse(array3[0]),
						End = int.Parse(array3[1])
					});
				}
				result = list;
			}
			catch (Exception)
			{
				result = defaultVisibleRanges;
			}
			return result;
		}
		return defaultVisibleRanges;
	}

	// Token: 0x04009E63 RID: 40547
	[CompilerGenerated]
	[NonSerialized]
	public static float Float_0;

	// Token: 0x04009E64 RID: 40548
	public int magAnimationIndex;

	// Token: 0x04009E65 RID: 40549
	public StackSlot[] Cartridges;

	// Token: 0x04009E66 RID: 40550
	public float LoadUnloadModifier;

	// Token: 0x04009E67 RID: 40551
	public float CheckTimeModifier;

	// Token: 0x04009E68 RID: 40552
	public int CheckOverride;

	// Token: 0x04009E69 RID: 40553
	public Weapon.EReloadMode ReloadMagType;

	// Token: 0x04009E6A RID: 40554
	public string VisibleAmmoRangesString;

	// Token: 0x04009E6B RID: 40555
	public float MalfunctionChance;

	// Token: 0x04009E6C RID: 40556
	public bool MagazineWithBelt;

	// Token: 0x04009E6D RID: 40557
	public int BeltMagazineRefreshCount;

	// Token: 0x04009E6E RID: 40558
	public bool IsMagazineForStationaryWeapon;

	// Token: 0x04009E6F RID: 40559
	[NonSerialized]
	public List<MagazineTemplateClass.GStruct421> List_0;

	// Token: 0x02003146 RID: 12614
	public struct GStruct421
	{
		// Token: 0x0601402A RID: 81962 RVA: 0x002517C9 File Offset: 0x0024F9C9
		public bool Contains(int stackableItemStackObjectsCount)
		{
			return this.Start <= stackableItemStackObjectsCount && stackableItemStackObjectsCount <= this.End;
		}

		// Token: 0x04010A9C RID: 68252
		public int Start;

		// Token: 0x04010A9D RID: 68253
		public int End;
	}
}
