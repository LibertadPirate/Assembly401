using System;
using System.Runtime.CompilerServices;
using EFT.Customization;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DD7 RID: 7639
	public class CustomizationOfferTooltip : Tooltip
	{
		// Token: 0x0600EA30 RID: 59952 RVA: 0x005B8D50 File Offset: 0x005B6F50
		public void Show(ClothingItem.ClothingOfferClass offer, Sprite clothingSprite, Profile profile, Profile.TraderInfo trader, QuestBookClass quests, GClass1638 achievements, StashGridClass stashGrid, OfferRequirements requirements)
		{
			base.Show(this._tooltipOffset, this._tooltipDelay);
			this._clothingRequirements.Show(offer, clothingSprite, profile, trader, quests, achievements, stashGrid, requirements, new Action<bool>(CustomizationOfferTooltip.Class2817.class2817_0.method_0));
			this.UI.AddDisposable<ClothingRequirements>(this._clothingRequirements);
		}

		// Token: 0x0400B1B2 RID: 45490
		[SerializeField]
		private ClothingRequirements _clothingRequirements;

		// Token: 0x0400B1B3 RID: 45491
		[Header("Configuration")]
		[SerializeField]
		private float _tooltipDelay = 0.4f;

		// Token: 0x0400B1B4 RID: 45492
		[SerializeField]
		private Vector2 _tooltipOffset = new Vector2(25f, -25f);

		// Token: 0x0200343A RID: 13370
		[CompilerGenerated]
		[Serializable]
		public class Class2817
		{
			// Token: 0x06014B0F RID: 84751 RVA: 0x002588F3 File Offset: 0x00256AF3
			public void method_0(bool _)
			{
			}

			// Token: 0x04011602 RID: 71170
			public static readonly CustomizationOfferTooltip.Class2817 class2817_0 = new CustomizationOfferTooltip.Class2817();

			// Token: 0x04011603 RID: 71171
			public static Action<bool> action_0;
		}
	}
}
