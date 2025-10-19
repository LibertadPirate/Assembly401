using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001F7F RID: 8063
public class GClass3843
{
	// Token: 0x0600F88D RID: 63629 RVA: 0x005F0810 File Offset: 0x005EEA10
	public string method_0(int currency, int totalCurrency, string type)
	{
		if (currency > totalCurrency)
		{
			return string.Concat(new string[]
			{
				"<color=red>",
				currency.FormatSeparate(" "),
				"  ",
				type,
				"</color>"
			});
		}
		return string.Concat(new string[]
		{
			"<color=yellow>",
			currency.FormatSeparate(" "),
			" ",
			type,
			"</color>"
		});
	}

	// Token: 0x0600F88E RID: 63630 RVA: 0x005F088C File Offset: 0x005EEA8C
	public GClass3843(ECurrencyType currencyType, ECharismaDiscountType charismaDiscountType, int charismaOldPrice, int charismaNewPrice, int totalCurrency, string standing = "")
	{
		if (charismaOldPrice == charismaNewPrice)
		{
			return;
		}
		this.method_2(currencyType, charismaDiscountType, charismaOldPrice, charismaNewPrice, totalCurrency, standing, out this.Header, out this.Lines);
	}

	// Token: 0x0600F88F RID: 63631 RVA: 0x005F08C0 File Offset: 0x005EEAC0
	public GClass3843(GStruct459 changeRequirement, float charismaDiscount, int freeChanges, int maxFreeChanges)
	{
		if (freeChanges > 0)
		{
			this.Lines = new GClass3842[]
			{
				new GClass3842("<color=yellow>" + "FreeChangeQuest".Localized(null) + string.Format(" ({0}/{1})</color>", freeChanges, maxFreeChanges), string.Empty)
			};
			return;
		}
		List<GClass3842> list = new List<GClass3842>();
		if (changeRequirement.ChangeCosts != null && changeRequirement.ChangeCosts.Any<GStruct460>())
		{
			foreach (GStruct460 gstruct in changeRequirement.ChangeCosts)
			{
				ECurrencyType currencyType;
				if (GClass3130.TryGetCurrencyType(new MongoID?(gstruct.TemplateId), out currencyType))
				{
					list.Add(new GClass3842(string.Concat(new string[]
					{
						"<color=yellow>",
						GClass3130.GetCurrencyChar(currencyType),
						" ",
						((int)((float)gstruct.Count * charismaDiscount)).FormatSeparate(" "),
						"</color>",
						string.Format(" (<color=yellow>{0}%</color><color=white> {1})</color>", 100 - (int)(charismaDiscount * 100f), "UI/Skills/Charisma/CharismaDiscount".Localized(null))
					}), string.Empty));
				}
			}
		}
		if (changeRequirement.ChangeStandingCost > 0.0)
		{
			list.Add(new GClass3842("<sprite index=0 color=#FF0000>" + string.Format(" <color=red>{0:-0.##}</color> ", changeRequirement.ChangeStandingCost) + "Trader/Attitude".Localized(null), string.Empty));
		}
		this.Lines = list.ToArray();
	}

	// Token: 0x0600F890 RID: 63632 RVA: 0x005F0A48 File Offset: 0x005EEC48
	public GClass3843(float penetrationPower)
	{
		List<GClass3842> list = new List<GClass3842>();
		for (int i = 1; i <= 6; i++)
		{
			list.Add(new GClass3842(this.method_1(i, penetrationPower), null));
		}
		this.Lines = list.ToArray();
	}

	// Token: 0x0600F891 RID: 63633 RVA: 0x005F0A90 File Offset: 0x005EEC90
	public GClass3843(CompoundItem item, bool onlyMoveAble)
	{
		List<GClass3842> list = new List<GClass3842>();
		bool flag = false;
		bool flag2 = false;
		string id = onlyMoveAble ? "Armor Plates" : "ARMOR POINTS";
		list.Add(new GClass3842(id.Localized(null), ""));
		list.Add(null);
		IEnumerable<GClass3125> enumerable = item.Slots.OfType<GClass3125>().Where(new Func<GClass3125, bool>(GClass3843.Class3173.class3173_0.method_0));
		enumerable = enumerable.OrderBy(new Func<GClass3125, int>(GClass3843.Class3173.class3173_0.method_1)).ThenByDescending(new Func<GClass3125, int>(GClass3843.Class3173.class3173_0.method_2));
		if (onlyMoveAble)
		{
			enumerable = enumerable.Where(new Func<GClass3125, bool>(GClass3843.Class3173.class3173_0.method_3));
		}
		int num = -1;
		foreach (GClass3125 gclass in enumerable)
		{
			if (gclass.Locked)
			{
				flag2 = true;
			}
			if (!gclass.Locked && !flag && flag2)
			{
				list.Add(null);
				flag = true;
				num = -1;
			}
			ArmorPlateItemClass armorPlateItemClass = (ArmorPlateItemClass)gclass.ContainedItem;
			if (armorPlateItemClass != null)
			{
				string text = "<space=1.5em>";
				if (num != armorPlateItemClass.Armor.ArmorClass)
				{
					text = GClass3132.FormatArmorClassIcon(armorPlateItemClass.Armor.ArmorClass);
				}
				num = armorPlateItemClass.Armor.ArmorClass;
				string text2 = gclass.LocalizedName();
				list.Add(new GClass3842(string.Format("{0} {1} - {2} / {3}", new object[]
				{
					text,
					text2,
					Math.Round((double)armorPlateItemClass.Armor.Repairable.Durability, 1),
					Math.Round((double)armorPlateItemClass.Armor.Repairable.MaxDurability, 1)
				}), ""));
			}
		}
		this.Lines = list.ToArray();
	}

