using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F12 RID: 7954
	public class TacticalClothingView : ServiceView
	{
		// Token: 0x1700292C RID: 10540
		// (get) Token: 0x0600F4C2 RID: 62658 RVA: 0x0021CBB5 File Offset: 0x0021ADB5
		public Profile Profile_0
		{
			get
			{
				if (!this.bool_1)
				{
					return this.profile_1;
				}
				return this.profile_2;
			}
		}

		// Token: 0x1700292D RID: 10541
		// (get) Token: 0x0600F4C3 RID: 62659 RVA: 0x0021CBCC File Offset: 0x0021ADCC
		public Task Task_0
		{
			get
			{
				return this.task_0 ?? Task.CompletedTask;
			}
		}

		// Token: 0x0600F4C4 RID: 62660 RVA: 0x005E54D4 File Offset: 0x005E36D4
		public override void Show(TraderClass trader, Profile profile, InventoryController inventoryController, HealthControllerClass healthController, QuestBookClass quests, GClass1638 achievements, ItemUiContext context, ISession session)
		{
			this.profile_0 = profile;
			this.inventoryController_0 = inventoryController;
			this.stashGridClass = inventoryController.Inventory.Stash.Grid;
			this.traderClass = trader;
			this.questBookClass = quests;
			this.gclass1638_0 = achievements;
			this.customizationSolverClass = Singleton<CustomizationSolverClass>.Instance;
			this.itemUiContext_0 = context;
			base.ShowGameObject();
			this._servicesListView.Show(this.traderClass, this.profile_0, this.inventoryController_0, healthController, this.questBookClass, this.itemUiContext_0, session);
			this.UI.AddDisposable(new Action(this._servicesListView.Close));
			this._sideTitle.text = profile.Info.Side.ToString().Localized(null);
			this.method_5(trader);
			this.bool_1 = false;
			CompleteProfileDescriptorClass descriptor = new CompleteProfileDescriptorClass
			{
				Customization = profile.Customization,
				Info = new ProfileInfoClass(profile.Info),
				Inventory = new EFTInventoryClass(profile.Inventory, GClass2240.Instance)
			};
			this.profile_2 = new Profile(descriptor);
			this.profile_1 = new Profile(descriptor);
			foreach (Slot slot in this.profile_1.Inventory.Equipment.Slots)
			{
				if (slot.ContainedItem != null && !(slot.ContainedItem is Weapon) && !slot.Locked)
				{
					GStruct154<GClass3413> gstruct = slot.RemoveItem(false);
					if (gstruct.Failed)
					{
						Debug.LogError(gstruct.Error);
					}
				}
			}
			this.method_4();
			this.UI.AddDisposable<PlayerModelView>(this._playerModelView);
			this.inventoryController_0.AddItemEvent += this.method_2;
			this.inventoryController_0.RemoveItemEvent += this.method_1;
			this.inventoryController_0.RefreshItemEvent += this.method_0;
			this.method_3();
			this._previewHoverArea.Init(new Action<PointerEventData>(this.method_23), new Action<PointerEventData>(this.method_24));
		}

		// Token: 0x0600F4C5 RID: 62661 RVA: 0x0021CBDD File Offset: 0x0021ADDD
		public void method_0(GEventArgs18 obj)
		{
			this.method_3();
		}

		// Token: 0x0600F4C6 RID: 62662 RVA: 0x0021CBE5 File Offset: 0x0021ADE5
		public void method_1(GEventArgs3 obj)
		{
			if (obj.Status == CommandStatus.Succeed)
			{
				this.method_3();
			}
		}

		// Token: 0x0600F4C7 RID: 62663 RVA: 0x0021CBF6 File Offset: 0x0021ADF6
		public void method_2(GEventArgs2 obj)
		{
			if (obj.Status == CommandStatus.Succeed)
			{
				this.method_3();
			}
		}

		// Token: 0x0600F4C8 RID: 62664 RVA: 0x0021CC07 File Offset: 0x0021AE07
		public void method_3()
		{
			this.list_0 = this.stashGridClass.ContainedItems.SelectMany(new Func<KeyValuePair<Item, LocationInGrid>, IEnumerable<Item>>(TacticalClothingView.Class3110.class3110_0.method_0)).ToList<Item>();
		}

		// Token: 0x0600F4C9 RID: 62665 RVA: 0x0021CC43 File Offset: 0x0021AE43
		public override bool CheckAvailable(TraderClass trader)
		{
			return trader.Settings.CustomizationSeller;
		}

		// Token: 0x0600F4CA RID: 62666 RVA: 0x005E56F8 File Offset: 0x005E38F8
		public void method_4()
		{
			TacticalClothingView.Class3111 @class = new TacticalClothingView.Class3111();
			@class.tacticalClothingView_0 = this;
			@class.showPreviewSource = new TaskCompletionSource<bool>();
			this.task_0 = @class.showPreviewSource.Task;
			this._playerModelView.Show(this.Profile_0, null, new Action(@class.method_0), 0f, null, true).HandleExceptions();
		}

		// Token: 0x0600F4CB RID: 62667 RVA: 0x005E5760 File Offset: 0x005E3960
		public void method_5(TraderClass trader)
		{
			TacticalClothingView.Struct1141 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.tacticalClothingView_0 = this;
			@struct.trader = trader;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<TacticalClothingView.Struct1141>(ref @struct);
		}

		// Token: 0x0600F4CC RID: 62668 RVA: 0x005E57A0 File Offset: 0x005E39A0
		public void method_6(IEnumerable<string> clothing, int requestIndex)
		{
			TacticalClothingView.Class3112 @class = new TacticalClothingView.Class3112();
			@class.requestIndex = requestIndex;
			@class.tacticalClothingView_0 = this;
			this.gclass1661_0 = Singleton<IEasyAssets>.Instance.Retain(clothing, null, default(CancellationToken));
			Singleton<GClass925>.Instance.Begin();
			this.list_1 = new List<ClothingItem>();
			GClass1857.WaitForAllBundles(this.gclass1661_0, new Action(@class.method_0), default(CancellationToken), null);
		}

		// Token: 0x0600F4CD RID: 62669 RVA: 0x005E5814 File Offset: 0x005E3A14
		public void method_7(ClothingItem.ClothingOfferClass offer, ClothingItem bodyPartView, EBodyModelPart bodyPart, string bundlePath)
		{
			TacticalClothingView.Class3114 @class = new TacticalClothingView.Class3114();
			@class.tacticalClothingView_0 = this;
			@class.bodyPart = bodyPart;
			bodyPartView.Init(new Action<ClothingItem>(@class.method_0), new Action<ClothingItem>(@class.method_1), offer, this.profile_0, this.traderClass.Info, this.questBookClass, this.gclass1638_0, this.stashGridClass);
			this.list_1.Add(bodyPartView);
			bodyPartView.SetItemState(this.method_8(bodyPartView));
			if (!(offer.Clothing.Prefab.path == bundlePath))
			{
				return;
			}
			this.dictionary_1[@class.bodyPart] = bodyPartView;
			this.dictionary_0[@class.bodyPart] = bodyPartView;
			this.method_13(bodyPartView);
			if (@class.bodyPart == EBodyModelPart.Body)
			{
				this.gclass3682_0 = offer.Suite;
				return;
			}
			this.gclass3682_1 = offer.Suite;
		}

		// Token: 0x0600F4CE RID: 62670 RVA: 0x005E58F8 File Offset: 0x005E3AF8
		public ClothingItem.EClothingItemState method_8(ClothingItem clothingItem)
		{
			bool flag = this.customizationSolverClass.IsCustomizationAvailable(clothingItem.Offer.Suite.Id);
			ClothingItem.EClothingItemState result = ClothingItem.EClothingItemState.Locked;
			ClothingItem x;
			if (this.dictionary_1.TryGetValue(clothingItem.Offer.Clothing.BodyPart, out x) && x == clothingItem)
			{
				return ClothingItem.EClothingItemState.Selected;
			}
			if (this.method_14(clothingItem.Offer))
			{
				result = ClothingItem.EClothingItemState.PurchaseAvailable;
			}
			if (flag)
			{
				result = ClothingItem.EClothingItemState.Purchased;
			}
			return result;
		}

		// Token: 0x0600F4CF RID: 62671 RVA: 0x005E5964 File Offset: 0x005E3B64
		public bool method_9(ClothingItem clothingItem)
		{
			ClothingItem x;
			this.dictionary_0.TryGetValue(clothingItem.Offer.Clothing.BodyPart, out x);
			ClothingItem y;
			this.dictionary_1.TryGetValue(clothingItem.Offer.Clothing.BodyPart, out y);
			return (x == y && x == clothingItem) || x == clothingItem;
		}

		// Token: 0x0600F4D0 RID: 62672 RVA: 0x005E59D0 File Offset: 0x005E3BD0
		public Task method_10(EBodyModelPart bodyPart, ClothingItem clothing)
		{
			TacticalClothingView.Struct1139 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tacticalClothingView_0 = this;
			@struct.bodyPart = bodyPart;
			@struct.clothing = clothing;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TacticalClothingView.Struct1139>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F4D1 RID: 62673 RVA: 0x005E5A24 File Offset: 0x005E3C24
		public void method_11(ClothingItem clothing)
		{
			TacticalClothingView.Class3115 @class = new TacticalClothingView.Class3115();
			@class.clothing = clothing;
			@class.tacticalClothingView_0 = this;
			CustomizationOffer offer = @class.clothing.Offer.Offer;
			@class.reqItems = new List<GClass1433>();
			ItemRequirements[] itemRequirements = offer.Requirements.itemRequirements;
			int i = 0;
			while (i < itemRequirements.Length)
			{
				TacticalClothingView.Class3116 class2 = new TacticalClothingView.Class3116();
				class2.itemRequirement = itemRequirements[i];
				IEnumerable<Item> enumerable = this.list_0.Where(new Func<Item, bool>(class2.method_0));
				float num = class2.itemRequirement.count;
				using (IEnumerator<Item> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Item item = enumerator.Current;
						StackableItemItemClass stackableItemItemClass = item as StackableItemItemClass;
						int num2 = (stackableItemItemClass != null) ? ((int)Mathf.Min((float)stackableItemItemClass.StackObjectsCount, num)) : 1;
						GClass1433 item2 = new GClass1433(item, num2);
						@class.reqItems.Add(item2);
						num -= (float)num2;
						if (num <= 0f)
						{
							break;
						}
					}
					goto IL_F3;
				}
				IL_EA:
				i++;
				continue;
				IL_F3:
				if (num > 0f)
				{
					Debug.LogError("Not enough items");
					return;
				}
				goto IL_EA;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.TacticalClothingBuy);
			this.traderClass.BuyWear(@class.clothing.Offer.Offer.Id, @class.reqItems, new Callback(@class.method_0));
			@class.clothing.SetLock(false);
			@class.method_1();
		}

		// Token: 0x0600F4D2 RID: 62674 RVA: 0x005E5B9C File Offset: 0x005E3D9C
		public void method_12()
		{
			foreach (ClothingItem view in this.list_1)
			{
				this.method_13(view);
			}
		}

		// Token: 0x0600F4D3 RID: 62675 RVA: 0x0021CC50 File Offset: 0x0021AE50
		public void method_13(ClothingItem view)
		{
			view.SetItemState(this.method_8(view));
			view.SetPreviewState(this.method_9(view));
		}

		// Token: 0x0600F4D4 RID: 62676 RVA: 0x005E5BF0 File Offset: 0x005E3DF0
		public bool method_14(ClothingItem.ClothingOfferClass offer)
		{
			if (this.profile_0.Info.Level < offer.Offer.Requirements.profileLevel)
			{
				return false;
			}
			if (this.profile_0.Info.PrestigeLevel < offer.Offer.Requirements.prestigeLevel)
			{
				return false;
			}
			Profile.TraderInfo traderInfo;
			if (!this.profile_0.TradersInfo.TryGetValue(offer.Offer.Requirements.requiredTid, out traderInfo))
			{
				return false;
			}
			if (traderInfo.Standing < (double)offer.Offer.Requirements.standing)
			{
				return false;
			}
			if (traderInfo.LoyaltyLevel < offer.Offer.Requirements.loyaltyLevel)
			{
				return false;
			}
			Dictionary<ECurrencyType, int> moneySums = GClass3373.GetMoneySums(this.inventoryController_0.Inventory.Stash.ToEnumerable<StashItemClass>());
			foreach (string id in offer.Offer.Requirements.questRequirements)
			{
				QuestClass conditional = this.questBookClass.GetConditional(id);
				if (conditional == null)
				{
					return false;
				}
				if (conditional.QuestStatus != EQuestStatus.Success)
				{
					return false;
				}
			}
			foreach (string id2 in offer.Offer.Requirements.achievementRequirements)
			{
				AchievementTaskClass conditional2 = this.gclass1638_0.GetConditional(id2);
				if (conditional2 == null)
				{
					return false;
				}
				if (conditional2.QuestStatus != EQuestStatus.Success)
				{
					return false;
				}
			}
			ItemRequirements[] itemRequirements = offer.Offer.Requirements.itemRequirements;
			for (int i = 0; i < itemRequirements.Length; i++)
			{
				TacticalClothingView.Class3118 @class = new TacticalClothingView.Class3118();
				@class.requirement = itemRequirements[i];
				ECurrencyType key;
				if (!GClass3130.TryGetCurrencyType(@class.requirement._tpl, out key))
				{
					if ((float)this.inventoryController_0.Inventory.Stash.Grid.ContainedItems.Keys.Count(new Func<Item, bool>(@class.method_0)) < @class.requirement.count)
					{
						return false;
					}
				}
				else
				{
					int num = moneySums[key];
					if (@class.requirement.count > (float)num)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x0600F4D5 RID: 62677 RVA: 0x005E5E14 File Offset: 0x005E4014
		public Task method_15(EBodyModelPart bodyPart, ClothingItem clothing)
		{
			TacticalClothingView.Struct1138 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.tacticalClothingView_0 = this;
			@struct.bodyPart = bodyPart;
			@struct.clothing = clothing;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TacticalClothingView.Struct1138>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F4D6 RID: 62678 RVA: 0x005E5E68 File Offset: 0x005E4068
		public bool method_16(IReadOnlyDictionary<EBodyModelPart, ClothingItem> views, EBodyModelPart bodyPart, ClothingItem newClothingItem)
		{
			ClothingItem clothingItem;
			views.TryGetValue(bodyPart, out clothingItem);
			if (!(clothingItem == null) && !(clothingItem == newClothingItem))
			{
				this.method_13(clothingItem);
				return true;
			}
			return false;
		}

		// Token: 0x0600F4D7 RID: 62679 RVA: 0x005E5E9C File Offset: 0x005E409C
		public void method_17(EBodyModelPart bodyPart, ClothingItem item)
		{
			TacticalClothingView.Struct1140 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.tacticalClothingView_0 = this;
			@struct.bodyPart = bodyPart;
			@struct.item = item;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<TacticalClothingView.Struct1140>(ref @struct);
		}

		// Token: 0x0600F4D8 RID: 62680 RVA: 0x0021CC6C File Offset: 0x0021AE6C
		public void method_18()
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.TacticalClothingApply);
		}

		// Token: 0x0600F4D9 RID: 62681 RVA: 0x0021CC7A File Offset: 0x0021AE7A
		public void Update()
		{
			if (Input.GetKeyDown(KeyCode.Mouse1) && this.bool_0)
			{
				this.bool_1 = !this.bool_1;
				this.method_20();
			}
		}

		// Token: 0x0600F4DA RID: 62682 RVA: 0x0021CCA5 File Offset: 0x0021AEA5
		public void method_19(EBodyModelPart bodyPart, string customizationId)
		{
			this.profile_2.Customization[bodyPart] = customizationId;
			this.profile_1.Customization[bodyPart] = customizationId;
			this.method_20();
		}

		// Token: 0x0600F4DB RID: 62683 RVA: 0x0021CCDB File Offset: 0x0021AEDB
		public void method_20()
		{
			this._playerModelView.Close();
			this.method_4();
		}

		// Token: 0x0600F4DC RID: 62684 RVA: 0x0021CCEE File Offset: 0x0021AEEE
		public void method_21(PointerEventData pointerData)
		{
			Task task = this.task_0;
			if (task != null && task.IsCompleted && pointerData.button == PointerEventData.InputButton.Left)
			{
				this._rotator.Rotate(pointerData.delta.x);
			}
		}

		// Token: 0x0600F4DD RID: 62685 RVA: 0x005E5EE4 File Offset: 0x005E40E4
		public void method_22()
		{
			int num = 0;
			ClothingItem clothingItem;
			if (this.dictionary_1.TryGetValue(EBodyModelPart.Body, out clothingItem) && this.gclass3682_0 != clothingItem.Offer.Suite)
			{
				num++;
			}
			else
			{
				clothingItem = null;
			}
			ClothingItem clothingItem2;
			if (this.dictionary_1.TryGetValue(EBodyModelPart.Feet, out clothingItem2) && this.gclass3682_1 != clothingItem2.Offer.Suite)
			{
				num++;
			}
			else
			{
				clothingItem2 = null;
			}
			if (num == 0)
			{
				return;
			}
			GClass3682[] array = new GClass3682[num];
			int num2 = 0;
			if (clothingItem != null)
			{
				array[num2] = clothingItem.Offer.Suite;
				num2++;
			}
			if (clothingItem2 != null)
			{
				array[num2] = clothingItem2.Offer.Suite;
			}
			this.traderClass.ApplyWear(array).HandleExceptions();
		}

		// Token: 0x0600F4DE RID: 62686 RVA: 0x005E5FA0 File Offset: 0x005E41A0
		public override void Close()
		{
			GClass3834 gclass = this.gclass3834_0;
			if (gclass != null)
			{
				gclass.Close();
			}
			this.method_22();
			this.inventoryController_0.AddItemEvent -= this.method_2;
			this.inventoryController_0.RemoveItemEvent -= this.method_1;
			this.inventoryController_0.RefreshItemEvent -= this.method_0;
			this.dictionary_0.Clear();
			this.dictionary_1.Clear();
			this.dictionary_2.Clear();
			Singleton<GClass925>.Instance.End();
			if (this.gclass1661_0 != null)
			{
				this.gclass1661_0.Release();
				this.gclass1661_0 = null;
			}
			this._previewHoverArea.Init(null, null);
			base.Close();
		}

		// Token: 0x0600F4E0 RID: 62688 RVA: 0x0021CD5A File Offset: 0x0021AF5A
		[CompilerGenerated]
		public void method_23(PointerEventData data)
		{
			this.bool_0 = true;
		}

		// Token: 0x0600F4E1 RID: 62689 RVA: 0x0021CD63 File Offset: 0x0021AF63
		[CompilerGenerated]
		public void method_24(PointerEventData data)
		{
			this.bool_0 = false;
		}

		// Token: 0x0400BB92 RID: 48018
		[SerializeField]
		private PlayerModelView _playerModelView;

		// Token: 0x0400BB93 RID: 48019
		[SerializeField]
		private RectTransform _upperBodyList;

		// Token: 0x0400BB94 RID: 48020
		[SerializeField]
		private RectTransform _lowerBodyList;

		// Token: 0x0400BB95 RID: 48021
		[SerializeField]
		private ClothingItem _clothingItemTemplate;

		// Token: 0x0400BB96 RID: 48022
		[SerializeField]
		private XCoordRotation _rotator;

		// Token: 0x0400BB97 RID: 48023
		[SerializeField]
		private DragTrigger _dragTrigger;

		// Token: 0x0400BB98 RID: 48024
		[SerializeField]
		private TextMeshProUGUI _sideTitle;

		// Token: 0x0400BB99 RID: 48025
		[SerializeField]
		private HoverTrigger _previewHoverArea;

		// Token: 0x0400BB9A RID: 48026
		[SerializeField]
		private ServicesListView _servicesListView;

		// Token: 0x0400BB9B RID: 48027
		private readonly Dictionary<EBodyModelPart, ClothingItem> dictionary_0 = new Dictionary<EBodyModelPart, ClothingItem>(GClass866<EBodyModelPart>.EqualityComparer);

		// Token: 0x0400BB9C RID: 48028
		private readonly Dictionary<EBodyModelPart, ClothingItem> dictionary_1 = new Dictionary<EBodyModelPart, ClothingItem>(GClass866<EBodyModelPart>.EqualityComparer);

		// Token: 0x0400BB9D RID: 48029
		private readonly Dictionary<EBodyModelPart, ClothingItem.ClothingOfferClass[]> dictionary_2 = new Dictionary<EBodyModelPart, ClothingItem.ClothingOfferClass[]>(GClass866<EBodyModelPart>.EqualityComparer);

		// Token: 0x0400BB9E RID: 48030
		private TraderClass traderClass;

		// Token: 0x0400BB9F RID: 48031
		private Profile profile_0;

		// Token: 0x0400BBA0 RID: 48032
		private InventoryController inventoryController_0;

		// Token: 0x0400BBA1 RID: 48033
		private QuestBookClass questBookClass;

		// Token: 0x0400BBA2 RID: 48034
		private GClass1638 gclass1638_0;

		// Token: 0x0400BBA3 RID: 48035
		private StashGridClass stashGridClass;

		// Token: 0x0400BBA4 RID: 48036
		private List<Item> list_0;

		// Token: 0x0400BBA5 RID: 48037
		private List<ClothingItem> list_1;

		// Token: 0x0400BBA6 RID: 48038
		private DependencyGraphClass<IEasyBundle>.GClass1661 gclass1661_0;

		// Token: 0x0400BBA7 RID: 48039
		private CustomizationSolverClass customizationSolverClass;

		// Token: 0x0400BBA8 RID: 48040
		private GClass3682 gclass3682_0;

		// Token: 0x0400BBA9 RID: 48041
		private GClass3682 gclass3682_1;

		// Token: 0x0400BBAA RID: 48042
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400BBAB RID: 48043
		private bool bool_0;

		// Token: 0x0400BBAC RID: 48044
		private int int_0;

		// Token: 0x0400BBAD RID: 48045
		private bool bool_1;

		// Token: 0x0400BBAE RID: 48046
		private Profile profile_1;

		// Token: 0x0400BBAF RID: 48047
		private Profile profile_2;

		// Token: 0x0400BBB0 RID: 48048
		private Task task_0;

		// Token: 0x0400BBB1 RID: 48049
		private GClass3834 gclass3834_0;

		// Token: 0x0200360E RID: 13838
		[CompilerGenerated]
		[Serializable]
		public class Class3110
		{
			// Token: 0x06015049 RID: 86089 RVA: 0x0025C693 File Offset: 0x0025A893
			public IEnumerable<Item> method_0(KeyValuePair<Item, LocationInGrid> x)
			{
				return x.Key.GetAllItems();
			}

			// Token: 0x0601504A RID: 86090 RVA: 0x0025C6A1 File Offset: 0x0025A8A1
			public string method_1(ClothingItem.ClothingOfferClass _)
			{
				return _.Clothing.Prefab.path;
			}

			// Token: 0x04011C0A RID: 72714
			public static readonly TacticalClothingView.Class3110 class3110_0 = new TacticalClothingView.Class3110();

			// Token: 0x04011C0B RID: 72715
			public static Func<KeyValuePair<Item, LocationInGrid>, IEnumerable<Item>> func_0;

			// Token: 0x04011C0C RID: 72716
			public static Func<ClothingItem.ClothingOfferClass, string> func_1;
		}

		// Token: 0x0200360F RID: 13839
		[CompilerGenerated]
		public class Class3111
		{
			// Token: 0x0601504C RID: 86092 RVA: 0x00707048 File Offset: 0x00705248
			public void method_0()
			{
				this.tacticalClothingView_0._rotator.Init(this.tacticalClothingView_0._playerModelView.ModelPlayerPoser.transform);
				this.tacticalClothingView_0._dragTrigger.onDrag -= this.tacticalClothingView_0.method_21;
				this.tacticalClothingView_0._dragTrigger.onDrag += this.tacticalClothingView_0.method_21;
				CompositeDisposableClass ui = this.tacticalClothingView_0.UI;
				Action destroy;
				if ((destroy = this.action_0) == null)
				{
					destroy = (this.action_0 = new Action(this.method_1));
				}
				ui.AddDisposable(destroy);
				this.showPreviewSource.SetResult(true);
			}

			// Token: 0x0601504D RID: 86093 RVA: 0x0025C6BB File Offset: 0x0025A8BB
			public void method_1()
			{
				this.tacticalClothingView_0._dragTrigger.onDrag -= this.tacticalClothingView_0.method_21;
			}

			// Token: 0x04011C0D RID: 72717
			public TacticalClothingView tacticalClothingView_0;

			// Token: 0x04011C0E RID: 72718
			public TaskCompletionSource<bool> showPreviewSource;

			// Token: 0x04011C0F RID: 72719
			public Action action_0;
		}

		// Token: 0x02003610 RID: 13840
		[CompilerGenerated]
		public class Class3112
		{
			// Token: 0x0601504F RID: 86095 RVA: 0x007070F8 File Offset: 0x007052F8
			public void method_0()
			{
				TacticalClothingView.Class3113 @class = new TacticalClothingView.Class3113();
				@class.class3112_0 = this;
				if (this.requestIndex == this.tacticalClothingView_0.int_0 && this.tacticalClothingView_0.gameObject.activeSelf && this.tacticalClothingView_0.dictionary_2.Count != 0)
				{
					@class.currentBodyPath = this.tacticalClothingView_0.customizationSolverClass.GetBundle(this.tacticalClothingView_0.profile_0.Customization[EBodyModelPart.Body]).path;
					@class.currentFeetPath = this.tacticalClothingView_0.customizationSolverClass.GetBundle(this.tacticalClothingView_0.profile_0.Customization[EBodyModelPart.Feet]).path;
					this.tacticalClothingView_0.UI.AddViewList<ClothingItem.ClothingOfferClass, ClothingItem>(this.tacticalClothingView_0.dictionary_2[EBodyModelPart.Body], this.tacticalClothingView_0._clothingItemTemplate, this.tacticalClothingView_0._upperBodyList, new Action<ClothingItem.ClothingOfferClass, ClothingItem>(@class.method_0));
					this.tacticalClothingView_0.UI.AddViewList<ClothingItem.ClothingOfferClass, ClothingItem>(this.tacticalClothingView_0.dictionary_2[EBodyModelPart.Feet], this.tacticalClothingView_0._clothingItemTemplate, this.tacticalClothingView_0._lowerBodyList, new Action<ClothingItem.ClothingOfferClass, ClothingItem>(@class.method_1));
					return;
				}
			}

			// Token: 0x04011C10 RID: 72720
			public int requestIndex;

			// Token: 0x04011C11 RID: 72721
			public TacticalClothingView tacticalClothingView_0;
		}

		// Token: 0x02003611 RID: 13841
		[CompilerGenerated]
		public class Class3113
		{
			// Token: 0x06015051 RID: 86097 RVA: 0x0025C6EE File Offset: 0x0025A8EE
			public void method_0(ClothingItem.ClothingOfferClass offer, ClothingItem bodyPartView)
			{
				this.class3112_0.tacticalClothingView_0.method_7(offer, bodyPartView, EBodyModelPart.Body, this.currentBodyPath);
			}

			// Token: 0x06015052 RID: 86098 RVA: 0x0025C709 File Offset: 0x0025A909
			public void method_1(ClothingItem.ClothingOfferClass offer, ClothingItem bodyPartView)
			{
				this.class3112_0.tacticalClothingView_0.method_7(offer, bodyPartView, EBodyModelPart.Feet, this.currentFeetPath);
			}

			// Token: 0x04011C12 RID: 72722
			public string currentBodyPath;

			// Token: 0x04011C13 RID: 72723
			public string currentFeetPath;

			// Token: 0x04011C14 RID: 72724
			public TacticalClothingView.Class3112 class3112_0;
		}

		// Token: 0x02003612 RID: 13842
		[CompilerGenerated]
		public class Class3114
		{
			// Token: 0x06015054 RID: 86100 RVA: 0x0025C72C File Offset: 0x0025A92C
			public void method_0(ClothingItem item)
			{
				this.tacticalClothingView_0.method_10(this.bodyPart, item).HandleExceptions();
			}

			// Token: 0x06015055 RID: 86101 RVA: 0x0025C745 File Offset: 0x0025A945
			public void method_1(ClothingItem item)
			{
				this.tacticalClothingView_0.method_17(this.bodyPart, item);
			}

			// Token: 0x04011C15 RID: 72725
			public TacticalClothingView tacticalClothingView_0;

			// Token: 0x04011C16 RID: 72726
			public EBodyModelPart bodyPart;
		}

		// Token: 0x02003613 RID: 13843
		[CompilerGenerated]
		public class Class3115
		{
			// Token: 0x06015057 RID: 86103 RVA: 0x00707240 File Offset: 0x00705440
			public void method_0(IResult response)
			{
				if (response.Failed)
				{
					if (this.clothing != null)
					{
						this.clothing.SetLock(true);
					}
					this.tacticalClothingView_0.method_3();
				}
				else
				{
					GClass1852 gclass = new GClass1852(this.clothing.Offer.Suite.Id, ECustomizationType.Suite, ECustomizationSource.UnlockedInGame);
					this.tacticalClothingView_0.customizationSolverClass.SetAvailableCustomizations(new GClass1852[]
					{
						gclass
					}, false);
				}
				this.tacticalClothingView_0.method_12();
			}

			// Token: 0x06015058 RID: 86104 RVA: 0x007072C0 File Offset: 0x007054C0
			public void method_1()
			{
				using (List<GClass1433>.Enumerator enumerator = this.reqItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TacticalClothingView.Class3117 @class = new TacticalClothingView.Class3117();
						@class.item = enumerator.Current;
						Item item = this.tacticalClothingView_0.list_0.FirstOrDefault(new Func<Item, bool>(@class.method_0));
						if (item != null)
						{
							StackableItemItemClass stackableItemItemClass = item as StackableItemItemClass;
							if (stackableItemItemClass != null && stackableItemItemClass.StackObjectsCount > @class.item.count)
							{
								stackableItemItemClass.StackObjectsCount -= @class.item.count;
							}
							else
							{
								this.tacticalClothingView_0.list_0.Remove(item);
							}
						}
					}
				}
			}

			// Token: 0x04011C17 RID: 72727
			public ClothingItem clothing;

			// Token: 0x04011C18 RID: 72728
			public TacticalClothingView tacticalClothingView_0;

			// Token: 0x04011C19 RID: 72729
			public List<GClass1433> reqItems;
		}

		// Token: 0x02003614 RID: 13844
		[CompilerGenerated]
		public class Class3116
		{
			// Token: 0x0601505A RID: 86106 RVA: 0x0025C769 File Offset: 0x0025A969
			public bool method_0(Item x)
			{
				return x.TemplateId == this.itemRequirement._tpl;
			}

			// Token: 0x04011C1A RID: 72730
			public ItemRequirements itemRequirement;
		}

		// Token: 0x02003615 RID: 13845
		[CompilerGenerated]
		public class Class3117
		{
			// Token: 0x0601505C RID: 86108 RVA: 0x0025C78E File Offset: 0x0025A98E
			public bool method_0(Item stashItem)
			{
				return stashItem.Id == this.item.id;
			}

			// Token: 0x04011C1B RID: 72731
			public GClass1433 item;
		}

		// Token: 0x02003616 RID: 13846
		[CompilerGenerated]
		public class Class3118
		{
			// Token: 0x0601505E RID: 86110 RVA: 0x0025C7AE File Offset: 0x0025A9AE
			public bool method_0(Item x)
			{
				return x.TemplateId == this.requirement._tpl;
			}

			// Token: 0x04011C1C RID: 72732
			public ItemRequirements requirement;
		}
	}
}
