using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E96 RID: 7830
	public class StatItemView : UIElement
	{
		// Token: 0x0600F189 RID: 61833 RVA: 0x005D7D0C File Offset: 0x005D5F0C
		public void Show(ProfileStats.GClass787 statItem)
		{
			base.ShowGameObject();
			this._caption.text = statItem.Caption;
			TMP_Text value = this._value;
			object value2 = statItem.Value;
			value.text = ((value2 != null) ? value2.ToString() : null) + StatItemView.smethod_0(statItem.Type);
		}

		// Token: 0x0600F18A RID: 61834 RVA: 0x0021A3E4 File Offset: 0x002185E4
		public static string smethod_0(ProfileStats.EStatType statType)
		{
			if (statType == ProfileStats.EStatType.Litres)
			{
				return "UI/ProfileStats/Liters".Localized(null);
			}
			return string.Empty;
		}

		// Token: 0x0400B834 RID: 47156
		public const string UNITS_LITERS = "UI/ProfileStats/Liters";

		// Token: 0x0400B835 RID: 47157
		public const string UNITS_METERS = "UI/ProfileStats/Meters";

		// Token: 0x0400B836 RID: 47158
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x0400B837 RID: 47159
		[SerializeField]
		private CustomTextMeshProUGUI _value;
	}
}
