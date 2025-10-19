using System;
using System.Collections.Generic;
using EFT.Quests;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EF7 RID: 7927
	[UsedImplicitly]
	public class QuestRewardList : UIElement
	{
		// Token: 0x0600F3BA RID: 62394 RVA: 0x005E1564 File Offset: 0x005DF764
		public void Init(string title, IEnumerable<QuestRewardDataClass> rewards, bool showUnknown, string infoText = null)
		{
			this._title.text = title;
			if (this._info)
			{
				this._info.gameObject.SetActive(infoText != null);
				this._info.text = infoText;
			}
			foreach (QuestRewardDataClass questRewardDataClass in rewards)
			{
				if (!questRewardDataClass.unknown || showUnknown)
				{
					switch (questRewardDataClass.type)
					{
					case ERewardType.Experience:
					case ERewardType.Skill:
					case ERewardType.TraderStanding:
					case ERewardType.TraderStandingRestore:
					case ERewardType.Pockets:
						UnityEngine.Object.Instantiate<StatView>(this._statPrefab, this._container).Show(questRewardDataClass);
						continue;
					case ERewardType.Item:
					case ERewardType.AssortmentUnlock:
					case ERewardType.ProductionScheme:
						UnityEngine.Object.Instantiate<ItemWideView>(this._itemPrefab, this._container).Show(questRewardDataClass);
						continue;
					case ERewardType.TraderUnlock:
						UnityEngine.Object.Instantiate<TraderRewardView>(this._traderRewardView, this._container).Show(questRewardDataClass);
						continue;
					case ERewardType.Location:
					case ERewardType.Counter:
					case ERewardType.TraderStandingReset:
					case ERewardType.Achievement:
					case ERewardType.NotificationPopup:
						continue;
					case ERewardType.StashRows:
						UnityEngine.Object.Instantiate<StashRowsRewardView>(this._stashRowsViewTemplate, this._container).Show(questRewardDataClass);
						continue;
					case ERewardType.Quest:
						UnityEngine.Object.Instantiate<QuestRewardView>(this._questRewardView, this._container).Show(questRewardDataClass);
						continue;
					case ERewardType.CustomizationOffer:
					case ERewardType.CustomizationDirect:
						UnityEngine.Object.Instantiate<CustomizationOfferRewardView>(this._customizationOfferRewardView, this._container).Show(questRewardDataClass);
						continue;
					case ERewardType.WebPromoCode:
						UnityEngine.Object.Instantiate<CommonHorizontalRewardView>(this._commonHorizontalRewardView, this._container).Show(questRewardDataClass);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
				this._container.InstantiatePrefab(this._unknownPrefab);
			}
		}

		// Token: 0x0400BAAE RID: 47790
		[SerializeField]
		private TMP_Text _title;

		// Token: 0x0400BAAF RID: 47791
		[SerializeField]
		private TMP_Text _info;

		// Token: 0x0400BAB0 RID: 47792
		[SerializeField]
		private ItemWideView _itemPrefab;

		// Token: 0x0400BAB1 RID: 47793
		[SerializeField]
		private StatView _statPrefab;

		// Token: 0x0400BAB2 RID: 47794
		[SerializeField]
		private CommonHorizontalRewardView _commonHorizontalRewardView;

		// Token: 0x0400BAB3 RID: 47795
		[SerializeField]
		private TraderRewardView _traderRewardView;

		// Token: 0x0400BAB4 RID: 47796
		[SerializeField]
		private StashRowsRewardView _stashRowsViewTemplate;

		// Token: 0x0400BAB5 RID: 47797
		[SerializeField]
		private GameObject _unknownPrefab;

		// Token: 0x0400BAB6 RID: 47798
		[SerializeField]
		private QuestRewardView _questRewardView;

		// Token: 0x0400BAB7 RID: 47799
		[SerializeField]
		private CustomizationOfferRewardView _customizationOfferRewardView;

		// Token: 0x0400BAB8 RID: 47800
		[SerializeField]
		private RectTransform _container;
	}
}
