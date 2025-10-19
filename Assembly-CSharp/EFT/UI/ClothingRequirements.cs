using System;
using EFT.Customization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DD4 RID: 7636
	public class ClothingRequirements : UIElement
	{
		// Token: 0x0600EA25 RID: 59941 RVA: 0x005B87F4 File Offset: 0x005B69F4
		public void Show(ClothingItem.ClothingOfferClass offer, Sprite clothingSprite, Profile profile, Profile.TraderInfo trader, QuestBookClass quests, GClass1638 achievements, StashGridClass stashGrid, OfferRequirements requirements, Action<bool> onAvailableChanged)
		{
			base.ShowGameObject();
			if (this._clothingImage != null)
			{
				this._clothingImage.sprite = clothingSprite;
			}
			if (this._suiteName != null)
			{
				this._suiteName.text = offer.Suite.NameLocalizationKey.Localized(null);
			}
			if (this._suiteDescription != null)
			{
				this._suiteDescription.text = offer.Suite.DescriptionLocalizationKey.Localized(null);
			}
			if (this._externalObtain != null)
			{
				this._externalObtain.SetActive(offer.Offer.ExternalObtain);
			}
			if (this._internalObtain != null)
			{
				this._internalObtain.SetActive(offer.Offer.InternalObtain);
			}
			this._skillsAndLevelsRow.Show(profile, trader, quests, achievements, requirements, stashGrid, onAvailableChanged);
		}

		// Token: 0x0600EA26 RID: 59942 RVA: 0x002146D5 File Offset: 0x002128D5
		public override void Close()
		{
			this._skillsAndLevelsRow.Close();
			base.Close();
		}

		// Token: 0x0400B19E RID: 45470
		[SerializeField]
		private Image _clothingImage;

		// Token: 0x0400B19F RID: 45471
		[SerializeField]
		private TextMeshProUGUI _suiteName;

		// Token: 0x0400B1A0 RID: 45472
		[SerializeField]
		private TextMeshProUGUI _suiteDescription;

		// Token: 0x0400B1A1 RID: 45473
		[SerializeField]
		private GameObject _externalObtain;

		// Token: 0x0400B1A2 RID: 45474
		[SerializeField]
		private GameObject _internalObtain;

		// Token: 0x0400B1A3 RID: 45475
		[SerializeField]
		private SkillsAndLevelsRequirementsPanel _skillsAndLevelsRow;
	}
}
