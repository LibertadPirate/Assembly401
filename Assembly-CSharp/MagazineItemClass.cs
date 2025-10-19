using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020019BF RID: 6591
public class MagazineItemClass : GearModItemClass, IAmmoContainer
{
	// Token: 0x170021A3 RID: 8611
	// (get) Token: 0x0600CA8C RID: 51852 RVA: 0x001FDB9E File Offset: 0x001FBD9E
	public virtual int MaxCount
	{
		get
		{
			return this.Cartridges.MaxCount;
		}
	}

	// Token: 0x170021A4 RID: 8612
	// (get) Token: 0x0600CA8D RID: 51853 RVA: 0x001FDBAB File Offset: 0x001FBDAB
	public int magAnimationIndex
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().magAnimationIndex;
		}
	}

	// Token: 0x170021A5 RID: 8613
	// (get) Token: 0x0600CA8E RID: 51854 RVA: 0x001FDBB8 File Offset: 0x001FBDB8
	public float LoadUnloadModifier
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().LoadUnloadModifier;
		}
	}

	// Token: 0x170021A6 RID: 8614
	// (get) Token: 0x0600CA8F RID: 51855 RVA: 0x001FDBC5 File Offset: 0x001FBDC5
	public float CheckTimeModifier
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().CheckTimeModifier;
		}
	}

	// Token: 0x170021A7 RID: 8615
	// (get) Token: 0x0600CA90 RID: 51856 RVA: 0x001FDBD2 File Offset: 0x001FBDD2
	public List<MagazineTemplateClass.GStruct421> VisibleAmmoRanges
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().VisibleAmmoRanges;
		}
	}

	// Token: 0x170021A8 RID: 8616
	// (get) Token: 0x0600CA91 RID: 51857 RVA: 0x001FDBDF File Offset: 0x001FBDDF
	public Weapon.EReloadMode ReloadMagType
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().ReloadMagType;
		}
	}

	// Token: 0x170021A9 RID: 8617
	// (get) Token: 0x0600CA92 RID: 51858 RVA: 0x001FDBEC File Offset: 0x001FBDEC
	public float MalfunctionChance
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().MalfunctionChance;
		}
	}

	// Token: 0x170021AA RID: 8618
	// (get) Token: 0x0600CA93 RID: 51859 RVA: 0x001FDBF9 File Offset: 0x001FBDF9
	public bool IsMagazineWithBelt
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().MagazineWithBelt;
		}
	}

	// Token: 0x170021AB RID: 8619
	// (get) Token: 0x0600CA94 RID: 51860 RVA: 0x001FDC06 File Offset: 0x001FBE06
	public int BeltMagazineRefreshCount
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().BeltMagazineRefreshCount;
		}
	}

	// Token: 0x170021AC RID: 8620
	// (get) Token: 0x0600CA95 RID: 51861 RVA: 0x001FDC13 File Offset: 0x001FBE13
	public bool IsMagazineForStationaryWeapon
	{
		get
		{
			return base.GetTemplate<MagazineTemplateClass>().IsMagazineForStationaryWeapon;
		}
	}

	// Token: 0x170021AD RID: 8621
	// (get) Token: 0x0600CA96 RID: 51862 RVA: 0x001FDC20 File Offset: 0x001FBE20
	public int CheckOverride
	{
		get
		{
			return Mathf.Clamp(base.GetTemplate<MagazineTemplateClass>().CheckOverride, 0, 2);
		}
	}

	// Token: 0x0600CA97 RID: 51863 RVA: 0x00558A38 File Offset: 0x00556C38
	public MagazineItemClass(string id, MagazineTemplateClass template) : base(id, template)
	{
		this.Cartridges = new StackSlot(template.Cartridges[0], this);
		this.method_28();
		this.Components.Add(this.Tag = new TagComponent(this));
	}

	// Token: 0x0600CA98 RID: 51864 RVA: 0x00558AB0 File Offset: 0x00556CB0
	public void method_28()
	{
		List<ItemAttributeClass> attributes = this.Attributes;
		GClass3378 gclass = new GClass3378(EItemAttributeId.MaxCount);
		gclass.Name = EItemAttributeId.MaxCount.GetName();
		gclass.Base = new Func<float>(this.method_31);
		gclass.StringValue = new Func<string>(this.method_32);
		gclass.DisplayType = new Func<EItemAttributeDisplayType>(MagazineItemClass.Class2367.class2367_0.method_0);
		attributes.Add(gclass);
		if (this.LoadUnloadModifier != 0f)
		{
			List<ItemAttributeClass> attributes2 = this.Attributes;
			GClass3378 gclass2 = new GClass3378(EItemAttributeId.LoadUnloadSpeed);
			gclass2.Name = EItemAttributeId.LoadUnloadSpeed.GetName();
			gclass2.Base = new Func<float>(this.method_33);
			gclass2.StringValue = new Func<string>(this.method_34);
			gclass2.DisplayType = new Func<EItemAttributeDisplayType>(MagazineItemClass.Class2367.class2367_0.method_1);
			attributes2.Add(gclass2);
		}
		if (this.CheckTimeModifier != 0f)
		{
			List<ItemAttributeClass> attributes3 = this.Attributes;
			GClass3378 gclass3 = new GClass3378(EItemAttributeId.CheckTimeSpeed);
			gclass3.Name = EItemAttributeId.CheckTimeSpeed.GetName();
			gclass3.Base = new Func<float>(this.method_35);
			gclass3.StringValue = new Func<string>(this.method_36);
			gclass3.DisplayType = new Func<EItemAttributeDisplayType>(MagazineItemClass.Class2367.class2367_0.method_2);
			attributes3.Add(gclass3);
		}
		if (this.CheckOverride != 0)
		{
			List<ItemAttributeClass> attributes4 = this.Attributes;
			GClass3378 gclass4 = new GClass3378(EItemAttributeId.MinCheckLevel);
			gclass4.Name = EItemAttributeId.MinCheckLevel.GetName();
			gclass4.Base = new Func<float>(this.method_37);
			gclass4.StringValue = new Func<string>(this.method_38);
			gclass4.DisplayType = new Func<EItemAttributeDisplayType>(MagazineItemClass.Class2367.class2367_0.method_3);
			attributes4.Add(gclass4);
		}
		if (this.MalfunctionChance != 0f)
		{
			List<ItemAttributeClass> attributes5 = this.Attributes;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.MalfFeedChance);
			itemAttributeClass.Name = EItemAttributeId.MalfFeedChance.GetName();
			itemAttributeClass.Base = new Func<float>(this.method_39);
			itemAttributeClass.StringValue = new Func<string>(this.method_40);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(MagazineItemClass.Class2367.class2367_0.method_4);
			attributes5.Add(itemAttributeClass);
		}
	}

	// Token: 0x0600CA99 RID: 51865 RVA: 0x001FDC34 File Offset: 0x001FBE34
	public string method_29(float value)
	{
		if (value <= 0f)
		{
			return "<color=#54c1ff>" + value.ToString() + "%</color>";
		}
		return "<color=#870000>+" + value.ToString() + "%</color>";
	}

	// Token: 0x0600CA9A RID: 51866 RVA: 0x00558CFC File Offset: 0x00556EFC
	public string GetAmmoCountByLevel(int ammoCount, int maxAmmoCount, int skill, string color, bool @checked, bool itemInHands, string valueFormat)
	{
		string arg = "?";
		if (ammoCount <= 0)
		{
			arg = "0";
		}
		else if (!@checked)
		{
			arg = "?";
		}
		else if (ammoCount >= (itemInHands ? (maxAmmoCount - 1) : maxAmmoCount))
		{
			arg = ammoCount.ToString();
		}
		else
		{
			if (skill < 1)
			{
				arg = this.String_1[(int)(3.33f * (float)ammoCount / (float)maxAmmoCount + 0.5f)].Localized(null);
				return string.Format("<color={1}>{0}</color>", arg, color);
			}
			if (skill == 1)
			{
				if (maxAmmoCount <= 10)
				{
					arg = ammoCount.ToString();
				}
				else
				{
					if (ammoCount >= 5)
					{
						return string.Format("<color={1}>{0}</color>", "~ " + Mathf.Min((int)((float)ammoCount / 5f + 0.5f) * 5, maxAmmoCount).ToString(), color);
					}
					return string.Format("<color={1}>{0}</color>", "< 5", color);
				}
			}
			else if (skill > 1)
			{
				arg = ammoCount.ToString();
			}
		}
		return string.Format(valueFormat, arg, maxAmmoCount, color);
	}

	// Token: 0x0600CA9B RID: 51867 RVA: 0x001FDC6B File Offset: 0x001FBE6B
	[CanBeNull]
	public override MagazineItemClass GetCurrentMagazine()
	{
		return this;
	}

	// Token: 0x0600CA9C RID: 51868 RVA: 0x00558DF4 File Offset: 0x00556FF4
	public override bool Compare(Item item)
	{
		if (!base.Compare(item))
		{
			return false;
		}
		MagazineItemClass magazineItemClass = item as MagazineItemClass;
		return magazineItemClass != null && this.MaxCount == magazineItemClass.MaxCount && this.Cartridges.Count == magazineItemClass.Cartridges.Count;
	}

	// Token: 0x170021AE RID: 8622
	// (get) Token: 0x0600CA9D RID: 51869 RVA: 0x001FDC6E File Offset: 0x001FBE6E
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_41().GetEnumerator();
			List<EItemInfoButton>.Enumerator enumerator2;
			for (;;)
			{
				try
				{
					IL_55:
					if (!enumerator.MoveNext())
					{
						goto JumpOutOfTryFinally-3;
					}
					goto IL_89;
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
				goto JumpOutOfTryFinally-3;
				for (;;)
				{
					Block_3:
					try
					{
						IL_AF:
						if (!enumerator2.MoveNext())
						{
							goto JumpOutOfTryFinally-4;
						}
						goto IL_F3;
						IL_89:
						EItemInfoButton eitemInfoButton = enumerator.Current;
						yield return eitemInfoButton;
						goto IL_4D;
						IL_A7:
						goto IL_AF;
					}
					finally
					{
						((IDisposable)enumerator2).Dispose();
					}
					goto JumpOutOfTryFinally-4;
					IL_F3:
					EItemInfoButton eitemInfoButton2 = enumerator2.Current;
					yield return eitemInfoButton2;
					goto IL_A7;
				}
				JumpOutOfTryFinally-3:
				enumerator = null;
				enumerator2 = MagazineItemClass.List_0.GetEnumerator();
				goto Block_3;
			}
			JumpOutOfTryFinally-4:
			enumerator2 = default(List<EItemInfoButton>.Enumerator);
			if (!string.IsNullOrEmpty(this.Tag.Name))
			{
				yield return EItemInfoButton.ResetTag;
			}
			yield break;
			yield break;
		}
	}

	// Token: 0x0600CA9E RID: 51870 RVA: 0x00558E44 File Offset: 0x00557044
	public override int GetHashSum()
	{
		int num = base.GetHashSum();
		if (this.Cartridges != null)
		{
			foreach (Item item in this.Cartridges.Items)
			{
				num = num * 23 + item.GetHashSum();
			}
		}
		return num;
	}

	// Token: 0x170021AF RID: 8623
	// (get) Token: 0x0600CA9F RID: 51871 RVA: 0x001FDC7E File Offset: 0x001FBE7E
	public virtual int Count
	{
		get
		{
			return this.Cartridges.Count;
		}
	}

	// Token: 0x0600CAA0 RID: 51872 RVA: 0x001FDC8B File Offset: 0x001FBE8B
	public virtual Item FirstRealAmmo()
	{
		return this.Cartridges.Last;
	}

	// Token: 0x170021B0 RID: 8624
	// (get) Token: 0x0600CAA1 RID: 51873 RVA: 0x001FDC98 File Offset: 0x001FBE98
	public StackSlot Cartridges { get; }

	// Token: 0x170021B1 RID: 8625
	// (get) Token: 0x0600CAA2 RID: 51874 RVA: 0x001FDCA0 File Offset: 0x001FBEA0
	public override IEnumerable<EFT.InventoryLogic.IContainer> Containers
	{
		get
		{
			MagazineItemClass.Class2368 @class = new MagazineItemClass.Class2368(-2);
			@class.MagazineItemClass = this;
			return @class;
		}
	}

	// Token: 0x0600CAA3 RID: 51875 RVA: 0x001FDCB0 File Offset: 0x001FBEB0
	public override bool TryFindItem(string itemId, out Item item)
	{
		return base.method_5(itemId, out item) || this.Cartridges.TryFindItem(itemId, out item) || base.TryFindItem(itemId, out item);
	}

	// Token: 0x0600CAA4 RID: 51876 RVA: 0x001FDCD5 File Offset: 0x001FBED5
	public override EFT.InventoryLogic.IContainer GetContainer(string containerId)
	{
		if (this.Cartridges != null && this.Cartridges.ID == containerId)
		{
			return this.Cartridges;
		}
		return null;
	}

	// Token: 0x0600CAA5 RID: 51877 RVA: 0x001FDCFA File Offset: 0x001FBEFA
	public AmmoItemClass GetBulletAtPosition(int index)
	{
		return (AmmoItemClass)this.Cartridges.GetItemAtPosition(index);
	}

	// Token: 0x0600CAA6 RID: 51878 RVA: 0x00558EAC File Offset: 0x005570AC
	public bool IsAmmoCompatible(Slot[] chambers)
	{
		if (this.Count == 0)
		{
			return true;
		}
		if (this.Cartridges.Count == 0)
		{
			return true;
		}
		Item last = this.Cartridges.Last;
		if (chambers.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < chambers.Length; i++)
		{
			if (chambers[i].CanAccept(last))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600CAA7 RID: 51879 RVA: 0x001FDD0D File Offset: 0x001FBF0D
	public override GStruct153 Apply([NotNull] TraderControllerClass itemController, [NotNull] Item item, int count, bool simulate)
	{
		return this.ApplyItem(itemController, item, count, simulate);
	}

	// Token: 0x0600CAA8 RID: 51880 RVA: 0x001FDD1A File Offset: 0x001FBF1A
	public GStruct153 method_30([NotNull] TraderControllerClass itemController, [NotNull] Item item, int count, bool simulate)
	{
		return base.Apply(itemController, item, count, simulate);
	}

	// Token: 0x0600CAA9 RID: 51881 RVA: 0x00558F04 File Offset: 0x00557104
	public virtual GStruct153 ApplyItem([NotNull] TraderControllerClass itemController, [NotNull] Item item, int count, bool simulate)
	{
		AmmoItemClass ammoItemClass = item as AmmoItemClass;
		if (ammoItemClass == null)
		{
			return new GClass1557(item, this);
		}
		if (!itemController.Examined(item))
		{
			return new GClass1551(item);
		}
		if (!itemController.Examined(this))
		{
			return new GClass1551(this);
		}
		if (base.Parent.Container is Slot)
		{
			return new MagazineItemClass.GClass1588(this, ammoItemClass);
		}
		return this.ApplyWithoutRestrictions(itemController, ammoItemClass, count, simulate);
	}

	// Token: 0x0600CAAA RID: 51882 RVA: 0x00558F7C File Offset: 0x0055717C
	public virtual GStruct153 ApplyWithoutRestrictions([NotNull] TraderControllerClass itemController, [NotNull] AmmoItemClass ammo, int count, bool simulate)
	{
		if (!this.CheckCompatibility(ammo))
		{
			return new MagazineItemClass.GClass1589(this.Cartridges, ammo);
		}
		if (base.Parent.Container is Slot)
		{
			Weapon weapon = this.GetRootMergedItem() as Weapon;
			if (weapon != null)
			{
				if (!weapon.SupportsInternalReload)
				{
					return new MagazineItemClass.GClass1588(this, ammo);
				}
				if (weapon.IncompatibleByMalfunction(ammo))
				{
					return new InteractionsHandlerClass.GClass1591(ammo, weapon);
				}
			}
		}
		int num = this.Cartridges.MaxCount - this.Cartridges.Count;
		Item last = this.Cartridges.Last;
		if (last != null)
		{
			int num2 = Mathf.Min(new int[]
			{
				count,
				num,
				ammo.StackObjectsCount
			});
			if (num2 == ammo.StackObjectsCount)
			{
				GStruct154<GClass3417> gstruct = InteractionsHandlerClass.Merge(ammo, last, itemController, simulate);
				if (gstruct.Succeeded)
				{
					return new GClass3419(gstruct.Value);
				}
			}
			GStruct154<GClass3425> gstruct2 = InteractionsHandlerClass.TransferMaxStackCount(ammo, last, num2, itemController, simulate);
			if (gstruct2.Succeeded)
			{
				return new GClass3419(gstruct2.Value);
			}
		}
		ItemAddress to = this.Cartridges.CreateItemAddress();
		if (this.MaxCount == this.Count)
		{
			return new MagazineItemClass.GClass1590(this, ammo);
		}
		int num3 = Mathf.Min(new int[]
		{
			count,
			num,
			ammo.StackObjectsCount
		});
		if (num3 == ammo.StackObjectsCount)
		{
			GStruct154<GClass3411> gstruct3 = InteractionsHandlerClass.Move(ammo, to, itemController, simulate);
			if (gstruct3.Succeeded)
			{
				return new GClass3419(gstruct3.Value);
			}
		}
		GStruct154<GClass3424> gstruct4 = InteractionsHandlerClass.SplitMax(ammo, num3, to, itemController, itemController, simulate);
		if (gstruct4.Succeeded)
		{
			return new GClass3419(gstruct4.Value);
		}
		return (gstruct4.Error as GClass1583) ?? new GClass1557(ammo, this);
	}

	// Token: 0x0600CAAB RID: 51883 RVA: 0x001FDD27 File Offset: 0x001FBF27
	public bool CheckCompatibility(AmmoItemClass ammo)
	{
		return this.Cartridges.Filters.CheckItemFilter(ammo);
	}

	// Token: 0x0600CAAC RID: 51884 RVA: 0x0055914C File Offset: 0x0055734C
	public int GetMaxVisibleAmmo()
	{
		List<MagazineTemplateClass.GStruct421> visibleAmmoRanges = this.VisibleAmmoRanges;
		int count = visibleAmmoRanges.Count;
		int count2 = this.Count;
		int i = 0;
		while (i < count)
		{
			MagazineTemplateClass.GStruct421 gstruct = visibleAmmoRanges[i];
			if (gstruct.Contains(count2))
			{
				return count2;
			}
			if (count2 >= gstruct.Start)
			{
				i++;
			}
			else
			{
				if (i != 0)
				{
					return visibleAmmoRanges[i - 1].End;
				}
				return gstruct.Start;
			}
		}
		return visibleAmmoRanges[count - 1].End;
	}

	// Token: 0x0600CAAE RID: 51886 RVA: 0x001FDD3A File Offset: 0x001FBF3A
	[CompilerGenerated]
	public float method_31()
	{
		return (float)this.MaxCount;
	}

	// Token: 0x0600CAAF RID: 51887 RVA: 0x00559250 File Offset: 0x00557450
	[CompilerGenerated]
	public string method_32()
	{
		return this.MaxCount.ToString();
	}

	// Token: 0x0600CAB0 RID: 51888 RVA: 0x001FDD43 File Offset: 0x001FBF43
	[CompilerGenerated]
	public float method_33()
	{
		return this.LoadUnloadModifier;
	}

	// Token: 0x0600CAB1 RID: 51889 RVA: 0x001FDD4B File Offset: 0x001FBF4B
	[CompilerGenerated]
	public string method_34()
	{
		return this.method_29(this.LoadUnloadModifier);
	}

	// Token: 0x0600CAB2 RID: 51890 RVA: 0x001FDD59 File Offset: 0x001FBF59
	[CompilerGenerated]
	public float method_35()
	{
		return this.CheckTimeModifier;
	}

	// Token: 0x0600CAB3 RID: 51891 RVA: 0x001FDD61 File Offset: 0x001FBF61
	[CompilerGenerated]
	public string method_36()
	{
		return this.method_29(this.CheckTimeModifier);
	}

	// Token: 0x0600CAB4 RID: 51892 RVA: 0x001FDD6F File Offset: 0x001FBF6F
	[CompilerGenerated]
	public float method_37()
	{
		return (float)this.CheckOverride;
	}

	// Token: 0x0600CAB5 RID: 51893 RVA: 0x0055926C File Offset: 0x0055746C
	[CompilerGenerated]
	public string method_38()
	{
		return this.CheckOverride.ToString();
	}

	// Token: 0x0600CAB6 RID: 51894 RVA: 0x001FDD78 File Offset: 0x001FBF78
	[CompilerGenerated]
	public float method_39()
	{
		return this.MalfunctionChance;
	}

	// Token: 0x0600CAB7 RID: 51895 RVA: 0x00559288 File Offset: 0x00557488
	[CompilerGenerated]
	public string method_40()
	{
		if (this.MalfunctionChance <= 0f)
		{
			return MagazineItemClass.String_0[0].Localized(null);
		}
		string id;
		if (this.MalfunctionChance < MagazineTemplateClass.MaxMalfunctionChance / 6f)
		{
			id = MagazineItemClass.String_0[1];
		}
		else if (this.MalfunctionChance < 2f * MagazineTemplateClass.MaxMalfunctionChance / 6f)
		{
			id = MagazineItemClass.String_0[2];
		}
		else if (this.MalfunctionChance < 4f * MagazineTemplateClass.MaxMalfunctionChance / 6f)
		{
			id = MagazineItemClass.String_0[3];
		}
		else if (this.MalfunctionChance < 5f * MagazineTemplateClass.MaxMalfunctionChance / 6f)
		{
			id = MagazineItemClass.String_0[4];
		}
		else
		{
			id = MagazineItemClass.String_0[5];
		}
		return id.Localized(null);
	}

	// Token: 0x0600CAB8 RID: 51896 RVA: 0x001FDD80 File Offset: 0x001FBF80
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_41()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x04009E70 RID: 40560
	[NonSerialized]
	public static string[] String_0 = new string[]
	{
		"Malfunction/NoneChance",
		"Malfunction/VeryLowChance",
		"Malfunction/LowChance",
		"Malfunction/MediumChance",
		"Malfunction/HighChance",
		"Malfunction/VeryHighChance"
	};

	// Token: 0x04009E71 RID: 40561
	[GAttribute26]
	public readonly TagComponent Tag;

	// Token: 0x04009E72 RID: 40562
	[NonSerialized]
	public string[] String_1 = new string[]
	{
		"~ Empty",
		"< 1/2",
		"~ 1/2",
		"~ Full"
	};

	// Token: 0x04009E73 RID: 40563
	[NonSerialized]
	public static List<EItemInfoButton> List_0 = new List<EItemInfoButton>
	{
		EItemInfoButton.Install,
		EItemInfoButton.Uninstall,
		EItemInfoButton.LoadAmmo,
		EItemInfoButton.ApplyMagPreset,
		EItemInfoButton.UnloadAmmo,
		EItemInfoButton.CheckMagazine,
		EItemInfoButton.Tag
	};

	// Token: 0x04009E74 RID: 40564
	public int ObservedMagazineCount;

	// Token: 0x04009E75 RID: 40565
	[CompilerGenerated]
	[NonSerialized]
	public StackSlot StackSlot_0;

	// Token: 0x02003147 RID: 12615
	public class GClass1588 : InventoryError
	{
		// Token: 0x0601402B RID: 81963 RVA: 0x002517E2 File Offset: 0x0024F9E2
		public GClass1588(MagazineItemClass magazine, AmmoItemClass ammo)
		{
			this.Magazine = magazine;
			this.Ammo = ammo;
		}

		// Token: 0x0601402C RID: 81964 RVA: 0x006E0440 File Offset: 0x006DE640
		public override string ToString()
		{
			string[] array = new string[6];
			array[0] = "Cannot apply ";
			int num = 1;
			AmmoItemClass ammo = this.Ammo;
			array[num] = ((ammo != null) ? ammo.ToString() : null);
			array[2] = " to ";
			int num2 = 3;
			MagazineItemClass magazine = this.Magazine;
			array[num2] = ((magazine != null) ? magazine.ToString() : null);
			array[4] = " because it's inserted into weapon ";
			int num3 = 5;
			Item parentItem = this.Magazine.Parent.Container.ParentItem;
			array[num3] = ((parentItem != null) ? parentItem.ToString() : null);
			return string.Concat(array);
		}

		// Token: 0x0601402D RID: 81965 RVA: 0x002517F8 File Offset: 0x0024F9F8
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Cannot load attached magazine".Localized(null);
		}

		// Token: 0x04010A9E RID: 68254
		public readonly MagazineItemClass Magazine;

		// Token: 0x04010A9F RID: 68255
		public readonly AmmoItemClass Ammo;
	}

	// Token: 0x02003148 RID: 12616
	public class GClass1589 : InventoryError
	{
		// Token: 0x0601402E RID: 81966 RVA: 0x00251805 File Offset: 0x0024FA05
		public GClass1589(StackSlot cartridgeSlot, AmmoItemClass ammo)
		{
			this.CartridgeSlot = cartridgeSlot;
			this.Ammo = ammo;
		}

		// Token: 0x0601402F RID: 81967 RVA: 0x006E04C0 File Offset: 0x006DE6C0
		public override string ToString()
		{
			string[] array = new string[6];
			array[0] = "No filter for ";
			int num = 1;
			AmmoItemClass ammo = this.Ammo;
			array[num] = ((ammo != null) ? ammo.ToString() : null);
			array[2] = " in ";
			int num2 = 3;
			StackSlot cartridgeSlot = this.CartridgeSlot;
			array[num2] = ((cartridgeSlot != null) ? cartridgeSlot.ToString() : null);
			array[4] = ".\nAcceptable filters:\n";
			array[5] = string.Join("\n", this.CartridgeSlot.Filters.SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(MagazineItemClass.GClass1589.Class2366.class2366_0.method_0)).Select(new Func<MongoID, string>(MagazineItemClass.GClass1589.Class2366.class2366_0.method_1)).ToArray<string>());
			return string.Concat(array);
		}

		// Token: 0x06014030 RID: 81968 RVA: 0x0025181B File Offset: 0x0024FA1B
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Ammo is incompatible".Localized(null);
		}

		// Token: 0x04010AA0 RID: 68256
		public readonly StackSlot CartridgeSlot;

		// Token: 0x04010AA1 RID: 68257
		public readonly AmmoItemClass Ammo;

		// Token: 0x02003AAB RID: 15019
		[CompilerGenerated]
		[Serializable]
		public class Class2366
		{
			// Token: 0x06016182 RID: 90498 RVA: 0x00269964 File Offset: 0x00267B64
			public IEnumerable<MongoID> method_0(ItemFilter x)
			{
				return x.Filter;
			}

			// Token: 0x06016183 RID: 90499 RVA: 0x0026996C File Offset: 0x00267B6C
			public string method_1(MongoID x)
			{
				return (x + " Name").Localized(null);
			}

			// Token: 0x04012BD3 RID: 76755
			public static readonly MagazineItemClass.GClass1589.Class2366 class2366_0 = new MagazineItemClass.GClass1589.Class2366();

			// Token: 0x04012BD4 RID: 76756
			public static Func<ItemFilter, IEnumerable<MongoID>> func_0;

			// Token: 0x04012BD5 RID: 76757
			public static Func<MongoID, string> func_1;
		}
	}

	// Token: 0x02003149 RID: 12617
	public class GClass1590 : InventoryError
	{
		// Token: 0x06014031 RID: 81969 RVA: 0x00251828 File Offset: 0x0024FA28
		public GClass1590(MagazineItemClass magazine, AmmoItemClass ammo)
		{
			this.Magazine = magazine;
			this.Ammo = ammo;
		}

		// Token: 0x06014032 RID: 81970 RVA: 0x006E0580 File Offset: 0x006DE780
		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "Cannot insert ";
			int num = 1;
			AmmoItemClass ammo = this.Ammo;
			array[num] = ((ammo != null) ? ammo.ToString() : null);
			array[2] = " into ";
			int num2 = 3;
			MagazineItemClass magazine = this.Magazine;
			array[num2] = ((magazine != null) ? magazine.ToString() : null);
			array[4] = " because it's full";
			return string.Concat(array);
		}

		// Token: 0x06014033 RID: 81971 RVA: 0x0025183E File Offset: 0x0024FA3E
		public override string GetLocalizedDescription()
		{
			return "Inventory Errors/Magazine is full".Localized(null);
		}

		// Token: 0x04010AA2 RID: 68258
		public readonly MagazineItemClass Magazine;

		// Token: 0x04010AA3 RID: 68259
		public readonly AmmoItemClass Ammo;
	}

	// Token: 0x0200314A RID: 12618
	[CompilerGenerated]
	[Serializable]
	public class Class2367
	{
		// Token: 0x06014036 RID: 81974 RVA: 0x0025185F File Offset: 0x0024FA5F
		public EItemAttributeDisplayType method_0()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x06014037 RID: 81975 RVA: 0x00251862 File Offset: 0x0024FA62
		public EItemAttributeDisplayType method_1()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x06014038 RID: 81976 RVA: 0x00251865 File Offset: 0x0024FA65
		public EItemAttributeDisplayType method_2()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x06014039 RID: 81977 RVA: 0x00251868 File Offset: 0x0024FA68
		public EItemAttributeDisplayType method_3()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x0601403A RID: 81978 RVA: 0x0025186B File Offset: 0x0024FA6B
		public EItemAttributeDisplayType method_4()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010AA4 RID: 68260
		public static readonly MagazineItemClass.Class2367 class2367_0 = new MagazineItemClass.Class2367();

		// Token: 0x04010AA5 RID: 68261
		public static Func<EItemAttributeDisplayType> func_0;

		// Token: 0x04010AA6 RID: 68262
		public static Func<EItemAttributeDisplayType> func_1;

		// Token: 0x04010AA7 RID: 68263
		public static Func<EItemAttributeDisplayType> func_2;

		// Token: 0x04010AA8 RID: 68264
		public static Func<EItemAttributeDisplayType> func_3;

		// Token: 0x04010AA9 RID: 68265
		public static Func<EItemAttributeDisplayType> func_4;
	}
}
