using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Customization;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F0B RID: 7947
	public class ClothingItem : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x17002924 RID: 10532
		// (get) Token: 0x0600F47C RID: 62588 RVA: 0x0021C8E3 File Offset: 0x0021AAE3
		// (set) Token: 0x0600F47D RID: 62589 RVA: 0x0021C8EB File Offset: 0x0021AAEB
		public bool IsPurchased { get; set; }

		// Token: 0x17002925 RID: 10533
		// (get) Token: 0x0600F47E RID: 62590 RVA: 0x0021C8F4 File Offset: 0x0021AAF4
		// (set) Token: 0x0600F47F RID: 62591 RVA: 0x0021C8FC File Offset: 0x0021AAFC
		public ClothingItem.ClothingOfferClass Offer { get; set; }

		// Token: 0x17002926 RID: 10534
		// (get) Token: 0x0600F480 RID: 62592 RVA: 0x0021C905 File Offset: 0x0021AB05
		public Sprite ClothingIcon
		{
			get
			{
				return this._clothingIcon.sprite;
			}
		}

		// Token: 0x0600F481 RID: 62593 RVA: 0x005E4100 File Offset: 0x005E2300
		public void Init(Action<ClothingItem> onEquip, Action<ClothingItem> onTestFit, ClothingItem.ClothingOfferClass offer, Profile profile, Profile.TraderInfo traderInfo, QuestBookClass questBook, GClass1638 achievementsBook, StashGridClass stashGrid)
		{
			this.action_0 = onEquip;
			this.action_1 = onTestFit;
			this.Offer = offer;
			this._clothingName.text = offer.Suite.NameLocalizationKey.Localized(null);
			this._clothingDescription.text = offer.Suite.DescriptionLocalizationKey.Localized(null);
			Rect rect = this._clothingIcon.rectTransform.rect;
			this.gclass3685_0 = Singleton<GClass925>.Instance.GetIcon(this.Offer.Clothing, new XYCellSizeStruct((int)rect.width, (int)rect.height));
			this.profile_0 = profile;
			this.traderInfo_0 = traderInfo;
			this.questBookClass = questBook;
			this.gclass1638_0 = achievementsBook;
			this.stashGridClass = stashGrid;
			this.customizationOfferTooltip_0 = ItemUiContext.Instance.CustomizationOfferTooltip;
			this._internalObtainIcon.gameObject.SetActive(offer.Offer.InternalObtain);
			this._externalObtainIcon.gameObject.SetActive(offer.Offer.ExternalObtain);
			base.ShowGameObject();
			this.method_1();
			if (this.gclass3685_0 == null)
			{
				return;
			}
			this.UI.AddDisposable(this.gclass3685_0.Changed.Bind(new Action(this.method_0)));
			this._clothingIcon.sprite = this.gclass3685_0.Sprite;
		}

		// Token: 0x0600F482 RID: 62594 RVA: 0x0021C912 File Offset: 0x0021AB12
		public void method_0()
		{
			this._clothingIcon.sprite = this.gclass3685_0.Sprite;
		}

		// Token: 0x0600F483 RID: 62595 RVA: 0x005E425C File Offset: 0x005E245C
		public void SetLock(bool isLocked)
		{
			ClothingItem.EClothingItemState itemState = isLocked ? ClothingItem.EClothingItemState.Locked : ClothingItem.EClothingItemState.Purchased;
			this.SetItemState(itemState);
		}

		// Token: 0x0600F484 RID: 62596 RVA: 0x005E4278 File Offset: 0x005E2478
		public void SetItemState(ClothingItem.EClothingItemState state)
		{
			if (state == this.eclothingItemState_0)
			{
				return;
			}
			base.gameObject.name = state.ToStringNoBox<ClothingItem.EClothingItemState>();
			this.eclothingItemState_0 = state;
			if (this.eclothingItemState_0 == ClothingItem.EClothingItemState.Purchased || this.eclothingItemState_0 == ClothingItem.EClothingItemState.Selected)
			{
				this.IsPurchased = true;
			}
			this.method_1();
		}

		// Token: 0x0600F485 RID: 62597 RVA: 0x0021C92A File Offset: 0x0021AB2A
		public void SetPreviewState(bool preview)
		{
			this.bool_1 = preview;
			this._previewIcon.SetActive(preview);
			this.SetHovered(this.bool_0);
		}

		// Token: 0x0600F486 RID: 62598 RVA: 0x0021C94B File Offset: 0x0021AB4B
		public void SetHovered(bool hovered)
		{
			this.bool_0 = hovered;
			this._hoveredBackground.SetActive(hovered);
			this._hoveredIcon.SetActive(!this.bool_1 && hovered);
		}

		// Token: 0x0600F487 RID: 62599 RVA: 0x005E42C8 File Offset: 0x005E24C8
		public void method_1()
		{
			string key = this.eclothingItemState_0.ToStringNoBox<ClothingItem.EClothingItemState>();
			Color color = this._textColor[key];
			foreach (KeyValuePair<ClothingItem.EClothingItemState, GameObject[]> keyValuePair in this._clothingItemStates)
			{
				ClothingItem.EClothingItemState eclothingItemState;
				GameObject[] array;
				keyValuePair.Deconstruct(out eclothingItemState, out array);
				ClothingItem.EClothingItemState eclothingItemState2 = eclothingItemState;
				GameObject[] array2 = array;
				if (eclothingItemState2 != this.eclothingItemState_0)
				{
					array = array2;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].SetActive(false);
					}
				}
			}
			GameObject[] array3;
			if (this._clothingItemStates.TryGetValue(this.eclothingItemState_0, out array3) && array3 != null)
			{
				GameObject[] array = array3;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(true);
				}
			}
			this._clothingIconBorder.color = color;
			this._clothingName.color = color;
		}

		// Token: 0x0600F488 RID: 62600 RVA: 0x005E43BC File Offset: 0x005E25BC
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			switch (eventData.button)
			{
			case PointerEventData.InputButton.Left:
				this.action_0(this);
				return;
			case PointerEventData.InputButton.Right:
				this.action_1(this);
				return;
			case PointerEventData.InputButton.Middle:
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600F489 RID: 62601 RVA: 0x005E4404 File Offset: 0x005E2604
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.SetHovered(true);
			if (this.eclothingItemState_0 != ClothingItem.EClothingItemState.Purchased && this.eclothingItemState_0 != ClothingItem.EClothingItemState.Selected && !this.IsPurchased)
			{
				this.customizationOfferTooltip_0.Show(this.Offer, this._clothingIcon.sprite, this.profile_0, this.traderInfo_0, this.questBookClass, this.gclass1638_0, this.stashGridClass, this.Offer.Offer.Requirements);
				return;
			}
		}

		// Token: 0x0600F48A RID: 62602 RVA: 0x0021C976 File Offset: 0x0021AB76
		public void OnPointerExit(PointerEventData eventData)
		{
			this.SetHovered(false);
			this.customizationOfferTooltip_0.Close();
		}

		// Token: 0x0600F48B RID: 62603 RVA: 0x0021C98A File Offset: 0x0021AB8A
		public override void Close()
		{
			if (this.customizationOfferTooltip_0 != null)
			{
				this.customizationOfferTooltip_0.Close();
			}
			base.Close();
		}

		// Token: 0x0400BB36 RID: 47926
		[SerializeField]
		private TextMeshProUGUI _clothingDescription;

		// Token: 0x0400BB37 RID: 47927
		[SerializeField]
		private TextMeshProUGUI _clothingName;

		// Token: 0x0400BB38 RID: 47928
		[SerializeField]
		private Image _clothingIcon;

		// Token: 0x0400BB39 RID: 47929
		[SerializeField]
		private GameObject _previewIcon;

		// Token: 0x0400BB3A RID: 47930
		[SerializeField]
		private Image _clothingIconBorder;

		// Token: 0x0400BB3B RID: 47931
		[SerializeField]
		private ColorMap _textColor;

		// Token: 0x0400BB3C RID: 47932
		[SerializeField]
		private GameObject _hoveredBackground;

		// Token: 0x0400BB3D RID: 47933
		[SerializeField]
		private GameObject _hoveredIcon;

		// Token: 0x0400BB3E RID: 47934
		[SerializeField]
		private GameObject _internalObtainIcon;

		// Token: 0x0400BB3F RID: 47935
		[SerializeField]
		private GameObject _externalObtainIcon;

		// Token: 0x0400BB40 RID: 47936
		[SerializeField]
		private Dictionary<ClothingItem.EClothingItemState, GameObject[]> _clothingItemStates;

		// Token: 0x0400BB41 RID: 47937
		private Action<ClothingItem> action_0;

		// Token: 0x0400BB42 RID: 47938
		private Action<ClothingItem> action_1;

		// Token: 0x0400BB43 RID: 47939
		private GClass3685 gclass3685_0;

		// Token: 0x0400BB44 RID: 47940
		private ClothingItem.EClothingItemState eclothingItemState_0;

		// Token: 0x0400BB45 RID: 47941
		private CustomizationOfferTooltip customizationOfferTooltip_0;

		// Token: 0x0400BB46 RID: 47942
		private StashGridClass stashGridClass;

		// Token: 0x0400BB47 RID: 47943
		private QuestBookClass questBookClass;

		// Token: 0x0400BB48 RID: 47944
		private GClass1638 gclass1638_0;

		// Token: 0x0400BB49 RID: 47945
		private Profile.TraderInfo traderInfo_0;

		// Token: 0x0400BB4A RID: 47946
		private Profile profile_0;

		// Token: 0x0400BB4B RID: 47947
		private bool bool_0;

		// Token: 0x0400BB4C RID: 47948
		private bool bool_1;

		// Token: 0x0400BB4D RID: 47949
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x0400BB4E RID: 47950
		[CompilerGenerated]
		private ClothingItem.ClothingOfferClass clothingOfferClass;

		// Token: 0x02003606 RID: 13830
		public enum EClothingItemState
		{
			// Token: 0x04011BF7 RID: 72695
			Locked,
			// Token: 0x04011BF8 RID: 72696
			PurchaseAvailable,
			// Token: 0x04011BF9 RID: 72697
			Purchased,
			// Token: 0x04011BFA RID: 72698
			Selected
		}

		// Token: 0x02003607 RID: 13831
		public class ClothingOfferClass
		{
			// Token: 0x04011BFB RID: 72699
			public CustomizationOffer Offer;

			// Token: 0x04011BFC RID: 72700
			public GClass3682 Suite;

			// Token: 0x04011BFD RID: 72701
			public GClass3677 Clothing;
		}

		// Token: 0x02003608 RID: 13832
		public class GClass3816 : IComparer<ClothingItem.ClothingOfferClass>
		{
			// Token: 0x06015038 RID: 86072 RVA: 0x00706FA4 File Offset: 0x007051A4
			public int Compare(ClothingItem.ClothingOfferClass x, ClothingItem.ClothingOfferClass y)
			{
				if (x == null || y == null)
				{
					return -1;
				}
				bool flag = this.CustomizationSolverClass.IsCustomizationAvailable(x.Suite.Id);
				bool flag2 = this.CustomizationSolverClass.IsCustomizationAvailable(y.Suite.Id);
				if (flag && !flag2)
				{
					return -1;
				}
				if (!flag && flag2)
				{
					return 1;
				}
				int num = x.Offer.Requirements.profileLevel.CompareTo(y.Offer.Requirements.profileLevel);
				if (num == 0)
				{
					return string.Compare(x.Clothing.Name, y.Clothing.Name, StringComparison.Ordinal);
				}
				return num;
			}

			// Token: 0x06015039 RID: 86073 RVA: 0x0025C591 File Offset: 0x0025A791
			public GClass3816(CustomizationSolverClass solver)
			{
				this.CustomizationSolverClass = solver;
			}

			// Token: 0x04011BFE RID: 72702
			[NonSerialized]
			public CustomizationSolverClass CustomizationSolverClass;
		}
	}
}
