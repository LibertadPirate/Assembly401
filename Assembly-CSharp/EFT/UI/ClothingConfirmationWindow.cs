using System;
using EFT.Customization;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001DD3 RID: 7635
	public class ClothingConfirmationWindow : Window<GClass3834>
	{
		// Token: 0x17002820 RID: 10272
		// (get) Token: 0x0600EA1F RID: 59935 RVA: 0x00214685 File Offset: 0x00212885
		public override bool DragEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600EA20 RID: 59936 RVA: 0x00214688 File Offset: 0x00212888
		public override void Awake()
		{
			base.Awake();
			this._unlockButton.OnClick.AddListener(new UnityAction(this.method_3));
		}

		// Token: 0x0600EA21 RID: 59937 RVA: 0x005B8760 File Offset: 0x005B6960
		public GClass3834 Show(ClothingItem.ClothingOfferClass offer, Profile profile, Profile.TraderInfo trader, QuestBookClass quests, GClass1638 achievements, OfferRequirements requirements, StashGridClass stashGrid, Sprite clothingSprite)
		{
			base.Show();
			this.ShowGameObject(false);
			this.method_2(true);
			bool flag = offer.Offer.ExternalObtain && !offer.Offer.InternalObtain;
			this._unlockButton.gameObject.SetActive(!flag);
			this._requirements.Show(offer, clothingSprite, profile, trader, quests, achievements, stashGrid, requirements, new Action<bool>(this.method_2));
			this.UI.AddDisposable<ClothingRequirements>(this._requirements);
			return base.WindowContext;
		}

		// Token: 0x0600EA22 RID: 59938 RVA: 0x002146AC File Offset: 0x002128AC
		public void method_2(bool availableStatus)
		{
			this._unlockButton.Interactable = availableStatus;
		}

		// Token: 0x0600EA23 RID: 59939 RVA: 0x002146BA File Offset: 0x002128BA
		public void method_3()
		{
			base.WindowContext.Accept();
			this.Close();
		}

		// Token: 0x0400B19C RID: 45468
		[SerializeField]
		private DefaultUIButton _unlockButton;

		// Token: 0x0400B19D RID: 45469
		[SerializeField]
		private ClothingRequirements _requirements;
	}
}
