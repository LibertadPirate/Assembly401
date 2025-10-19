using System;
using System.Text;

// Token: 0x02001946 RID: 6470
public abstract class GClass3132
{
	// Token: 0x0600C8EF RID: 51439 RVA: 0x001FC9C6 File Offset: 0x001FABC6
	public static string FormatArmorClassIcon(int armorClass)
	{
		if (armorClass <= 0)
		{
			return string.Empty;
		}
		return string.Format("<sprite name=\"armor_classes_{0}\">", armorClass);
	}

	// Token: 0x0600C8F0 RID: 51440 RVA: 0x0055418C File Offset: 0x0055238C
	public static string FormatArmorPlateTooltip(ArmorPlateItemClass armorPlate, GClass3125 armorSlot, string errorText)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GClass3132.FormatArmorClassIcon(armorPlate.Armor.ArmorClass));
		stringBuilder.Append(" <b>" + armorSlot.LocalizedName() + ":</b>");
		stringBuilder.Append(" " + armorPlate.LocalizedName() + " - ");
		stringBuilder.Append(string.Format("{0}/{1}", Math.Round((double)armorPlate.Repairable.Durability, 1), Math.Round((double)armorPlate.Repairable.MaxDurability, 1)));
		if (string.IsNullOrEmpty(errorText))
		{
			return stringBuilder.ToString();
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.Append(errorText);
		return stringBuilder.ToString();
	}
}
