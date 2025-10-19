using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001EFB RID: 7931
	public class QuestView : UIElement
	{
		// Token: 0x1700290C RID: 10508
		// (get) Token: 0x0600F3D2 RID: 62418 RVA: 0x0021C10C File Offset: 0x0021A30C
		public string QuestId
		{
			get
			{
				QuestClass quest = this._quest;
				if (quest == null)
				{
					return null;
				}
				return quest.Id;
			}
		}

		// Token: 0x0600F3D3 RID: 62419 RVA: 0x0021C11F File Offset: 0x0021A31F
		public void Awake()
		{
			this._button.SetIcon(this._buttonIcons["accept"], null);
			this._button.SetHeaderText("Accept", 24);
		}

		// Token: 0x0600F3D4 RID: 62420 RVA: 0x005E1B80 File Offset: 0x005DFD80
		public void Show(ISession backendSession, InventoryController inventoryController, AbstractQuestControllerClass questController, QuestClass quest, TraderClass trader)
		{
			this._trader = trader;
			this._quest = quest;
			this._questController = questController;
			this._backendSession = backendSession;
			this._inventoryController = inventoryController;
			this._multiLineTooltip = ItemUiContext.Instance.MultiLineTooltip;
			float num = 1f;
			Profile profile = backendSession.Profile;
			this._charismaDiscount = num - ((profile != null) ? profile.Skills.CharismaDailyQuestsRerollDiscount : null);
			this.UI.AddDisposable(delegate()
			{
				this._multiLineTooltip.Close();
			});
			this._quest.OnStatusChanged += this.OnQuestStatusChanged;
			this.UpdateView();
		}

		// Token: 0x0600F3D5 RID: 62421 RVA: 0x0021C14F File Offset: 0x0021A34F
		public void OnQuestStatusChanged(QuestClass quest, bool notify)
		{
			this.UpdateView();
		}

		// Token: 0x0600F3D6 RID: 62422 RVA: 0x005E1C20 File Offset: 0x005DFE20
		public void UpdateView()
		{
			this._descriptionPanel.Show(this._quest, this._backendSession);
			this.ShowButtonBlock();
			if (this._quest.QuestStatus != EQuestStatus.AvailableForStart)
			{
				if (this._quest.QuestStatus != EQuestStatus.FailRestartable)
				{
					this.ShowRequirementsBlock(this._quest.QuestStatus == EQuestStatus.Locked);
					this.ShowObjectivesBlock(this._quest.QuestStatus > EQuestStatus.Locked);
					this.ShowInitialBlock(this._quest.QuestStatus != EQuestStatus.Locked && this._quest.Template.Rewards[EQuestStatus.Started].Count > 0);
					this.ShowRewardsBlock(this._quest.QuestStatus != EQuestStatus.Locked && this._quest.Template.Rewards[EQuestStatus.Success].Count > 0);
					return;
				}
			}
			this._requirementsBlock.Close();
			this.ShowObjectivesBlock(this._quest is GClass3996);
			this._rewardsContainer.gameObject.SetActive(false);
			this._initialsContainer.gameObject.SetActive(false);
		}

		// Token: 0x0600F3D7 RID: 62423 RVA: 0x005E1D40 File Offset: 0x005DFF40
		public void ShowButtonBlock()
		{
			this._button.gameObject.SetActive(true);
			this._button.Interactable = true;
			this._button.OnClick.RemoveAllListeners();
			this._buttonReRoll.gameObject.SetActive(this._quest.IsChangeAllowed);
			this._buttonReRoll.Interactable = this.IsChangeRequirementsSatisfied();
			this.UI.SubscribeEvent(this._buttonReRoll.OnMouseOver, new UnityAction(this.ShowReRollTooltip));
			this.UI.SubscribeEvent(this._buttonReRoll.OnMouseOut, new UnityAction(this._multiLineTooltip.HideGameObject));
			this.UI.SubscribeEvent(this._buttonReRoll.OnClick, delegate()
			{
				this.ShowChangeQuestConfirmation().HandleExceptions();
			});
			if (this._quest.QuestStatus == EQuestStatus.AvailableForFinish || this._quest.QuestStatus == EQuestStatus.Started)
			{
				this._button.SetHeaderText("Complete");
			}
			if (this._quest.QuestStatus == EQuestStatus.AvailableForFinish)
			{
				this._button.OnClick.AddListener(new UnityAction(this.FinishQuest));
				this._button.SetIcon(this._buttonIcons["done"], null);
				return;
			}
			if (this._quest.QuestStatus == EQuestStatus.AvailableForStart)
			{
				this._button.OnClick.AddListener(new UnityAction(this.StartQuest));
				this._button.SetIcon(this._buttonIcons["accept"], null);
				this._button.SetHeaderText("Accept");
				return;
			}
			if (this._quest.QuestStatus == EQuestStatus.FailRestartable)
			{
				this._button.OnClick.AddListener(new UnityAction(this.StartQuest));
				this._button.SetIcon(this._buttonIcons["accept"], null);
				this._button.SetHeaderText("Restart");
				return;
			}
			this._button.Interactable = false;
		}

		// Token: 0x0600F3D8 RID: 62424 RVA: 0x005E1F40 File Offset: 0x005E0140
		public bool IsChangeRequirementsSatisfied()
		{
			if (!this._quest.IsChangeAllowed)
			{
				return false;
			}
			int num;
			int num2;
			if (this.IsQuestChangeFree(out num, out num2))
			{
				return true;
			}
			GStruct459 gstruct = this.QuestChangeRequirement();
			return gstruct.ChangeCosts.All(new Func<GStruct460, bool>(this.CheckChangeItemsRequirement)) && this.CheckChangeStandingRequirement(gstruct);
		}

		// Token: 0x0600F3D9 RID: 62425 RVA: 0x0021C157 File Offset: 0x0021A357
		public GStruct459 QuestChangeRequirement()
		{
			return GClass4014.Instance.GetChangeRequirements(this._quest.Template.Id);
		}

		// Token: 0x0600F3DA RID: 62426 RVA: 0x005E1F94 File Offset: 0x005E0194
		public bool IsQuestChangeFree(out int freeChanges, out int maxFreeChanges)
		{
			GClass4014.GStruct457 gstruct;
			bool result = GClass4014.Instance.TryGetFreeChanges(this._quest.Template.Id, out gstruct);
			freeChanges = gstruct.CurrentValue;
			maxFreeChanges = gstruct.MaxValue;
			return result;
		}

		// Token: 0x0600F3DB RID: 62427 RVA: 0x0021C173 File Offset: 0x0021A373
		public bool CheckChangeStandingRequirement(GStruct459 changeRequirement)
		{
			return this._trader.Info.Standing >= changeRequirement.ChangeStandingCost;
		}

		// Token: 0x0600F3DC RID: 62428 RVA: 0x0021C190 File Offset: 0x0021A390
		public bool CheckChangeItemsRequirement(GStruct460 questChangeCost)
		{
			return this.GetTotalCurrency(questChangeCost) >= this.GetDiscountedPrice(questChangeCost.Count);
		}

		// Token: 0x0600F3DD RID: 62429 RVA: 0x005E1FD0 File Offset: 0x005E01D0
		public int GetTotalCurrency(GStruct460 questChangeCost)
		{
			ECurrencyType key;
			if (GClass3130.TryGetCurrencyType(new MongoID?(questChangeCost.TemplateId), out key))
			{
				this._moneySums = GClass3373.GetMoneySums(this._inventoryController.Inventory.Stash.Grid.ContainedItems.Keys);
				return this._moneySums[key];
			}
			Debug.LogError("Invalid currency template " + questChangeCost.TemplateId);
			return 0;
		}

		// Token: 0x0600F3DE RID: 62430 RVA: 0x005E2044 File Offset: 0x005E0244
		public Task ShowChangeQuestConfirmation()
		{
			QuestView.<ShowChangeQuestConfirmation>d__35 <ShowChangeQuestConfirmation>d__;
			<ShowChangeQuestConfirmation>d__.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			<ShowChangeQuestConfirmation>d__.questView_0 = this;
			<ShowChangeQuestConfirmation>d__.int_0 = -1;
			<ShowChangeQuestConfirmation>d__.asyncTaskMethodBuilder_0.Start<QuestView.<ShowChangeQuestConfirmation>d__35>(ref <ShowChangeQuestConfirmation>d__);
			return <ShowChangeQuestConfirmation>d__.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F3DF RID: 62431 RVA: 0x0021C1AA File Offset: 0x0021A3AA
		public void ExpireQuestLocal()
		{
			GClass3996 gclass = this._cachedQuest as GClass3996;
			gclass.SetStatus(EQuestStatus.Expired, true, false);
			gclass.SetExpired();
		}

		// Token: 0x0600F3E0 RID: 62432 RVA: 0x0021C1C5 File Offset: 0x0021A3C5
		public void ShowReRollTooltip()
		{
			if (this._quest.IsChangeAllowed)
			{
				this._multiLineTooltip.Show(this.QuestChangePriceInfos());
			}
		}

		// Token: 0x0600F3E1 RID: 62433 RVA: 0x005E2088 File Offset: 0x005E0288
		public GClass3843 QuestChangePriceInfos()
		{
			GStruct459 gstruct = this.QuestChangeRequirement();
			string standing = string.Empty;
			int num = 0;
			int charismaNewPrice = 0;
			ECurrencyType currencyType = ECurrencyType.RUB;
			int totalCurrency = 0;
			if (gstruct.ChangeCosts != null && gstruct.ChangeCosts.Any<GStruct460>())
			{
				foreach (GStruct460 gstruct2 in gstruct.ChangeCosts)
				{
					ECurrencyType ecurrencyType;
					if (GClass3130.TryGetCurrencyType(new MongoID?(gstruct2.TemplateId), out ecurrencyType))
					{
						currencyType = ecurrencyType;
						num = gstruct2.Count;
						charismaNewPrice = this.GetDiscountedPrice(num);
						totalCurrency = this.GetTotalCurrency(gstruct2);
					}
				}
			}
			if (gstruct.ChangeStandingCost > 0.0)
			{
				standing = gstruct.ChangeStandingCost.ToString("-0.##");
			}
			return new GClass3843(currencyType, ECharismaDiscountType.QuestRerollCharismaDiscount, num, charismaNewPrice, totalCurrency, standing);
		}

		// Token: 0x0600F3E2 RID: 62434 RVA: 0x0021C1E5 File Offset: 0x0021A3E5
		public int GetDiscountedPrice(int price)
		{
			return (int)((float)price * this._charismaDiscount);
		}

		// Token: 0x0600F3E3 RID: 62435 RVA: 0x005E214C File Offset: 0x005E034C
		public void ShowInitialBlock(bool show)
		{
			this._initialsContainer.DestroyAllChildren(true);
			this._initialsContainer.gameObject.SetActive(show);
			if (!show)
			{
				return;
			}
			this._initialsContainer.InstantiatePrefab(this._rewardListPrefab).Init("QuestInitialsEquipment".Localized(null), this._quest.Template.Rewards[EQuestStatus.Started], this._quest.QuestStatus >= EQuestStatus.Started, null);
		}

		// Token: 0x0600F3E4 RID: 62436 RVA: 0x005E21C4 File Offset: 0x005E03C4
		public void ShowRewardsBlock(bool show)
		{
			this._rewardsContainer.DestroyAllChildren(true);
			this._rewardsContainer.gameObject.SetActive(show);
			if (!show)
			{
				return;
			}
			QuestRewardList questRewardList = this._rewardsContainer.InstantiatePrefab(this._rewardListPrefab);
			string infoText = null;
			EQuestStatus questStatus = this._quest.QuestStatus;
			if (questStatus != EQuestStatus.AvailableForFinish)
			{
				if (questStatus == EQuestStatus.Success)
				{
					infoText = "QuestRewardsRecieved".Localized(null);
				}
			}
			else
			{
				infoText = "QuestRecieveRequared".Localized(null);
			}
			questRewardList.Init("QuestRewardsTitle".Localized(null), this._quest.Template.Rewards[EQuestStatus.Success], this._quest.QuestStatus == EQuestStatus.AvailableForFinish || this._quest.QuestStatus == EQuestStatus.Success, infoText);
			IReadOnlyList<QuestRewardDataClass> readOnlyList = this._quest.Template.Rewards[EQuestStatus.Fail];
			if (readOnlyList.Count <= 0)
			{
				return;
			}
			this._rewardsContainer.InstantiatePrefab(this._rewardListPrefab).Init("<color=red>" + "Penalties".Localized(null) + "</color>", readOnlyList, this._quest.QuestStatus == EQuestStatus.AvailableForFinish || this._quest.QuestStatus == EQuestStatus.Success, null);
		}

		// Token: 0x0600F3E5 RID: 62437 RVA: 0x005E22F0 File Offset: 0x005E04F0
		public void ShowRequirementsBlock(bool show)
		{
			this._requirementsBlock.Close();
			if (!show)
			{
				return;
			}
			this._requirementsBlock.Show(this._questController.Quests, this._quest, this._quest.Template.Conditions[EQuestStatus.AvailableForStart]);
		}

		// Token: 0x0600F3E6 RID: 62438 RVA: 0x005E2340 File Offset: 0x005E0540
		public void ShowObjectivesBlock(bool show)
		{
			this._objectivesBlock.Close();
			if (!show)
			{
				return;
			}
			this._objectivesBlock.Show<QuestClass>(this._questController, this._inventoryController, this._quest.Template.Conditions[EQuestStatus.AvailableForFinish], this._quest);
		}

		// Token: 0x0600F3E7 RID: 62439 RVA: 0x0021C1F1 File Offset: 0x0021A3F1
		public void StartQuest()
		{
			this.StartQuest(this._quest).HandleExceptions();
		}

		// Token: 0x0600F3E8 RID: 62440 RVA: 0x005E2390 File Offset: 0x005E0590
		public Task StartQuest(QuestClass selectedQuest)
		{
			QuestView.<StartQuest>d__45 <StartQuest>d__;
			<StartQuest>d__.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			<StartQuest>d__.questView_0 = this;
			<StartQuest>d__.selectedQuest = selectedQuest;
			<StartQuest>d__.int_0 = -1;
			<StartQuest>d__.asyncTaskMethodBuilder_0.Start<QuestView.<StartQuest>d__45>(ref <StartQuest>d__);
			return <StartQuest>d__.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F3E9 RID: 62441 RVA: 0x0021C204 File Offset: 0x0021A404
		public void LinkedQuestHandler(QuestClass quest)
		{
			this._newQuestsQueue.Enqueue(quest.Template);
			this.ShowQuestMessagesRecursively();
		}

		// Token: 0x0600F3EA RID: 62442 RVA: 0x0021C21D File Offset: 0x0021A41D
		public void FinishQuest()
		{
			this.FinishQuest(this._quest).HandleExceptions();
		}

		// Token: 0x0600F3EB RID: 62443 RVA: 0x005E23DC File Offset: 0x005E05DC
		public Task FinishQuest(QuestClass quest)
		{
			QuestView.<FinishQuest>d__48 <FinishQuest>d__;
			<FinishQuest>d__.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			<FinishQuest>d__.questView_0 = this;
			<FinishQuest>d__.quest = quest;
			<FinishQuest>d__.int_0 = -1;
			<FinishQuest>d__.asyncTaskMethodBuilder_0.Start<QuestView.<FinishQuest>d__48>(ref <FinishQuest>d__);
			return <FinishQuest>d__.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F3EC RID: 62444 RVA: 0x005E2428 File Offset: 0x005E0628
		public void ShowQuestMessage(RawQuestClass questTemplate, string message)
		{
			BackendConfigSettingsClass.TraderSettings traderSettings;
			if (Singleton<BackendConfigSettingsClass>.Instance.TradersSettings.TryGetValue(questTemplate.TraderId, out traderSettings) && traderSettings.AvailableInRaid)
			{
				return;
			}
			string avatarURL = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[questTemplate.TraderId].AvatarURL;
			ItemUiContext.Instance.ShowDelayTypeWindow(questTemplate.Name, message, avatarURL, 0f);
		}

		// Token: 0x0600F3ED RID: 62445 RVA: 0x005E2498 File Offset: 0x005E0698
		public void ShowQuestMessagesRecursively()
		{
			RawQuestClass rawQuestClass;
			while (this._newQuestsQueue.TryDequeue(out rawQuestClass))
			{
				this.ShowQuestMessage(rawQuestClass, rawQuestClass.Description);
			}
		}

		// Token: 0x0600F3EE RID: 62446 RVA: 0x005E24C4 File Offset: 0x005E06C4
		public override void Close()
		{
			this._button.Interactable = false;
			this._buttonReRoll.gameObject.SetActive(false);
			this._objectivesBlock.Close();
			this._requirementsBlock.Close();
			this._descriptionPanel.Close();
			if (this._quest != null)
			{
				this._quest.OnStatusChanged -= this.OnQuestStatusChanged;
			}
			base.Close();
		}

		// Token: 0x0400BACF RID: 47823
		[SerializeField]
		private TextMeshProUGUI _title;

		// Token: 0x0400BAD0 RID: 47824
		[SerializeField]
		private TextMeshProUGUI _status;

		// Token: 0x0400BAD1 RID: 47825
		[SerializeField]
		private GameObject _rewardListPrefab;

		// Token: 0x0400BAD2 RID: 47826
		[SerializeField]
		private GameObject _initialsContainer;

		// Token: 0x0400BAD3 RID: 47827
		[SerializeField]
		private GameObject _rewardsContainer;

		// Token: 0x0400BAD4 RID: 47828
		[SerializeField]
		private NotesTaskDescription _descriptionPanel;

		// Token: 0x0400BAD5 RID: 47829
		[SerializeField]
		private QuestRequirementsView _requirementsBlock;

		// Token: 0x0400BAD6 RID: 47830
		[SerializeField]
		private QuestObjectivesView _objectivesBlock;

		// Token: 0x0400BAD7 RID: 47831
		[SerializeField]
		private SpriteMap _buttonIcons;

		// Token: 0x0400BAD8 RID: 47832
		[SerializeField]
		private DefaultUIButton _button;

		// Token: 0x0400BAD9 RID: 47833
		[SerializeField]
		private DefaultUIButton _buttonReRoll;

		// Token: 0x0400BADA RID: 47834
		private MultiLineTooltip _multiLineTooltip;

		// Token: 0x0400BADB RID: 47835
		private AbstractQuestControllerClass _questController;

		// Token: 0x0400BADC RID: 47836
		private QuestClass _quest;

		// Token: 0x0400BADD RID: 47837
		private QuestClass _cachedQuest;

		// Token: 0x0400BADE RID: 47838
		private ISession _backendSession;

		// Token: 0x0400BADF RID: 47839
		private TraderClass _trader;

		// Token: 0x0400BAE0 RID: 47840
		private bool _performingAction;

		// Token: 0x0400BAE1 RID: 47841
		private InventoryController _inventoryController;

		// Token: 0x0400BAE2 RID: 47842
		private Dictionary<ECurrencyType, int> _moneySums = new Dictionary<ECurrencyType, int>();

		// Token: 0x0400BAE3 RID: 47843
		private float _charismaDiscount;

		// Token: 0x0400BAE4 RID: 47844
		private Queue<RawQuestClass> _newQuestsQueue = new Queue<RawQuestClass>();
	}
}
