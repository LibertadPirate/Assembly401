using System;
using System.Collections.Generic;
using System.Text;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001ACF RID: 6863
public class GClass1612 : GClass1540
{
	// Token: 0x0600D138 RID: 53560 RVA: 0x00201E40 File Offset: 0x00200040
	public GClass1612([CanBeNull] Item missingItem, IReadOnlyDictionary<Item, int> missingChildren)
	{
		this.Item_0 = missingItem;
		this.IreadOnlyDictionary_0 = missingChildren;
	}

	// Token: 0x0600D139 RID: 53561 RVA: 0x0056A774 File Offset: 0x00568974
	public override string GetLocalizedDescription()
	{
		string result;
		if ((result = this.String_0) == null)
		{
			result = (this.String_0 = this.method_0());
		}
		return result;
	}

	// Token: 0x0600D13A RID: 53562 RVA: 0x0056A79C File Offset: 0x0056899C
	public string method_0()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.Item_0 != null)
		{
			stringBuilder.AppendLine("EquipmentBuilds/MissingItemTooltip".Localized(null));
		}
		if (!this.IreadOnlyDictionary_0.IsNullOrEmpty<KeyValuePair<Item, int>>())
		{
			if (this.Item_0 != null)
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine("EquipmentBuilds/ContainsMissingItems".Localized(null));
			int num = 0;
			foreach (KeyValuePair<Item, int> keyValuePair in this.IreadOnlyDictionary_0)
			{
				Item item;
				int num2;
				keyValuePair.Deconstruct(out item, out num2);
				Item item2 = item;
				int num3 = num2;
				stringBuilder.AppendLine("- ");
				stringBuilder.Append(item2.LocalizedName());
				if (num3 > 1)
				{
					stringBuilder.Append(string.Format(" ({0})", num3));
				}
				if (num >= 10)
				{
					stringBuilder.AppendLine("...");
					break;
				}
				num++;
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0400A248 RID: 41544
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A249 RID: 41545
	[NonSerialized]
	public IReadOnlyDictionary<Item, int> IreadOnlyDictionary_0;

	// Token: 0x0400A24A RID: 41546
	[NonSerialized]
	public string String_0;
}
