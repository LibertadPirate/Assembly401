using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using JetBrains.Annotations;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E5A RID: 7770
	public class MenuTaskBar : UIInputNode, ISerializationCallbackReceiver, ISupportsPrefabSerialization
	{
		// Token: 0x140003E3 RID: 995
		// (add) Token: 0x0600EF1D RID: 61213 RVA: 0x005CD8A0 File Offset: 0x005CBAA0
		// (remove) Token: 0x0600EF1E RID: 61214 RVA: 0x005CD8D8 File Offset: 0x005CBAD8
		public event Action<EAreaType> OnHideoutCraftsButtonClick
		{
			[CompilerGenerated]
			add
			{
				Action<EAreaType> action = this.action_0;
				Action<EAreaType> action2;
				do
				{
					action2 = action;
					Action<EAreaType> value2 = (Action<EAreaType>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EAreaType>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EAreaType> action = this.action_0;
				Action<EAreaType> action2;
				do
				{
					action2 = action;
					Action<EAreaType> value2 = (Action<EAreaType>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EAreaType>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140003E4 RID: 996
		// (add) Token: 0x0600EF1F RID: 61215 RVA: 0x005CD910 File Offset: 0x005CBB10
		// (remove) Token: 0x0600EF20 RID: 61216 RVA: 0x005CD948 File Offset: 0x005CBB48
		public event Action<EMenuType, bool> Event_0
		{
			[CompilerGenerated]
			add
			{
				Action<EMenuType, bool> action = this.action_1;
				Action<EMenuType, bool> action2;
				do
				{
					action2 = action;
					Action<EMenuType, bool> value2 = (Action<EMenuType, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EMenuType, bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EMenuType, bool> action = this.action_1;
				Action<EMenuType, bool> action2;
				do
				{
					action2 = action;
					Action<EMenuType, bool> value2 = (Action<EMenuType, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EMenuType, bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170028CF RID: 10447
		// (get) Token: 0x0600EF21 RID: 61217 RVA: 0x002183E1 File Offset: 0x002165E1
		public AnimatedToggle ChatToggle
		{
			get
			{
				return this._toggleButtons[EMenuType.Chat];
			}
		}

		// Token: 0x170028D0 RID: 10448
		// (get) Token: 0x0600EF22 RID: 61218 RVA: 0x002183EF File Offset: 0x002165EF
		// (set) Token: 0x0600EF23 RID: 61219 RVA: 0x005CD980 File Offset: 0x005CBB80
		public int Int32_0
		{
			get
			{
				return this.int_0;
			}
			set
			{
				int num = (value > 0) ? value : 0;
				this.int_0 = num;
				this._newMessagesObject.SetActive(num > 0);
				this._newMessagesLabel.text = num.SubstringIfNecessary();
			}
		}

		// Token: 0x170028D1 RID: 10449
		// (get) Token: 0x0600EF24 RID: 61220 RVA: 0x002183F7 File Offset: 0x002165F7
		// (set) Token: 0x0600EF25 RID: 61221 RVA: 0x005CD9C0 File Offset: 0x005CBBC0
		public int Int32_1
		{
			get
			{
				return this.int_1;
			}
			set
			{
				int num = (value > 0) ? value : 0;
				this.int_1 = num;
				this._newAttachmentsMessagesObject.SetActive(num > 0);
				this._newAttachmentsMessagesLabel.text = num.SubstringIfNecessary();
			}
		}

		// Token: 0x170028D2 RID: 10450
		// (set) Token: 0x0600EF26 RID: 61222 RVA: 0x002183FF File Offset: 0x002165FF
		public int FailedItemsCount
		{
			set
			{
				if (this.int_4 == value)
				{
					return;
				}
				this.int_4 = value;
				this._failedItemsObject.SetActive(value > 0);
				this._failedItemsLabel.text = value.SubstringIfNecessary();
			}
		}

		// Token: 0x170028D3 RID: 10451
		// (get) Token: 0x0600EF27 RID: 61223 RVA: 0x00218432 File Offset: 0x00216632
		// (set) Token: 0x0600EF28 RID: 61224 RVA: 0x0021843A File Offset: 0x0021663A
		public int ProducedItemsCount
		{
			get
			{
				return this.int_3;
			}
			set
			{
				if (this.int_3 == value)
				{
					return;
				}
				this.int_3 = value;
				this._producedItemsObject.SetActive(value > 0);
				this._producedItemsLabel.text = value.SubstringIfNecessary();
			}
		}

		// Token: 0x170028D4 RID: 10452
		// (get) Token: 0x0600EF29 RID: 61225 RVA: 0x0021846D File Offset: 0x0021666D
		// (set) Token: 0x0600EF2A RID: 61226 RVA: 0x00218475 File Offset: 0x00216675
		public int NewNewsCount
		{
			get
			{
				return this.int_5;
			}
			set
			{
				if (this.int_5 == value)
				{
					return;
				}
				this.int_5 = value;
				this._newNewsObject.SetActive(value > 0);
				this._newNewsLabel.text = value.SubstringIfNecessary();
			}
		}

		// Token: 0x170028D5 RID: 10453
		// (get) Token: 0x0600EF2B RID: 61227 RVA: 0x005CDA00 File Offset: 0x005CBC00
		public CanvasGroup CanvasGroup_0
		{
			get
			{
				if (!(this.canvasGroup_0 != null))
				{
					return this.canvasGroup_0 = base.gameObject.GetOrAddComponent<CanvasGroup>();
				}
				return this.canvasGroup_0;
			}
		}

		// Token: 0x0600EF2C RID: 61228 RVA: 0x005CDA38 File Offset: 0x005CBC38
		public void Awake()
		{
			MenuTaskBar.Class2951 @class = new MenuTaskBar.Class2951();
			@class.menuTaskBar_0 = this;
			@class.screenManager = CurrentScreenSingletonClass.Instance;
			@class.screenManager.OnScreenChanged += this.OnScreenChanged;
			this._producedItemsButton.onClick.AddListener(new UnityAction(this.method_6));
			using (Dictionary<EMenuType, AnimatedToggle>.Enumerator enumerator = this._toggleButtons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MenuTaskBar.Class2952 class2 = new MenuTaskBar.Class2952();
					class2.class2951_0 = @class;
					KeyValuePair<EMenuType, AnimatedToggle> keyValuePair = enumerator.Current;
					EMenuType menuType;
					AnimatedToggle animatedToggle;
					keyValuePair.Deconstruct(out menuType, out animatedToggle);
					class2.menuType = menuType;
					animatedToggle.onValueChanged.AddListener(new UnityAction<bool>(class2.method_0));
				}
			}
			this._readAllButton.onClick.AddListener(new UnityAction(@class.method_0));
			if (@class.screenManager.CurrentScreenController != null)
			{
				this.OnScreenChanged(@class.screenManager.CurrentScreenController.ScreenType);
			}
		}

		// Token: 0x0600EF2D RID: 61229 RVA: 0x002184A8 File Offset: 0x002166A8
		public void OnDestroy()
		{
			this._toggleButtons.Clear();
			this._hoverTooltipAreas.Clear();
			CurrentScreenSingletonClass.Instance.OnScreenChanged -= this.OnScreenChanged;
		}

		// Token: 0x0600EF2E RID: 61230 RVA: 0x002184D6 File Offset: 0x002166D6
		public void PreparingRaid()
		{
			this.method_18(this.list_1);
		}

		// Token: 0x0600EF2F RID: 61231 RVA: 0x005CDB48 File Offset: 0x005CBD48
		public void InitSocial(SocialNetworkClass social)
		{
			if (this.list_1.Count > 0 && this.socialNetworkClass != social)
			{
				this.method_18(this.list_1);
			}
			this.socialNetworkClass = social;
			if (this.list_1.Count == 0)
			{
				this.UI.BindEvent(social.InputFriendsInvitations.ItemsChanged, new Action(this.method_15));
				this.list_1.Add(this.socialNetworkClass.OnLastMessageUpdatedGlobal.Subscribe(new Action<KeyValuePair<DialogueClass, ChatMessageClass>>(this.method_10)));
				this.list_1.Add(this.socialNetworkClass.OnDialogueSelectedGlobal.Subscribe(new Action<DialogueClass>(this.method_11)));
				this.method_9();
				this.list_1.Add(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_9)));
			}
			this.method_12();
		}

		// Token: 0x0600EF30 RID: 61232 RVA: 0x005CDC2C File Offset: 0x005CBE2C
		public void InitHandbook(HandbookClass handbook)
		{
			if (this.list_2.Count > 0 && this.handbookClass != handbook)
			{
				this.method_18(this.list_2);
			}
			this.handbookClass = handbook;
			if (this.list_2.Count == 0)
			{
				this.handbookClass.OnNodesCountChanged += this.method_16;
				this.list_2.Add(new Action(this.method_19));
			}
			this.method_16();
		}

		// Token: 0x0600EF31 RID: 61233 RVA: 0x002184E4 File Offset: 0x002166E4
		public void InitRagfair(RagFairClass ragfair)
		{
			this.ragFairClass = ragfair;
			this.UI.AddDisposable(this.ragFairClass.OnStatusChanged.Bind(new Action<RagFairClass.ERagFairStatus>(this.method_20), this.ragFairClass.Status));
		}

		// Token: 0x0600EF32 RID: 61234 RVA: 0x005CDCA4 File Offset: 0x005CBEA4
		public void InitBonusController(BonusController bonusController)
		{
			MenuTaskBar.Class2953 @class = new MenuTaskBar.Class2953();
			@class.bonusController = bonusController;
			@class.menuTaskBar_0 = this;
			this.method_18(this.list_3);
			@class.bonusController.OnBonusChanged += this.method_8;
			this.list_3.Add(new Action(@class.method_0));
			this.method_8(@class.bonusController.HasBonus(EBonusType.UnlockWeaponModification), EBonusType.UnlockWeaponModification);
		}

		// Token: 0x0600EF33 RID: 61235 RVA: 0x005CDD14 File Offset: 0x005CBF14
		public void InitHideout(HideoutClass hideout)
		{
			this.gclass2437_0 = hideout.ProductionController;
			this.gclass2437_0.OnProducedItemCountChanged += this.SetProducedItemsCount;
			this.gclass2437_0.OnProductionStatusChanged += this.SetProducedItemsCount;
			this.gclass2437_0.OnProductionComplete += this.method_3;
			IEnumerable<GClass2431> enumerable = this.gclass2437_0.GetProducersWithProducedItem();
			if (enumerable.Count<GClass2431>() > 1)
			{
				enumerable = enumerable.OrderBy(new Func<GClass2431, int>(MenuTaskBar.Class2950.class2950_0.method_0));
			}
			this.list_4.Clear();
			this.dictionary_1.Clear();
			foreach (GClass2431 gclass in enumerable)
			{
				this.list_4.Add(gclass.AreaType);
				this.method_4(gclass);
			}
			this.SetProducedItemsCount(this.gclass2437_0);
			this.UI.AddDisposable(new Action(this.method_21));
			this.UI.AddDisposable(new Action(this.method_22));
			this.UI.AddDisposable(new Action(this.method_23));
		}

		// Token: 0x0600EF34 RID: 61236 RVA: 0x005CDE64 File Offset: 0x005CC064
		public void InitGroupPanel(MatchmakerPlayerControllerClass matchmakerPlayersController, SocialNetworkClass socialNetwork)
		{
			MenuTaskBar.Class2954 @class = new MenuTaskBar.Class2954();
			@class.matchmakerPlayersController = matchmakerPlayersController;
			@class.menuTaskBar_0 = this;
			this.matchmakerPlayerControllerClass = @class.matchmakerPlayersController;
			this.socialNetworkClass = socialNetwork;
			this.UI.BindState<bool>(@class.matchmakerPlayersController.IsProcessingReadyButtonPress, new Action<bool>(this.method_0));
			@class.matchmakerPlayersController.OnGroupStatusChanged += this.method_1;
			this.method_1();
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600EF35 RID: 61237 RVA: 0x0021851F File Offset: 0x0021671F
		public void method_0(bool isProcessingReady)
		{
			this.SetTaskBarInteractable(!isProcessingReady);
		}

		// Token: 0x0600EF36 RID: 61238 RVA: 0x0021852B File Offset: 0x0021672B
		public void InitNewsHub(NewsHubClass newsHub)
		{
			this.newsHubClass = newsHub;
			this.newsHubClass.surveyViewed += this.method_17;
			this.UI.AddDisposable(new Action(this.method_24));
			this.method_17();
		}

		// Token: 0x0600EF37 RID: 61239 RVA: 0x005CDEF0 File Offset: 0x005CC0F0
		public void method_1()
		{
			if (!this.matchmakerPlayerControllerClass.Initialized)
			{
				this._groupPanel.Close();
				return;
			}
			this._groupPanel.Show(this.matchmakerPlayerControllerClass, this.socialNetworkClass);
			this._groupPanel.RaidReadyButtonPressed += this.method_2;
			this.UI.AddDisposable(new Action(this.method_25));
		}

		// Token: 0x0600EF38 RID: 61240 RVA: 0x00218568 File Offset: 0x00216768
		public void method_2()
		{
			Action<EMenuType, bool> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(EMenuType.GoInRaid, true);
		}

		// Token: 0x0600EF39 RID: 61241 RVA: 0x0021857D File Offset: 0x0021677D
		public void SetProducedItemsCount(GClass2437 productionController)
		{
			this.ProducedItemsCount = productionController.TotalProducedItemsCount;
			this.FailedItemsCount = productionController.TotalFailedItemsCount;
		}

		// Token: 0x0600EF3A RID: 61242 RVA: 0x005CDF5C File Offset: 0x005CC15C
		public void OnScreenChanged(EEftScreenType eftScreenType)
		{
			MenuTaskBar.Class2955 @class = new MenuTaskBar.Class2955();
			@class.menuTaskBar_0 = this;
			@class.toggleToSelect = null;
			@class.method_0().HandleExceptions();
			EMenuType key;
			if (!this.dictionary_0.TryGetValue(eftScreenType, out key))
			{
				return;
			}
			@class.toggleToSelect = this._toggleButtons[key];
			if ((eftScreenType == EEftScreenType.MainMenu || eftScreenType == EEftScreenType.Hideout) && @class.toggleToSelect != null)
			{
				@class.toggleToSelect.enabled = false;
			}
		}

		// Token: 0x0600EF3B RID: 61243 RVA: 0x00218597 File Offset: 0x00216797
		public void method_3(GClass2431 producer)
		{
			if (!this.list_4.Contains(producer.AreaType))
			{
				this.list_4.Add(producer.AreaType);
			}
			this.method_4(producer);
		}

		// Token: 0x0600EF3C RID: 61244 RVA: 0x005CDFD0 File Offset: 0x005CC1D0
		public void method_4(GClass2431 producer)
		{
			MenuTaskBar.Class2956 @class = new MenuTaskBar.Class2956();
			@class.producer = producer;
			@class.menuTaskBar_0 = this;
			EAreaType areaType = @class.producer.AreaType;
			if (this.dictionary_1.ContainsKey(areaType))
			{
				return;
			}
			this.dictionary_1.Add(areaType, @class.producer);
			@class.producer.OnGetProducedItems += @class.method_1;
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600EF3D RID: 61245 RVA: 0x002185C4 File Offset: 0x002167C4
		public void method_5(EAreaType areaType)
		{
			if (this.dictionary_1[areaType].CompleteItemsStorage.CompleteItemsCount <= 1)
			{
				this.list_4.Remove(areaType);
			}
		}

		// Token: 0x0600EF3E RID: 61246 RVA: 0x005CE04C File Offset: 0x005CC24C
		public void method_6()
		{
			if (this.list_4.Count == 0)
			{
				return;
			}
			EAreaType obj = this.list_4.First<EAreaType>();
			Action<EAreaType> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(obj);
		}

		// Token: 0x0600EF3F RID: 61247 RVA: 0x005CE084 File Offset: 0x005CC284
		public void method_7()
		{
			HoverTooltipArea hoverTooltipArea = this._hoverTooltipAreas[EMenuType.RagFair];
			hoverTooltipArea.SetMessageText((this.ragFairClass != null) ? new Func<string>(this.ragFairClass.GetFormattedStatusDescription) : null);
			RagFairClass ragFairClass = this.ragFairClass;
			hoverTooltipArea.SetUnlockStatus(ragFairClass != null && !ragFairClass.Disabled);
		}

		// Token: 0x0600EF40 RID: 61248 RVA: 0x002185EC File Offset: 0x002167EC
		public void method_8(bool isActive, EBonusType bonusType)
		{
			if (bonusType != EBonusType.UnlockWeaponModification)
			{
				return;
			}
			this.bool_0 = isActive;
			HoverTooltipArea hoverTooltipArea = this._hoverTooltipAreas[EMenuType.EditBuild];
			hoverTooltipArea.SetUnlockStatus(isActive);
			hoverTooltipArea.SetMessageText(isActive ? string.Empty : "bonus/UnlockWeaponModification_required", false);
		}

		// Token: 0x0600EF41 RID: 61249 RVA: 0x005CE0DC File Offset: 0x005CC2DC
		public void method_9()
		{
			foreach (LocalizedText localizedText in this._labels)
			{
				if (localizedText == null || !localizedText.gameObject.activeSelf)
				{
					return;
				}
				localizedText.method_1();
			}
		}

		// Token: 0x0600EF42 RID: 61250 RVA: 0x005CE120 File Offset: 0x005CC320
		public void method_10(KeyValuePair<DialogueClass, ChatMessageClass> pair)
		{
			if (!this.socialNetworkClass.CanReadDialogue(pair.Key))
			{
				return;
			}
			int num;
			if (pair.Value.HasRewards)
			{
				num = this.Int32_1;
				this.Int32_1 = num + 1;
				return;
			}
			num = this.Int32_0;
			this.Int32_0 = num + 1;
		}

		// Token: 0x0600EF43 RID: 61251 RVA: 0x00218624 File Offset: 0x00216824
		public void method_11([CanBeNull] DialogueClass dialogue)
		{
			if (dialogue != null)
			{
				dialogue.New = 0;
				dialogue.AttachmentsNew = 0;
			}
			this.method_12();
		}

		// Token: 0x0600EF44 RID: 61252 RVA: 0x005CE174 File Offset: 0x005CC374
		public void method_12()
		{
			DialogueClass[] source = this.socialNetworkClass.Dialogues.Where(new Func<DialogueClass, bool>(MenuTaskBar.Class2950.class2950_0.method_1)).ToArray<DialogueClass>();
			this.Int32_0 = source.Sum(new Func<DialogueClass, int>(MenuTaskBar.Class2950.class2950_0.method_2));
			this.Int32_1 = source.Sum(new Func<DialogueClass, int>(MenuTaskBar.Class2950.class2950_0.method_3));
		}

		// Token: 0x0600EF45 RID: 61253 RVA: 0x0021863D File Offset: 0x0021683D
		public void method_13(bool value)
		{
			if (!value)
			{
				this.method_14();
				this.ChatToggle.Boolean_0 = false;
			}
			base.gameObject.SetActive(value);
		}

		// Token: 0x0600EF46 RID: 61254 RVA: 0x005CE20C File Offset: 0x005CC40C
		public void method_14()
		{
			foreach (KeyValuePair<EMenuType, AnimatedToggle> keyValuePair in this._toggleButtons)
			{
				EMenuType emenuType;
				AnimatedToggle animatedToggle;
				keyValuePair.Deconstruct(out emenuType, out animatedToggle);
				EMenuType emenuType2 = emenuType;
				AnimatedToggle animatedToggle2 = animatedToggle;
				if (emenuType2 != EMenuType.Chat)
				{
					if (emenuType2 == EMenuType.Hideout || emenuType2 == EMenuType.MainMenu)
					{
						animatedToggle2.enabled = true;
					}
					animatedToggle2.ToggleSilent(false);
				}
			}
		}

		// Token: 0x0600EF47 RID: 61255 RVA: 0x005CE288 File Offset: 0x005CC488
		public void SetCustomButtonsAvailability(Dictionary<EMenuType, EStateSwitcher> states, string customTooltip = null)
		{
			string text = customTooltip ?? "Taskbar/Unavailable";
			foreach (KeyValuePair<EMenuType, EStateSwitcher> keyValuePair in states)
			{
				EMenuType emenuType;
				EStateSwitcher estateSwitcher;
				keyValuePair.Deconstruct(out emenuType, out estateSwitcher);
				EMenuType emenuType2 = emenuType;
				EStateSwitcher estateSwitcher2 = estateSwitcher;
				if (estateSwitcher2 != EStateSwitcher.LastState)
				{
					bool flag = estateSwitcher2 == EStateSwitcher.Enabled;
					HoverTooltipArea hoverTooltipArea;
					if (this._hoverTooltipAreas.TryGetValue(emenuType2, out hoverTooltipArea))
					{
						if (emenuType2 == EMenuType.Player)
						{
							this.bool_1 = flag;
						}
						hoverTooltipArea.SetUnlockStatus(flag);
						hoverTooltipArea.SetMessageText(flag ? string.Empty : text, false);
						if (emenuType2 == EMenuType.MainMenu)
						{
							this._groupPanel.SetGroupsAvailability(flag, text);
						}
					}
				}
			}
		}

		// Token: 0x0600EF48 RID: 61256 RVA: 0x005CE344 File Offset: 0x005CC544
		public void SetButtonsInteractable(bool interactable, string customTooltip = null)
		{
			string text = customTooltip ?? "Not available in raid";
			GameObject[] newInformation = this._newInformation;
			for (int i = 0; i < newInformation.Length; i++)
			{
				newInformation[i].SetActive(interactable);
			}
			if (!interactable)
			{
				this.ChatToggle.Boolean_0 = false;
			}
			foreach (KeyValuePair<EMenuType, HoverTooltipArea> keyValuePair in this._hoverTooltipAreas)
			{
				EMenuType emenuType;
				HoverTooltipArea hoverTooltipArea;
				keyValuePair.Deconstruct(out emenuType, out hoverTooltipArea);
				EMenuType emenuType2 = emenuType;
				HoverTooltipArea hoverTooltipArea2 = hoverTooltipArea;
				if (emenuType2 == EMenuType.Player)
				{
					this.bool_1 = interactable;
				}
				emenuType = emenuType2;
				if (emenuType != EMenuType.Settings)
				{
					if (emenuType == EMenuType.EditBuild)
					{
						if (!this.bool_0)
						{
							continue;
						}
					}
					hoverTooltipArea2.SetUnlockStatus(interactable);
				}
				else
				{
					hoverTooltipArea2.SetUnlockStatus(true);
				}
				hoverTooltipArea2.SetMessageText(interactable ? string.Empty : text, false);
			}
			this._groupPanel.SetGroupsAvailability(interactable, text);
			if (interactable)
			{
				this.method_7();
			}
		}

		// Token: 0x0600EF49 RID: 61257 RVA: 0x005CE438 File Offset: 0x005CC638
		public void method_15()
		{
			int count = this.socialNetworkClass.InputFriendsInvitations.Count;
			if (this.int_2 == count)
			{
				return;
			}
			this._newFriendRequestsObject.SetActive(count > 0);
			this._newFriendsRequestsLabel.text = count.SubstringIfNecessary();
			this.int_2 = count;
		}

		// Token: 0x0600EF4A RID: 61258 RVA: 0x005CE488 File Offset: 0x005CC688
		public void method_16()
		{
			int newNodesCount = this.handbookClass.NewNodesCount;
			this._newNodesObject.SetActive(newNodesCount > 0);
			this._newNodesLabel.text = newNodesCount.SubstringIfNecessary();
		}

		// Token: 0x0600EF4B RID: 61259 RVA: 0x005CE4C4 File Offset: 0x005CC6C4
		public void method_17()
		{
			GClass2366 surveyTemplate = this.newsHubClass.GetSurveyTemplate();
			this.NewNewsCount = ((surveyTemplate == null || !surveyTemplate.isNew) ? 0 : 1);
		}

		// Token: 0x0600EF4C RID: 61260 RVA: 0x00218660 File Offset: 0x00216860
		public void SetTaskBarInteractable(bool interactable)
		{
			this.CanvasGroup_0.blocksRaycasts = interactable;
		}

		// Token: 0x0600EF4D RID: 61261 RVA: 0x005CE4F4 File Offset: 0x005CC6F4
		public void method_18(List<Action> disposableCollection)
		{
			foreach (Action action in disposableCollection)
			{
				action();
			}
			disposableCollection.Clear();
		}

		// Token: 0x0600EF4E RID: 61262 RVA: 0x0021866E File Offset: 0x0021686E
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (this.bool_1 && command.IsCommand(ECommand.ToggleInventory))
			{
				Action<EMenuType, bool> action = this.action_1;
				if (action != null)
				{
					action(EMenuType.Player, true);
				}
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600EF4F RID: 61263 RVA: 0x0021869D File Offset: 0x0021689D
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600EF50 RID: 61264 RVA: 0x0021869F File Offset: 0x0021689F
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600EF51 RID: 61265 RVA: 0x002186A2 File Offset: 0x002168A2
		public override void Close()
		{
			this.method_18(this.list_1);
			this.method_18(this.list_2);
			this.method_18(this.list_3);
			this._groupPanel.Close();
			base.Close();
		}

		// Token: 0x170028D6 RID: 10454
		// (get) Token: 0x0600EF52 RID: 61266 RVA: 0x002186D9 File Offset: 0x002168D9
		// (set) Token: 0x0600EF53 RID: 61267 RVA: 0x002186E1 File Offset: 0x002168E1
		public SerializationData SerializationData
		{
			get
			{
				return this._serializationData;
			}
			set
			{
				this._serializationData = value;
			}
		}

		// Token: 0x0600EF54 RID: 61268 RVA: 0x002186EA File Offset: 0x002168EA
		public new void OnAfterDeserialize()
		{
			UnitySerializationUtility.DeserializeUnityObject(this, ref this._serializationData, null);
		}

		// Token: 0x0600EF55 RID: 61269 RVA: 0x002186F9 File Offset: 0x002168F9
		public new void OnBeforeSerialize()
		{
			UnitySerializationUtility.SerializeUnityObject(this, ref this._serializationData, false, null);
		}

		// Token: 0x0600EF57 RID: 61271 RVA: 0x00218709 File Offset: 0x00216909
		[CompilerGenerated]
		public void method_19()
		{
			this.handbookClass.OnNodesCountChanged -= this.method_16;
		}

		// Token: 0x0600EF58 RID: 61272 RVA: 0x00218722 File Offset: 0x00216922
		[CompilerGenerated]
		public void method_20(RagFairClass.ERagFairStatus status)
		{
			this.method_7();
		}

		// Token: 0x0600EF59 RID: 61273 RVA: 0x0021872A File Offset: 0x0021692A
		[CompilerGenerated]
		public void method_21()
		{
			this.gclass2437_0.OnProducedItemCountChanged -= this.SetProducedItemsCount;
		}

		// Token: 0x0600EF5A RID: 61274 RVA: 0x00218743 File Offset: 0x00216943
		[CompilerGenerated]
		public void method_22()
		{
			this.gclass2437_0.OnProductionStatusChanged -= this.SetProducedItemsCount;
		}

		// Token: 0x0600EF5B RID: 61275 RVA: 0x0021875C File Offset: 0x0021695C
		[CompilerGenerated]
		public void method_23()
		{
			this.gclass2437_0.OnProductionComplete -= this.method_3;
		}

		// Token: 0x0600EF5C RID: 61276 RVA: 0x00218775 File Offset: 0x00216975
		[CompilerGenerated]
		public void method_24()
		{
			this.newsHubClass.surveyViewed -= this.method_17;
		}

		// Token: 0x0600EF5D RID: 61277 RVA: 0x0021878E File Offset: 0x0021698E
		[CompilerGenerated]
		public void method_25()
		{
			this._groupPanel.RaidReadyButtonPressed -= this.method_2;
		}

		// Token: 0x0400B60A RID: 46602
		private const string string_0 = "Not available in raid";

		// Token: 0x0400B60B RID: 46603
		private const string string_1 = "Taskbar/Unavailable";

		// Token: 0x0400B60C RID: 46604
		[SerializeField]
		private GameObject[] _newInformation;

		// Token: 0x0400B60D RID: 46605
		[SerializeField]
		private Dictionary<EMenuType, HoverTooltipArea> _hoverTooltipAreas;

		// Token: 0x0400B60E RID: 46606
		[SerializeField]
		private Dictionary<EMenuType, AnimatedToggle> _toggleButtons;

		// Token: 0x0400B60F RID: 46607
		[SerializeField]
		private GameObject _failedItemsObject;

		// Token: 0x0400B610 RID: 46608
		[SerializeField]
		private CustomTextMeshProUGUI _failedItemsLabel;

		// Token: 0x0400B611 RID: 46609
		[SerializeField]
		private GameObject _producedItemsObject;

		// Token: 0x0400B612 RID: 46610
		[SerializeField]
		private Button _producedItemsButton;

		// Token: 0x0400B613 RID: 46611
		[SerializeField]
		private CustomTextMeshProUGUI _producedItemsLabel;

		// Token: 0x0400B614 RID: 46612
		[SerializeField]
		private GameObject _newMessagesObject;

		// Token: 0x0400B615 RID: 46613
		[SerializeField]
		private CustomTextMeshProUGUI _newMessagesLabel;

		// Token: 0x0400B616 RID: 46614
		[SerializeField]
		private GameObject _newAttachmentsMessagesObject;

		// Token: 0x0400B617 RID: 46615
		[SerializeField]
		private CustomTextMeshProUGUI _newAttachmentsMessagesLabel;

		// Token: 0x0400B618 RID: 46616
		[SerializeField]
		private GameObject _newFriendRequestsObject;

		// Token: 0x0400B619 RID: 46617
		[SerializeField]
		private CustomTextMeshProUGUI _newFriendsRequestsLabel;

		// Token: 0x0400B61A RID: 46618
		[SerializeField]
		private GameObject _newNodesObject;

		// Token: 0x0400B61B RID: 46619
		[SerializeField]
		private CustomTextMeshProUGUI _newNodesLabel;

		// Token: 0x0400B61C RID: 46620
		[SerializeField]
		private GameObject _newNewsObject;

		// Token: 0x0400B61D RID: 46621
		[SerializeField]
		private CustomTextMeshProUGUI _newNewsLabel;

		// Token: 0x0400B61E RID: 46622
		[SerializeField]
		private LocalizedText[] _labels;

		// Token: 0x0400B61F RID: 46623
		[SerializeField]
		private Button _readAllButton;

		// Token: 0x0400B620 RID: 46624
		[SerializeField]
		private GroupPanel _groupPanel;

		// Token: 0x0400B621 RID: 46625
		private readonly Dictionary<EEftScreenType, EMenuType> dictionary_0 = new Dictionary<EEftScreenType, EMenuType>(GClass866<EEftScreenType>.EqualityComparer)
		{
			{
				EEftScreenType.MainMenu,
				EMenuType.MainMenu
			},
			{
				EEftScreenType.Hideout,
				EMenuType.Hideout
			},
			{
				EEftScreenType.Inventory,
				EMenuType.Player
			},
			{
				EEftScreenType.Traders,
				EMenuType.Trade
			},
			{
				EEftScreenType.Trader,
				EMenuType.Trade
			},
			{
				EEftScreenType.FleaMarket,
				EMenuType.RagFair
			},
			{
				EEftScreenType.EditBuild,
				EMenuType.EditBuild
			},
			{
				EEftScreenType.Handbook,
				EMenuType.Handbook
			},
			{
				EEftScreenType.Settings,
				EMenuType.Settings
			}
		};

		// Token: 0x0400B622 RID: 46626
		[CompilerGenerated]
		private Action<EAreaType> action_0;

		// Token: 0x0400B623 RID: 46627
		[CompilerGenerated]
		private Action<EMenuType, bool> action_1;

		// Token: 0x0400B624 RID: 46628
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400B625 RID: 46629
		private HandbookClass handbookClass;

		// Token: 0x0400B626 RID: 46630
		private RagFairClass ragFairClass;

		// Token: 0x0400B627 RID: 46631
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0400B628 RID: 46632
		private GClass2437 gclass2437_0;

		// Token: 0x0400B629 RID: 46633
		private NewsHubClass newsHubClass;

		// Token: 0x0400B62A RID: 46634
		private readonly Dictionary<EAreaType, GClass2431> dictionary_1 = new Dictionary<EAreaType, GClass2431>();

		// Token: 0x0400B62B RID: 46635
		private int int_0;

		// Token: 0x0400B62C RID: 46636
		private int int_1;

		// Token: 0x0400B62D RID: 46637
		private int int_2 = -1;

		// Token: 0x0400B62E RID: 46638
		private int int_3 = -1;

		// Token: 0x0400B62F RID: 46639
		private int int_4 = -1;

		// Token: 0x0400B630 RID: 46640
		private int int_5 = -1;

		// Token: 0x0400B631 RID: 46641
		private bool bool_0;

		// Token: 0x0400B632 RID: 46642
		private bool bool_1;

		// Token: 0x0400B633 RID: 46643
		private readonly List<Action> list_1 = new List<Action>();

		// Token: 0x0400B634 RID: 46644
		private readonly List<Action> list_2 = new List<Action>();

		// Token: 0x0400B635 RID: 46645
		private readonly List<Action> list_3 = new List<Action>();

		// Token: 0x0400B636 RID: 46646
		private List<EAreaType> list_4 = new List<EAreaType>();

		// Token: 0x0400B637 RID: 46647
		private CanvasGroup canvasGroup_0;

		// Token: 0x0400B638 RID: 46648
		[SerializeField]
		[HideInInspector]
		private SerializationData _serializationData;

		// Token: 0x02003522 RID: 13602
		[CompilerGenerated]
		[Serializable]
		public class Class2950
		{
			// Token: 0x06014DBD RID: 85437 RVA: 0x0025A72E File Offset: 0x0025892E
			public int method_0(GClass2431 x)
			{
				return x.CompleteItemsStorage.EarliestCompleteTime;
			}

			// Token: 0x06014DBE RID: 85438 RVA: 0x0025A73B File Offset: 0x0025893B
			public bool method_1(DialogueClass x)
			{
				return x.Type != EMessageType.GlobalChat;
			}

			// Token: 0x06014DBF RID: 85439 RVA: 0x0025A74A File Offset: 0x0025894A
			public int method_2(DialogueClass item)
			{
				return item.New;
			}

			// Token: 0x06014DC0 RID: 85440 RVA: 0x0025A752 File Offset: 0x00258952
			public int method_3(DialogueClass item)
			{
				return item.AttachmentsNew;
			}

			// Token: 0x040118F5 RID: 71925
			public static readonly MenuTaskBar.Class2950 class2950_0 = new MenuTaskBar.Class2950();

			// Token: 0x040118F6 RID: 71926
			public static Func<GClass2431, int> func_0;

			// Token: 0x040118F7 RID: 71927
			public static Func<DialogueClass, bool> func_1;

			// Token: 0x040118F8 RID: 71928
			public static Func<DialogueClass, int> func_2;

			// Token: 0x040118F9 RID: 71929
			public static Func<DialogueClass, int> func_3;
		}

		// Token: 0x02003523 RID: 13603
		[CompilerGenerated]
		public class Class2951
		{
			// Token: 0x06014DC2 RID: 85442 RVA: 0x0025A762 File Offset: 0x00258962
			public void method_0()
			{
				this.menuTaskBar_0.handbookClass.ReadWholeEncyclopedia();
			}

			// Token: 0x040118FA RID: 71930
			public MenuTaskBar menuTaskBar_0;

			// Token: 0x040118FB RID: 71931
			public CurrentScreenSingletonClass screenManager;
		}

		// Token: 0x02003524 RID: 13604
		[CompilerGenerated]
		public class Class2952
		{
			// Token: 0x06014DC4 RID: 85444 RVA: 0x006FFF04 File Offset: 0x006FE104
			public void method_0(bool arg)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonBottomBarClick);
				Action<EMenuType, bool> action_ = this.class2951_0.menuTaskBar_0.action_1;
				if (action_ != null)
				{
					action_(this.menuType, arg);
				}
				if (this.class2951_0.screenManager.CurrentScreenController != null)
				{
					this.class2951_0.menuTaskBar_0.OnScreenChanged(this.class2951_0.screenManager.CurrentScreenController.ScreenType);
				}
			}

			// Token: 0x040118FC RID: 71932
			public EMenuType menuType;

			// Token: 0x040118FD RID: 71933
			public MenuTaskBar.Class2951 class2951_0;
		}

		// Token: 0x02003525 RID: 13605
		[CompilerGenerated]
		public class Class2953
		{
			// Token: 0x06014DC6 RID: 85446 RVA: 0x0025A784 File Offset: 0x00258984
			public void method_0()
			{
				this.bonusController.OnBonusChanged -= this.menuTaskBar_0.method_8;
			}

			// Token: 0x040118FE RID: 71934
			public BonusController bonusController;

			// Token: 0x040118FF RID: 71935
			public MenuTaskBar menuTaskBar_0;
		}

		// Token: 0x02003526 RID: 13606
		[CompilerGenerated]
		public class Class2954
		{
			// Token: 0x06014DC8 RID: 85448 RVA: 0x0025A7AA File Offset: 0x002589AA
			public void method_0()
			{
				this.matchmakerPlayersController.OnGroupStatusChanged -= this.menuTaskBar_0.method_1;
			}

			// Token: 0x04011900 RID: 71936
			public MatchmakerPlayerControllerClass matchmakerPlayersController;

			// Token: 0x04011901 RID: 71937
			public MenuTaskBar menuTaskBar_0;
		}

		// Token: 0x02003527 RID: 13607
		[CompilerGenerated]
		public class Class2955
		{
			// Token: 0x06014DCA RID: 85450 RVA: 0x006FFF78 File Offset: 0x006FE178
			public Task method_0()
			{
				MenuTaskBar.Class2955.Struct1089 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class2955_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<MenuTaskBar.Class2955.Struct1089>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x04011902 RID: 71938
			public MenuTaskBar menuTaskBar_0;

			// Token: 0x04011903 RID: 71939
			public AnimatedToggle toggleToSelect;

			// Token: 0x02003ACC RID: 15052
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1089 : IAsyncStateMachine
			{
				// Token: 0x060161D9 RID: 90585 RVA: 0x0073B2A8 File Offset: 0x007394A8
				public void MoveNext()
				{
					int num = this.int_0;
					MenuTaskBar.Class2955 @class = this.class2955_0;
					try
					{
						YieldAwaitable.YieldAwaiter yieldAwaiter_;
						if (num != 0)
						{
							yieldAwaiter_ = Task.Yield().GetAwaiter();
							if (!yieldAwaiter_.IsCompleted)
							{
								this.int_0 = 0;
								this.YieldAwaiter_0 = yieldAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<YieldAwaitable.YieldAwaiter, MenuTaskBar.Class2955.Struct1089>(ref yieldAwaiter_, ref this);
								return;
							}
						}
						else
						{
							yieldAwaiter_ = this.YieldAwaiter_0;
							this.YieldAwaiter_0 = default(YieldAwaitable.YieldAwaiter);
							this.int_0 = -1;
						}
						yieldAwaiter_.GetResult();
						@class.menuTaskBar_0.method_14();
						if (@class.toggleToSelect != null)
						{
							@class.toggleToSelect.ToggleSilent(true);
						}
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x060161DA RID: 90586 RVA: 0x00269C84 File Offset: 0x00267E84
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012C79 RID: 76921
				public int int_0;

				// Token: 0x04012C7A RID: 76922
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012C7B RID: 76923
				public MenuTaskBar.Class2955 class2955_0;

				// Token: 0x04012C7C RID: 76924
				[NonSerialized]
				public YieldAwaitable.YieldAwaiter YieldAwaiter_0;
			}
		}

		// Token: 0x02003528 RID: 13608
		[CompilerGenerated]
		public class Class2956
		{
			// Token: 0x06014DCC RID: 85452 RVA: 0x0025A7D8 File Offset: 0x002589D8
			public void method_0()
			{
				this.producer.OnGetProducedItems -= this.method_1;
			}

			// Token: 0x06014DCD RID: 85453 RVA: 0x0025A7F1 File Offset: 0x002589F1
			public void method_1(IEnumerable<Item> items)
			{
				this.menuTaskBar_0.method_5(this.producer.AreaType);
			}

			// Token: 0x04011904 RID: 71940
			public GClass2431 producer;

			// Token: 0x04011905 RID: 71941
			public MenuTaskBar menuTaskBar_0;
		}
	}
}
