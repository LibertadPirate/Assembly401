using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AchievementsSystem;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E6A RID: 7786
	public class OtherPlayerProfileScreen : EftScreen<OtherPlayerProfileScreen.GClass3883, OtherPlayerProfileScreen>
	{
		// Token: 0x0600F017 RID: 61463 RVA: 0x005D1FEC File Offset: 0x005D01EC
		public void Awake()
		{
			this._arenaToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_8));
			this._eftToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_9));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_10));
			this._hideoutButton.OnClick.AddListener(new UnityAction(this.method_11));
		}

		// Token: 0x0600F018 RID: 61464 RVA: 0x00219094 File Offset: 0x00217294
		public override void Show(OtherPlayerProfileScreen.GClass3883 controller)
		{
			this.Show(controller.Profile, controller.InventoryController, controller.ViewType, controller.Session);
		}

		// Token: 0x0600F019 RID: 61465 RVA: 0x005D2074 File Offset: 0x005D0274
		public void Show(GClass1416 profile, InventoryController inventoryController, EItemViewType viewType, ISession session)
		{
			this.UI.Dispose();
			if (Singleton<CommonUI>.Instantiated)
			{
				Singleton<CommonUI>.Instance.ChatScreen.Close();
			}
			this.gclass1416_0 = profile;
			this.iSession = session;
			this.eitemViewType_0 = viewType;
			new CompleteProfileDescriptorClass().Skills = new SkillsDescriptorClass(this.gclass1416_0.Skills);
			Profile profile2 = this.iSession.Profile.Clone();
			profile2.Skills = this.gclass1416_0.Skills;
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.itemUiContext_0.CloseAllWindows();
			this.itemUiContext_0.Configure(inventoryController, profile2, session, null, null, null, null, EItemUiContextType.Hideout, ECursorResult.ShowCursor, null, null, null);
			this._overallStatsPanel.Show(this.gclass1416_0.PmcStats.Eft.OverallCounters, this.gclass1416_0.ScavStats.Eft.OverallCounters, this.gclass1416_0.OverallCounters, this.gclass1416_0.Info.RegistrationDate, this.gclass1416_0.PmcStats.Eft.TotalInGameTime, this.iSession.Profile.AccountId == this.gclass1416_0.AccountId);
			this._overallStatsPanel.ToggleChangedHandler(OverallStatsPanel.EStatType.Overall, true);
			this._eftToggle.Boolean_0 = true;
			this._playerModelWithStatsWindow.Show(this.gclass1416_0, this.gclass1416_0.Info.Experience, this.gclass1416_0.Info.SelectedMemberCategory, this.gclass1416_0.PmcStats.Eft, this.gclass1416_0.PlayerVisualRepresentation, null, false);
			IEnumerable<Weapon> favoriteItems = this.gclass1416_0.FavoriteItems.Grid.Items.OfType<Weapon>();
			IEnumerable<Item> favoriteItems2 = this.gclass1416_0.FavoriteItems.Grid.Items.Where(new Func<Item, bool>(OtherPlayerProfileScreen.Class2981.class2981_0.method_0));
			this.method_4();
			this.method_5(favoriteItems, this.gclass1416_0.ItemController);
			this.method_6(favoriteItems2, this.gclass1416_0.ItemController);
			if (this.gclass1416_0.AccountId != this.iSession.Profile.AccountId)
			{
				this._reportPanel.Show(this.iSession, this.gclass1416_0.AccountId);
			}
			else
			{
				this._reportPanel.Close();
			}
			this._hideoutButton.gameObject.SetActive(this.gclass1416_0.HideoutData != null);
			this.ShowGameObject(false);
		}

		// Token: 0x0600F01A RID: 61466 RVA: 0x005D2300 File Offset: 0x005D0500
		public void method_3(IEnumerable<Item> items, TraderControllerClass itemController, ref GClass3822<Item, ItemView> viewList, GridLayoutGroup container)
		{
			OtherPlayerProfileScreen.Class2982 @class = new OtherPlayerProfileScreen.Class2982();
			@class.otherPlayerProfileScreen_0 = this;
			@class.itemController = itemController;
			@class.container = container;
			GClass3822<Item, ItemView> gclass = viewList;
			if (gclass != null)
			{
				gclass.Clear();
			}
			viewList = this.UI.AddDisposable<GClass3822<Item, ItemView>>(new GClass3822<Item, ItemView>(items, new Func<Item, ItemView>(@class.method_0), @class.container.transform, new Action<Item, ItemView>(@class.method_1)));
		}

		// Token: 0x0600F01B RID: 61467 RVA: 0x005D236C File Offset: 0x005D056C
		public void method_4()
		{
			this._achievementsBlockPlaceholder.SetActive(false);
			foreach (AchievementIconView achievementIconView in this._achievementViews)
			{
				achievementIconView.gameObject.SetActive(false);
			}
			if (this.gclass1416_0.AchievementsData.Count == 0)
			{
				this._achievementsBlockPlaceholder.gameObject.SetActive(true);
				this._achievementsProgressBlock.gameObject.SetActive(false);
				return;
			}
			IReadOnlyCollection<GClass4061> allAchievementTemplates = GClass4014.Instance.GetAllAchievementTemplates();
			List<GClass4061> list = new List<GClass4061>();
			using (IEnumerator<KeyValuePair<MongoID, int>> enumerator2 = this.gclass1416_0.AchievementsData.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					OtherPlayerProfileScreen.Class2983 @class = new OtherPlayerProfileScreen.Class2983();
					@class.unlockedAchievement = enumerator2.Current;
					GClass4061 gclass = allAchievementTemplates.FirstOrDefault(new Func<GClass4061, bool>(@class.method_0));
					if (gclass != null)
					{
						list.Add(gclass);
					}
				}
			}
			list = list.OrderBy(new Func<GClass4061, float>(OtherPlayerProfileScreen.Class2981.class2981_0.method_1)).ToList<GClass4061>();
			for (int i = 0; i < list.Count; i++)
			{
				OtherPlayerProfileScreen.Class2984 class2 = new OtherPlayerProfileScreen.Class2984();
				class2.otherPlayerProfileScreen_0 = this;
				if (this._achievementViews.Count <= i)
				{
					break;
				}
				class2.template = list[i];
				this._achievementViews[i].Show(true, class2.template, this.iSession, new Action<PointerEventData>(class2.method_0), new Action<PointerEventData>(this.HideAchievementTooltip));
			}
			float num = (float)list.Count / (float)allAchievementTemplates.Count;
			this._achievementsProgressLabelText.SetFormatValues(new object[]
			{
				list.Count,
				allAchievementTemplates.Count,
				Math.Round((double)(num * 100f), 0)
			});
			this._achievementsProgressValueText.text = string.Format("<size= 48>{0}</size>/{1}", list.Count, allAchievementTemplates.Count);
			this._achievementsProgressBarImage.fillAmount = num;
		}

		// Token: 0x0600F01C RID: 61468 RVA: 0x005D25B4 File Offset: 0x005D07B4
		public void method_5(IEnumerable<Item> favoriteItems, TraderControllerClass itemController)
		{
			bool flag = !favoriteItems.IsNullOrEmpty<Item>();
			this._weaponsBlockPlaceholder.SetActive(!flag);
			this._weaponsGridLayoutGroup.gameObject.SetActive(flag);
			if (!flag)
			{
				return;
			}
			this.method_3(favoriteItems, itemController, ref this.gclass3822_0, this._weaponsGridLayoutGroup);
		}

		// Token: 0x0600F01D RID: 61469 RVA: 0x005D2604 File Offset: 0x005D0804
		public void method_6(IEnumerable<Item> favoriteItems, TraderControllerClass itemController)
		{
			bool flag = !favoriteItems.IsNullOrEmpty<Item>();
			this._nonWeaponItemsBlockPlaceholder.SetActive(!flag);
			this._nonWeaponItemsGridLayoutGroup.gameObject.SetActive(flag);
			if (!flag)
			{
				return;
			}
			this.method_3(favoriteItems, itemController, ref this.gclass3822_1, this._nonWeaponItemsGridLayoutGroup);
		}

		// Token: 0x0600F01E RID: 61470 RVA: 0x002190B4 File Offset: 0x002172B4
		public void ShowAchievementTooltip(PointerEventData eventData, GClass4061 template)
		{
			ItemUiContext.Instance.AchievementGlobalProgressTooltip.Show(template.Title, template.GlobalProgress);
		}

		// Token: 0x0600F01F RID: 61471 RVA: 0x002190D1 File Offset: 0x002172D1
		public void HideAchievementTooltip(PointerEventData eventData)
		{
			ItemUiContext.Instance.AchievementGlobalProgressTooltip.Close();
		}

		// Token: 0x0600F020 RID: 61472 RVA: 0x005D2654 File Offset: 0x005D0854
		public void method_7()
		{
			(Singleton<ClientApplication<ISession>>.Instance as TarkovApplication).HideoutControllerAccess.HideoutSelectedHandler(this.gclass1416_0.HideoutData, null).HandleExceptions();
		}

		// Token: 0x0600F021 RID: 61473 RVA: 0x002190E2 File Offset: 0x002172E2
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Escape)
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F022 RID: 61474 RVA: 0x002190FC File Offset: 0x002172FC
		public override void Close()
		{
			this._playerModelWithStatsWindow.Close();
			this._overallStatsPanel.Close();
			this._reportPanel.Close();
			base.Close();
		}

		// Token: 0x0600F024 RID: 61476 RVA: 0x0021912D File Offset: 0x0021732D
		[CompilerGenerated]
		public void method_8(bool value)
		{
			this._overallStatsPanel.ToggleChangedHandler(OverallStatsPanel.EStatType.Overall, value);
		}

		// Token: 0x0600F025 RID: 61477 RVA: 0x0021913C File Offset: 0x0021733C
		[CompilerGenerated]
		public void method_9(bool value)
		{
			this._overallStatsPanel.ToggleChangedHandler(OverallStatsPanel.EStatType.Overall, value);
		}

		// Token: 0x0600F026 RID: 61478 RVA: 0x0021914B File Offset: 0x0021734B
		[CompilerGenerated]
		public void method_10()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600F027 RID: 61479 RVA: 0x00219158 File Offset: 0x00217358
		[CompilerGenerated]
		public void method_11()
		{
			this.method_7();
		}

		// Token: 0x0400B6EB RID: 46827
		private GClass1416 gclass1416_0;

		// Token: 0x0400B6EC RID: 46828
		private ISession iSession;

		// Token: 0x0400B6ED RID: 46829
		private EItemViewType eitemViewType_0;

		// Token: 0x0400B6EE RID: 46830
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B6EF RID: 46831
		[SerializeField]
		private UIAnimatedToggleSpawner _arenaToggle;

		// Token: 0x0400B6F0 RID: 46832
		[SerializeField]
		private UIAnimatedToggleSpawner _eftToggle;

		// Token: 0x0400B6F1 RID: 46833
		[SerializeField]
		private InventoryPlayerModelWithStatsWindow _playerModelWithStatsWindow;

		// Token: 0x0400B6F2 RID: 46834
		[SerializeField]
		private OverallStatsPanel _overallStatsPanel;

		// Token: 0x0400B6F3 RID: 46835
		[SerializeField]
		private List<AchievementIconView> _achievementViews;

		// Token: 0x0400B6F4 RID: 46836
		[SerializeField]
		private LocalizedText _achievementsProgressLabelText;

		// Token: 0x0400B6F5 RID: 46837
		[SerializeField]
		private TMP_Text _achievementsProgressValueText;

		// Token: 0x0400B6F6 RID: 46838
		[SerializeField]
		private Image _achievementsProgressBarImage;

		// Token: 0x0400B6F7 RID: 46839
		[SerializeField]
		private GameObject _achievementsProgressBlock;

		// Token: 0x0400B6F8 RID: 46840
		[SerializeField]
		private GameObject _achievementsBlockPlaceholder;

		// Token: 0x0400B6F9 RID: 46841
		[SerializeField]
		private GameObject _weaponsBlockPlaceholder;

		// Token: 0x0400B6FA RID: 46842
		[SerializeField]
		private GameObject _nonWeaponItemsBlockPlaceholder;

		// Token: 0x0400B6FB RID: 46843
		[Space]
		[SerializeField]
		private GridLayoutGroup _weaponsGridLayoutGroup;

		// Token: 0x0400B6FC RID: 46844
		[SerializeField]
		private GridLayoutGroup _nonWeaponItemsGridLayoutGroup;

		// Token: 0x0400B6FD RID: 46845
		[Space]
		[SerializeField]
		private ReportPanel _reportPanel;

		// Token: 0x0400B6FE RID: 46846
		[Space]
		[SerializeField]
		private DefaultUIButton _hideoutButton;

		// Token: 0x0400B6FF RID: 46847
		private GClass3822<Item, ItemView> gclass3822_0;

		// Token: 0x0400B700 RID: 46848
		private GClass3822<Item, ItemView> gclass3822_1;

		// Token: 0x0400B701 RID: 46849
		private ItemUiContext itemUiContext_0;

		// Token: 0x02003547 RID: 13639
		public class GClass3883 : CurrentScreenSingletonClass.GClass3861<OtherPlayerProfileScreen.GClass3883, OtherPlayerProfileScreen>
		{
			// Token: 0x140004A7 RID: 1191
			// (add) Token: 0x06014E35 RID: 85557 RVA: 0x00700798 File Offset: 0x006FE998
			// (remove) Token: 0x06014E36 RID: 85558 RVA: 0x007007D0 File Offset: 0x006FE9D0
			public new event OtherPlayerProfileScreen.GClass3883.GDelegate85 OnClose
			{
				[CompilerGenerated]
				add
				{
					OtherPlayerProfileScreen.GClass3883.GDelegate85 gdelegate = this.gdelegate85_0;
					OtherPlayerProfileScreen.GClass3883.GDelegate85 gdelegate2;
					do
					{
						gdelegate2 = gdelegate;
						OtherPlayerProfileScreen.GClass3883.GDelegate85 value2 = (OtherPlayerProfileScreen.GClass3883.GDelegate85)Delegate.Combine(gdelegate2, value);
						gdelegate = Interlocked.CompareExchange<OtherPlayerProfileScreen.GClass3883.GDelegate85>(ref this.gdelegate85_0, value2, gdelegate2);
					}
					while (gdelegate != gdelegate2);
				}
				[CompilerGenerated]
				remove
				{
					OtherPlayerProfileScreen.GClass3883.GDelegate85 gdelegate = this.gdelegate85_0;
					OtherPlayerProfileScreen.GClass3883.GDelegate85 gdelegate2;
					do
					{
						gdelegate2 = gdelegate;
						OtherPlayerProfileScreen.GClass3883.GDelegate85 value2 = (OtherPlayerProfileScreen.GClass3883.GDelegate85)Delegate.Remove(gdelegate2, value);
						gdelegate = Interlocked.CompareExchange<OtherPlayerProfileScreen.GClass3883.GDelegate85>(ref this.gdelegate85_0, value2, gdelegate2);
					}
					while (gdelegate != gdelegate2);
				}
			}

			// Token: 0x17003440 RID: 13376
			// (get) Token: 0x06014E37 RID: 85559 RVA: 0x0025AD63 File Offset: 0x00258F63
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.OtherPlayerProfile;
				}
			}

			// Token: 0x17003441 RID: 13377
			// (get) Token: 0x06014E38 RID: 85560 RVA: 0x0025AD67 File Offset: 0x00258F67
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.LastState;
				}
			}

			// Token: 0x06014E39 RID: 85561 RVA: 0x0025AD6A File Offset: 0x00258F6A
			public GClass3883(GClass1416 profile, InventoryController inventoryController, EItemViewType viewType, ISession session)
			{
				this.Profile = profile;
				this.InventoryController = inventoryController;
				this.ViewType = viewType;
				this.Session = session;
			}

			// Token: 0x06014E3A RID: 85562 RVA: 0x0025AD8F File Offset: 0x00258F8F
			public override void CloseAction(bool moveForward)
			{
				OtherPlayerProfileScreen.GClass3883.GDelegate85 gdelegate = this.gdelegate85_0;
				if (gdelegate != null)
				{
					gdelegate(moveForward);
				}
				base.CloseAction(moveForward);
			}

			// Token: 0x04011960 RID: 72032
			public readonly GClass1416 Profile;

			// Token: 0x04011961 RID: 72033
			public readonly InventoryController InventoryController;

			// Token: 0x04011962 RID: 72034
			public readonly EItemViewType ViewType;

			// Token: 0x04011963 RID: 72035
			public readonly ISession Session;

			// Token: 0x04011964 RID: 72036
			[CompilerGenerated]
			private OtherPlayerProfileScreen.GClass3883.GDelegate85 gdelegate85_0;

			// Token: 0x02003ACF RID: 15055
			// (Invoke) Token: 0x060161E0 RID: 90592
			public delegate void GDelegate85(bool moveForward);
		}

		// Token: 0x02003548 RID: 13640
		[CompilerGenerated]
		[Serializable]
		public class Class2981
		{
			// Token: 0x06014E3D RID: 85565 RVA: 0x0025ADBE File Offset: 0x00258FBE
			public bool method_0(Item item)
			{
				return !(item is Weapon);
			}

			// Token: 0x06014E3E RID: 85566 RVA: 0x0025ADCC File Offset: 0x00258FCC
			public float method_1(GClass4061 a)
			{
				return a.GlobalProgress;
			}

			// Token: 0x04011965 RID: 72037
			public static readonly OtherPlayerProfileScreen.Class2981 class2981_0 = new OtherPlayerProfileScreen.Class2981();

			// Token: 0x04011966 RID: 72038
			public static Func<Item, bool> func_0;

			// Token: 0x04011967 RID: 72039
			public static Func<GClass4061, float> func_1;
		}

		// Token: 0x02003549 RID: 13641
		[CompilerGenerated]
		public class Class2982
		{
			// Token: 0x06014E40 RID: 85568 RVA: 0x00700808 File Offset: 0x006FEA08
			public ItemView method_0(Item item)
			{
				return ItemUiContext.Instance.CreateSlotItemView(item, new GClass3454(this.otherPlayerProfileScreen_0.gclass1416_0.FavoriteItems, this.otherPlayerProfileScreen_0.eitemViewType_0), this.itemController, this.itemController, this.otherPlayerProfileScreen_0.gclass1416_0.Skills);
			}

			// Token: 0x06014E41 RID: 85569 RVA: 0x0025ADDC File Offset: 0x00258FDC
			public void method_1(Item item, ItemView itemView)
			{
				itemView.IconScale = new Vector2?(this.container.cellSize);
			}

			// Token: 0x04011968 RID: 72040
			public OtherPlayerProfileScreen otherPlayerProfileScreen_0;

			// Token: 0x04011969 RID: 72041
			public TraderControllerClass itemController;

			// Token: 0x0401196A RID: 72042
			public GridLayoutGroup container;
		}

		// Token: 0x0200354A RID: 13642
		[CompilerGenerated]
		public class Class2983
		{
			// Token: 0x06014E43 RID: 85571 RVA: 0x0025ADFC File Offset: 0x00258FFC
			public bool method_0(GClass4061 a)
			{
				return a.Id == this.unlockedAchievement.Key;
			}

			// Token: 0x0401196B RID: 72043
			public KeyValuePair<MongoID, int> unlockedAchievement;
		}

		// Token: 0x0200354B RID: 13643
		[CompilerGenerated]
		public class Class2984
		{
			// Token: 0x06014E45 RID: 85573 RVA: 0x0025AE21 File Offset: 0x00259021
			public void method_0(PointerEventData e)
			{
				this.otherPlayerProfileScreen_0.ShowAchievementTooltip(e, this.template);
			}

			// Token: 0x0401196C RID: 72044
			public GClass4061 template;

			// Token: 0x0401196D RID: 72045
			public OtherPlayerProfileScreen otherPlayerProfileScreen_0;
		}
	}
}