	// Token: 0x0600F892 RID: 63634 RVA: 0x0021FC28 File Offset: 0x0021DE28
	public GClass3843(GClass3842[] lineInfos)
	{
		this.Lines = lineInfos;
	}

	// Token: 0x0600F893 RID: 63635 RVA: 0x005F0CCC File Offset: 0x005EEECC
	public string method_1(int armorClass, float penetrationPower)
	{
		float penetrationChance = GClass659.RealResistance(100f, 100f, armorClass, penetrationPower).GetPenetrationChance(penetrationPower);
		return string.Format("<sprite name=\"armor_classes_{0}\"> ", armorClass) + GClass3843.smethod_0(penetrationChance);
	}

	// Token: 0x0600F894 RID: 63636 RVA: 0x005F0D10 File Offset: 0x005EEF10
	public void method_2(ECurrencyType currencyType, ECharismaDiscountType charismaDiscountType, int charismaOldPrice, int charismaNewPrice, int totalCurrency, string standing, out string header, out GClass3842[] lines)
	{
		string type = "";
		GClass3130.GClass3131 gclass;
		if (GClass3130.CurrencyIndex.TryGetValue(currencyType, out gclass))
		{
			type = gclass.Char;
		}
		switch (charismaDiscountType)
		{
		case ECharismaDiscountType.InsuranceCharismaDiscount:
			header = "UI/Charisma/Discount/Insurance".Localized(null);
			break;
		case ECharismaDiscountType.ScavCaseCharismaDiscount:
			header = "UI/Charisma/Discount/ScavCase".Localized(null);
			break;
		case ECharismaDiscountType.PostRaidHealingCharismaDiscount:
			header = "UI/Charisma/Discount/PostRaidHealing".Localized(null);
			break;
		case ECharismaDiscountType.QuestRerollCharismaDiscount:
			header = "Quest/Change/Tooltip".Localized(null);
			break;
		default:
			header = charismaDiscountType.Localized(EStringCase.None);
			break;
		}
		List<GClass3842> list = new List<GClass3842>();
		list.Add(new GClass3842("UI/CharismaDiscount:", string.Format("<color=yellow>{0}%</color>", Math.Round((double)((1f - (float)charismaNewPrice / (float)charismaOldPrice) * 100f), 1))));
		list.Add(new GClass3842("UI/OldPrice:", this.method_0(charismaOldPrice, totalCurrency, type) ?? ""));
		list.Add(null);
		list.Add(new GClass3842("UI/FinalPrice:", this.method_0(charismaNewPrice, totalCurrency, type) ?? ""));
		if (!standing.IsNullOrEmpty())
		{
			list.Add(new GClass3842("UI/Standing:", "<color=red>" + standing + "</color> <sprite index=0 color=#FF0000>"));
		}
		lines = list.ToArray();
	}

	// Token: 0x0600F895 RID: 63637 RVA: 0x005F0E58 File Offset: 0x005EF058
	[CompilerGenerated]
	public static string smethod_0(float chance)
	{
		if (chance < 20f)
		{
			return "UI/ArmorPenetration/VeryLow".Localized(null);
		}
		if (chance < 40f)
		{
			return "UI/ArmorPenetration/Low".Localized(null);
		}
		if (chance < 60f)
		{
			return "UI/ArmorPenetration/Medium".Localized(null);
		}
		if (chance < 80f)
		{
			return "UI/ArmorPenetration/High".Localized(null);
		}
		return "UI/ArmorPenetration/VeryHigh".Localized(null);
	}

	// Token: 0x0400BE76 RID: 48758
	public readonly string Header;

	// Token: 0x0400BE77 RID: 48759
	public readonly GClass3842[] Lines;

	// Token: 0x02003680 RID: 13952
	[CompilerGenerated]
	[Serializable]
	public class Class3173
	{
		// Token: 0x06015184 RID: 86404 RVA: 0x0070B294 File Offset: 0x00709494
		public bool method_0(GClass3125 slot)
		{
			ArmorPlateItemClass armorPlateItemClass = slot.ContainedItem as ArmorPlateItemClass;
			return armorPlateItemClass != null && armorPlateItemClass.Repairable != null;
		}

		// Token: 0x06015185 RID: 86405 RVA: 0x0025D351 File Offset: 0x0025B551
		public int method_1(GClass3125 armorSlot)
		{
			if (!armorSlot.Locked)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x06015186 RID: 86406 RVA: 0x0070B2BC File Offset: 0x007094BC
		public int method_2(GClass3125 armorSlot)
		{
			ArmorPlateItemClass armorPlateItemClass = armorSlot.ContainedItem as ArmorPlateItemClass;
			if (armorPlateItemClass != null)
			{
				return armorPlateItemClass.Armor.ArmorClass;
			}
			return 0;
		}

		// Token: 0x06015187 RID: 86407 RVA: 0x0025D35E File Offset: 0x0025B55E
		public bool method_3(GClass3125 armorSlot)
		{
			return !armorSlot.Locked;
		}

		// Token: 0x04011D97 RID: 73111
		public static readonly GClass3843.Class3173 class3173_0 = new GClass3843.Class3173();

		// Token: 0x04011D98 RID: 73112
		public static Func<GClass3125, bool> func_0;

		// Token: 0x04011D99 RID: 73113
		public static Func<GClass3125, int> func_1;

		// Token: 0x04011D9A RID: 73114
		public static Func<GClass3125, int> func_2;

		// Token: 0x04011D9B RID: 73115
		public static Func<GClass3125, bool> func_3;
	}
}
