using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.WeaponModding;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E35 RID: 7733
	[UsedImplicitly]
	public class ItemSpecificationPanel : UIElement
	{
		// Token: 0x1700288D RID: 10381
		// (get) Token: 0x0600ED3B RID: 60731 RVA: 0x00216EF4 File Offset: 0x002150F4
		public bool Boolean_0
		{
			get
			{
				return !this.bool_0 || this.traderControllerClass.Examined(this.item_0);
			}
		}

		// Token: 0x1700288E RID: 10382
		// (get) Token: 0x0600ED3C RID: 60732 RVA: 0x005C4070 File Offset: 0x005C2270
		public bool Boolean_1
		{
			get
			{
				GClass3460 gclass = this.itemContextAbstractClass as GClass3460;
				if (gclass != null)
				{
					if (gclass.TradeSide == ETradingSide.Trader)
					{
						return true;
					}
				}
				return this.itemContextAbstractClass.ViewType == EItemViewType.Ragfair;
			}
		}

		// Token: 0x1700288F RID: 10383
		// (get) Token: 0x0600ED3D RID: 60733 RVA: 0x00216F11 File Offset: 0x00215111
		public string String_0
		{
			get
			{
				if (!this.Boolean_0)
				{
					return "Unknown item".Localized(null);
				}
				return Singleton<ItemFactoryClass>.Instance.BriefItemName(this.item_0, this.item_0.Name.Localized(null));
			}
		}

		// Token: 0x0600ED3E RID: 60734 RVA: 0x00216F48 File Offset: 0x00215148
		[UsedImplicitly]
		public void Awake()
		{
			this.gridLayoutGroup_0 = this._compactPanel.GetComponent<GridLayoutGroup>();
			this.layoutElement_0 = base.GetComponent<LayoutElement>();
		}

		// Token: 0x0600ED3F RID: 60735 RVA: 0x005C40A8 File Offset: 0x005C22A8
		[UsedImplicitly]
		public void Update()
		{
			float width = ((RectTransform)this._compactPanel).rect.width;
			float num = width - this.float_0;
			if (Mathf.Abs(num) > 1f)
			{
				this.float_0 = width;
				this.method_14(num);
			}
		}

		// Token: 0x0600ED40 RID: 60736 RVA: 0x005C40F4 File Offset: 0x005C22F4
		public void Show(ItemContextAbstractClass itemContext, List<MongoID> checkedChambers, TraderControllerClass itemController, CompoundItem[] playerCollections, SkillManager skills, WeaponPreviewPool weaponPreviewPool, ItemUiContext itemUiContext, ItemInfoInteractionsAbstractClass<EItemInfoButton> contextInteractions, SimpleTooltip secondaryTooltip, InventoryEquipment equipment)
		{
			ItemSpecificationPanel.Class2883 @class = new ItemSpecificationPanel.Class2883();
			@class.itemSpecificationPanel_0 = this;
			base.ShowGameObject();
			this._loader.SetActive(false);
			this.weaponPreviewPool_0 = weaponPreviewPool;
			this.weaponPreview_0 = this.weaponPreviewPool_0.GetWeaponPreview();
			this.itemContextAbstractClass = itemContext;
			this.item_0 = itemContext.Item;
			this.inventoryEquipment_0 = equipment;
			HandbookClass instance = Singleton<HandbookClass>.Instance;
			if (((instance != null) ? instance.StructuredItems : null) != null)
			{
				this.entityNodeClass = instance.StructuredItems[this.item_0.TemplateId];
			}
			this.list_0 = checkedChambers;
			this.traderControllerClass = itemController;
			this.bool_0 = contextInteractions.ExaminationRequired;
			if (Singleton<HandbookClass>.Instantiated)
			{
				this.entityNodeClass = Singleton<HandbookClass>.Instance.StructuredItems[this.item_0.TemplateId];
			}
			this.iitemOwner_0 = this.item_0.Owner;
			this.itemUiContext_0 = itemUiContext;
			this.compoundItem_0 = playerCollections;
			this.skillManager_0 = skills;
			this.simpleTooltip_0 = secondaryTooltip;
			this._cameraImage.InitCamera(this.weaponPreview_0.WeaponPreviewCamera);
			this._itemLabels.Close();
			this._itemLabels.Show(this.weaponPreview_0, true);
			if (this.iitemOwner_0 != null)
			{
				this.iitemOwner_0.RefreshItemEvent += this.method_10;
				this.iitemOwner_0.AddItemEvent += this.method_12;
				this.iitemOwner_0.RemoveItemEvent += this.method_9;
				this.UI.AddDisposable(new Action(@class.method_0));
			}
			this.traderControllerClass.ExamineEvent += this.method_11;
			this.UI.AddDisposable(new Action(@class.method_1));
			TraderControllerClass traderControllerClass = this.traderControllerClass;
			@class.inventoryController = (traderControllerClass as InventoryController);
			if (@class.inventoryController != null)
			{
				@class.inventoryController.OnChamberCheck += this.method_13;
				this.UI.AddDisposable(new Action(@class.method_2));
			}
			if (this._wishlistIcon != null)
			{
				this.gclass2067_0 = itemUiContext.WishlistManager;
				EWishlistGroup key;
				bool flag = this.gclass2067_0.IsInWishlist(this.item_0.TemplateId, true, out key);
				this._wishlistIcon.gameObject.SetActive(flag);
				this._wishlistIcon.sprite = (flag ? EFTHardSettings.Instance.StaticIcons.WishlistSprites[key] : null);
				this.gclass2067_0.OnAddInWishlist += this.method_23;
				this.gclass2067_0.OnRemoveFromWishlist += this.method_24;
				this.gclass2067_0.OnChangeGroup += this.method_25;
			}
			this.method_7();
			this.weaponPreview_0.ResetRotator(-1.5f);
			this.method_1();
			this.method_0();
			this.method_4(contextInteractions);
		}

		// Token: 0x0600ED41 RID: 60737 RVA: 0x00216F67 File Offset: 0x00215167
		public void method_0()
		{
			this._itemLabels.method_0(this.String_0);
		}

		// Token: 0x0600ED42 RID: 60738 RVA: 0x005C43F0 File Offset: 0x005C25F0
		public void method_1()
		{
			ItemSpecificationPanel.Class2884 @class = new ItemSpecificationPanel.Class2884();
			@class.itemSpecificationPanel_0 = this;
			this._modsScrollBar.value = 0f;
			string separator = " > ";
			EntityNodeClass entityNodeClass = this.entityNodeClass;
			string[] value;
			if (entityNodeClass != null)
			{
				if ((value = entityNodeClass.Category.Select(new Func<string, string>(ItemSpecificationPanel.Class2882.class2882_0.method_0)).ToArray<string>()) != null)
				{
					goto IL_67;
				}
			}
			value = new string[0];
			IL_67:
			string text = string.Join(separator, value);
			Weapon weapon = this.item_0 as Weapon;
			CompoundItem compoundItem = this.item_0 as CompoundItem;
			bool flag = ((compoundItem != null && (compoundItem.Slots.Length != 0 || (weapon != null && weapon.Chambers.Length != 0))) || this.item_0 is LauncherItemClass) & !(this.item_0 is RocketLauncherItemClass);
			this._itemLabels.method_1(this.Boolean_0 ? text : "?", false);
			this._itemLabels.method_2(this.Boolean_0 ? this.item_0.Description.Localized(null) : string.Empty);
			this._itemLabels.method_3((this.Boolean_1 ? this.item_0.GetSingleItemWeightString() : this.item_0.GetTruncatedWeightString()) + " kg".Localized(null));
			this._examineCharacteristicPanel.Show(this.item_0, this.traderControllerClass);
			this.method_5();
			this._modsPanel.gameObject.SetActive(flag);
			this._masteringBg.gameObject.SetActive(weapon != null);
			this._masteringPanel.gameObject.SetActive(weapon != null);
			this.method_2();
			this._charMastering.Dispose();
			this._charDurability.Dispose();
			if (weapon != null && this.skillManager_0 != null)
			{
				@class.mastered = this.skillManager_0.GetMastering(weapon.TemplateId);
				GClass3378 gclass = new GClass3378(EItemAttributeId.Mastering);
				string format = "WEAPON MASTERING (0{0})";
				MasterSkillClass mastered = @class.mastered;
				gclass.Name = string.Format(format, (mastered != null) ? (mastered.Level + 1) : 1);
				GClass3378 gclass2 = gclass;
				MasteringCharacteristicPanel masteringCharacteristicPanel = this._charMastering as MasteringCharacteristicPanel;
				if (@class.mastered != null)
				{
					gclass2.Base = new Func<float>(@class.method_0);
					if (masteringCharacteristicPanel != null)
					{
						masteringCharacteristicPanel.MaxVal = @class.mastered.LevelingThreshold;
						gclass2.Range = new Vector2(0f, (float)@class.mastered.LevelingThreshold);
					}
				}
				else
				{
					gclass2.Base = new Func<float>(ItemSpecificationPanel.Class2882.class2882_0.method_1);
					if (masteringCharacteristicPanel != null)
					{
						gclass2.Range = new Vector2(0f, (float)masteringCharacteristicPanel.MaxVal);
					}
				}
				this.UI.AddDisposable<CharacteristicPanel>(this._charMastering);
				this._charMastering.Show(gclass2, this.simpleTooltip_0, this.Boolean_0, 100);
				this._charMastering.SetValues();
				TMP_Text masteringText = this._masteringText;
				string format2 = "0{0}";
				MasterSkillClass mastered2 = @class.mastered;
				masteringText.text = string.Format(format2, (mastered2 != null) ? (mastered2.Level + 1) : 1);
				this.UI.AddDisposable<CharacteristicPanel>(this._charDurability);
				this._charDurability.Show(weapon.Attributes.Find(new Predicate<ItemAttributeClass>(ItemSpecificationPanel.Class2882.class2882_0.method_2)), this.simpleTooltip_0, this.Boolean_0, weapon.Repairable.TemplateDurability);
				weapon.UpdateAttributes();
				this._charDurability.gameObject.SetActive(this.Boolean_0);
				this._charMastering.gameObject.SetActive(this.Boolean_0);
			}
			if (flag)
			{
				this.method_8();
				this.method_17(compoundItem);
				Vector3 localPosition = this._modsContainer.localPosition;
				localPosition = new Vector3(0f, localPosition.y, localPosition.z);
				this._modsContainer.localPosition = localPosition;
			}
			this._examineCharacteristicPanel.gameObject.SetActive(!this.Boolean_0);
			this._cameraImage.SetRawImageColor(this.Boolean_0 ? Color.white : new Color32(0, 0, 0, byte.MaxValue));
		}

		// Token: 0x0600ED43 RID: 60739 RVA: 0x005C4844 File Offset: 0x005C2A44
		public void method_2()
		{
			if (this._questItemViewPanel != null)
			{
				InventoryController inventoryController = this.traderControllerClass as InventoryController;
				if (inventoryController != null)
				{
					Profile profile = inventoryController.Profile as Profile;
					if (profile != null)
					{
						this._questItemViewPanel.Show(profile, this.item_0, (this.itemUiContext_0 != null) ? this.itemUiContext_0.Tooltip : null);
					}
				}
			}
		}

		// Token: 0x0600ED44 RID: 60740 RVA: 0x005C48AC File Offset: 0x005C2AAC
		public void method_3(object sender, EventArgs e)
		{
			CompactCharacteristicPanel compactCharacteristicPanel = sender as CompactCharacteristicPanel;
			if (compactCharacteristicPanel == null)
			{
				return;
			}
			compactCharacteristicPanel.OnTextWidthCalculated -= this.method_3;
			this.method_14(0f);
		}

		// Token: 0x0600ED45 RID: 60741 RVA: 0x00216F7A File Offset: 0x0021517A
		public void method_4([CanBeNull] ItemInfoInteractionsAbstractClass<EItemInfoButton> contextInteractions)
		{
			this._interactionButtonsContainer.SubMenuContainer = base.transform;
			this._interactionButtonsContainer.Show<EItemInfoButton>(contextInteractions, null, new List<EItemInfoButton>
			{
				EItemInfoButton.Inspect
			}, this.item_0, null, false);
		}

		// Token: 0x0600ED46 RID: 60742 RVA: 0x005C48E8 File Offset: 0x005C2AE8
		public void method_5()
		{
			ItemSpecificationPanel.Class2885 @class = new ItemSpecificationPanel.Class2885();
			@class.itemSpecificationPanel_0 = this;
			GClass3822<ItemAttributeClass, CharacteristicPanel> gclass = this.gclass3822_1;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			GClass3822<ItemAttributeClass, CompactCharacteristicPanel> gclass2 = this.gclass3822_0;
			if (gclass2 != null)
			{
				gclass2.Dispose();
			}
			GClass3822<ItemAttributeClass, CompactCharacteristicDropdownPanel> gclass3 = this.gclass3822_2;
			if (gclass3 != null)
			{
				gclass3.Dispose();
			}
			List<ItemAttributeClass> items = this.item_0.Attributes.Where(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2882.class2882_0.method_3)).ToList<ItemAttributeClass>();
			List<ItemAttributeClass> list = this.item_0.Attributes.Where(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2882.class2882_0.method_4)).ToList<ItemAttributeClass>();
			List<ItemAttributeClass> list2 = this.item_0.Attributes.Where(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2882.class2882_0.method_5)).ToList<ItemAttributeClass>();
			ArmorComponent[] source = this.item_0.GetItemComponentsInChildren(true).Where(new Func<ArmorComponent, bool>(ItemSpecificationPanel.Class2882.class2882_0.method_6)).ToArray<ArmorComponent>();
			if (source.Any<ArmorComponent>())
			{
				ItemSpecificationPanel.Class2886 class2 = new ItemSpecificationPanel.Class2886();
				class2.maxDurability = source.Sum(new Func<ArmorComponent, float>(ItemSpecificationPanel.Class2882.class2882_0.method_7));
				List<ItemAttributeClass> list3 = list;
				int index = 0;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.ArmorPoints);
				itemAttributeClass.Name = EItemAttributeId.ArmorPoints.GetName();
				itemAttributeClass.Base = new Func<float>(class2.method_0);
				itemAttributeClass.StringValue = new Func<string>(class2.method_1);
				itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(ItemSpecificationPanel.Class2882.class2882_0.method_8);
				list3.Insert(index, itemAttributeClass);
			}
			Mod mod = this.item_0 as Mod;
			if (mod != null)
			{
				ItemSpecificationPanel.Class2887 class3 = new ItemSpecificationPanel.Class2887();
				Weapon[] source2 = mod.GetSuitableWeapons(this.compoundItem_0).ToArray<Weapon>();
				class3.weaponNames = source2.Select(new Func<Weapon, string>(ItemSpecificationPanel.Class2882.class2882_0.method_9)).ToArray<string>();
				List<ItemAttributeClass> list4 = list2;
				ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.CompatibleWith);
				itemAttributeClass2.IsTextValueDisplayable = false;
				itemAttributeClass2.Name = EItemAttributeId.CompatibleWith.GetName();
				itemAttributeClass2.StringValue = new Func<string>(class3.method_0);
				itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(ItemSpecificationPanel.Class2882.class2882_0.method_10);
				list4.Add(itemAttributeClass2);
			}
			Item item = this.item_0;
			@class.armorPlate = (item as ArmorPlateItemClass);
			if (@class.armorPlate != null)
			{
				List<ItemAttributeClass> list5 = list2;
				ItemAttributeClass itemAttributeClass3 = new ItemAttributeClass(EItemAttributeId.CompatibleWithArmor);
				itemAttributeClass3.IsTextValueDisplayable = false;
				itemAttributeClass3.Name = EItemAttributeId.CompatibleWithArmor.GetName();
				itemAttributeClass3.StringValue = new Func<string>(@class.method_0);
				itemAttributeClass3.DisplayType = new Func<EItemAttributeDisplayType>(ItemSpecificationPanel.Class2882.class2882_0.method_11);
				list5.Add(itemAttributeClass3);
			}
			this.gclass3822_1 = new GClass3822<ItemAttributeClass, CharacteristicPanel>(items, this._charPanelTemplate, this._charPanelContainer, new Action<ItemAttributeClass, CharacteristicPanel>(@class.method_1));
			this.gclass3822_0 = new GClass3822<ItemAttributeClass, CompactCharacteristicPanel>(list, this._compactCharTemplate, this._compactPanel, new Action<ItemAttributeClass, CompactCharacteristicPanel>(@class.method_2));
			this.gclass3822_2 = new GClass3822<ItemAttributeClass, CompactCharacteristicDropdownPanel>(list2, this._compactCharDropdownTemplate, this._compactPanel, new Action<ItemAttributeClass, CompactCharacteristicDropdownPanel>(@class.method_3));
			if (this.gclass3822_0.Any())
			{
				this.gclass3822_0.Last().Value.OnTextWidthCalculated += this.method_3;
			}
			this.method_14(0f);
			this.method_6(null);
		}

		// Token: 0x0600ED47 RID: 60743 RVA: 0x005C4CA0 File Offset: 0x005C2EA0
		public void method_6(Item compareItem)
		{
			List<ItemAttributeClass> list;
			if (compareItem == null)
			{
				list = null;
			}
			else
			{
				list = compareItem.Attributes.Where(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2882.class2882_0.method_12)).ToList<ItemAttributeClass>();
			}
			List<ItemAttributeClass> changedList = list;
			List<ItemAttributeClass> list2;
			if (compareItem == null)
			{
				list2 = null;
			}
			else
			{
				list2 = compareItem.Attributes.Where(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2882.class2882_0.method_13)).ToList<ItemAttributeClass>();
			}
			List<ItemAttributeClass> changedList2 = list2;
			List<ItemAttributeClass> list3;
			if (compareItem == null)
			{
				list3 = null;
			}
			else
			{
				list3 = compareItem.Attributes.Where(new Func<ItemAttributeClass, bool>(ItemSpecificationPanel.Class2882.class2882_0.method_14)).ToList<ItemAttributeClass>();
			}
			List<ItemAttributeClass> changedList3 = list3;
			ItemSpecificationPanel.smethod_1<CharacteristicPanel>(this.gclass3822_1, changedList);
			ItemSpecificationPanel.smethod_1<CompactCharacteristicPanel>(this.gclass3822_0, changedList2);
			ItemSpecificationPanel.smethod_1<CompactCharacteristicDropdownPanel>(this.gclass3822_2, changedList3);
			Weapon weapon = compareItem as Weapon;
			if (weapon != null)
			{
				this._charDurability.CompareWith(weapon.Attributes.Find(new Predicate<ItemAttributeClass>(ItemSpecificationPanel.Class2882.class2882_0.method_15)));
				return;
			}
			if (compareItem == null)
			{
				this._charDurability.CompareWith(null);
			}
		}

		// Token: 0x0600ED48 RID: 60744 RVA: 0x005C4DC4 File Offset: 0x005C2FC4
		public void method_7()
		{
			this.weaponPreview_0.SetupItemPreview(this.item_0, new Action(this.method_27), new Action(this.method_28), null, true, null, false);
		}

		// Token: 0x0600ED49 RID: 60745 RVA: 0x005C4E08 File Offset: 0x005C3008
		public void method_8()
		{
			this.compositeDisposableClass.Dispose();
			for (int i = this._modsContainer.childCount - 1; i >= 0; i--)
			{
				Transform child = this._modsContainer.GetChild(i);
				child.GetComponent<SlotView>().Close();
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
			this.method_18();
		}

		// Token: 0x0600ED4A RID: 60746 RVA: 0x005C4E60 File Offset: 0x005C3060
		public static string smethod_0(Item item)
		{
			Item parentItem = item.Parent.Container.ParentItem;
			string result;
			if (parentItem is StashItemClass)
			{
				result = "Stash".Localized(null);
			}
			else if (parentItem is InventoryEquipment)
			{
				result = "Equipped".Localized(null);
			}
			else if (parentItem.IsContainer)
			{
				result = "In equipment".Localized(null);
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0600ED4B RID: 60747 RVA: 0x00216FAE File Offset: 0x002151AE
		public void method_9(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.method_26(eventArgs.From))
			{
				this.method_15();
				this.method_16(eventArgs.From);
				this.method_0();
				return;
			}
		}

		// Token: 0x0600ED4C RID: 60748 RVA: 0x00216FE1 File Offset: 0x002151E1
		public void method_10(GEventArgs18 eventArgs)
		{
			if ((this.item_0 is MagazineItemClass && eventArgs.Item == this.item_0) || this.item_0.GetAllParentItems(true).Contains(eventArgs.Item))
			{
				this.method_15();
			}
		}

		// Token: 0x0600ED4D RID: 60749 RVA: 0x005C4EC8 File Offset: 0x005C30C8
		public void method_11(GEventArgs6 eventArgs)
		{
			if (eventArgs.Item.TemplateId == this.item_0.TemplateId && eventArgs.Status == CommandStatus.Succeed)
			{
				this.method_1();
				this._cameraImage.SetRawImageColor(Color.white);
			}
			this._examineCharacteristicPanel.Show(this.item_0, this.traderControllerClass);
			this.method_0();
		}

		// Token: 0x0600ED4E RID: 60750 RVA: 0x0021701D File Offset: 0x0021521D
		public void method_12(GEventArgs2 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.method_26(eventArgs.To))
			{
				this.method_15();
				this.method_16(eventArgs.To);
				this.method_0();
				return;
			}
		}

		// Token: 0x0600ED4F RID: 60751 RVA: 0x00217050 File Offset: 0x00215250
		public void method_13(Weapon weapon)
		{
			if (this.item_0 != weapon)
			{
				return;
			}
			this.method_8();
			this.method_17(weapon);
		}

		// Token: 0x0600ED50 RID: 60752 RVA: 0x005C4F34 File Offset: 0x005C3134
		public void method_14(float deltaX)
		{
			ItemSpecificationPanel.Class2889 @class = new ItemSpecificationPanel.Class2889();
			if (this.gridLayoutGroup_0 == null)
			{
				return;
			}
			@class.cellSize = this.gridLayoutGroup_0.cellSize.x + deltaX / 2f;
			if (this.gridLayoutGroup_0.constraintCount < 2)
			{
				@class.cellSize = @class.cellSize / 2f - this.gridLayoutGroup_0.spacing.x / 2f;
			}
			if (this.gclass3822_0.Any(new Func<KeyValuePair<ItemAttributeClass, CompactCharacteristicPanel>, bool>(@class.method_0)))
			{
				if (this.gridLayoutGroup_0.constraintCount != 1)
				{
					this.gridLayoutGroup_0.constraintCount = 1;
					return;
				}
			}
			else if (this.gridLayoutGroup_0.constraintCount < 2)
			{
				this.gridLayoutGroup_0.constraintCount = 2;
			}
		}

		// Token: 0x0600ED51 RID: 60753 RVA: 0x005C4FFC File Offset: 0x005C31FC
		public void method_15()
		{
			this.method_7();
			Weapon weapon = this.item_0 as Weapon;
			if (weapon != null)
			{
				weapon.UpdateAttributes();
			}
			CompoundItem compoundItem = this.item_0 as CompoundItem;
			if (compoundItem != null)
			{
				this.method_8();
				this.method_17(compoundItem);
			}
			this.method_2();
			this._itemLabels.method_3((this.Boolean_1 ? this.item_0.GetSingleItemWeightString() : this.item_0.GetTruncatedWeightString()) + " kg".Localized(null));
		}

		// Token: 0x0600ED52 RID: 60754 RVA: 0x00217069 File Offset: 0x00215269
		public void method_16([CanBeNull] ItemAddress ownerLocation)
		{
			if (ownerLocation != null && ownerLocation.GetAllParentItems(false).Contains(this.item_0))
			{
				this.method_5();
			}
		}

		// Token: 0x0600ED53 RID: 60755 RVA: 0x005C5084 File Offset: 0x005C3284
		public void method_17(CompoundItem compoundItem)
		{
			if (!this.Boolean_0)
			{
				this._modsPanel.gameObject.SetActive(false);
				return;
			}
			int num = 0;
			MagazineItemClass magazineItemClass = compoundItem as MagazineItemClass;
			IEnumerable<Slot> enumerable;
			if (magazineItemClass == null)
			{
				enumerable = compoundItem.AllSlots;
			}
			else
			{
				IEnumerable<Slot> enumerable2 = magazineItemClass.Cartridges.Items.Select(new Func<Item, ItemSpecificationPanel.Class2318>(ItemSpecificationPanel.Class2882.class2882_0.method_16));
				enumerable = enumerable2;
			}
			ItemContextAbstractClass parentItemContext = (compoundItem is MagazineItemClass) ? new GClass3453(compoundItem, EItemViewType.Handbook) : this.itemContextAbstractClass;
			using (IEnumerator<Slot> enumerator = enumerable.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemSpecificationPanel.Class2890 @class = new ItemSpecificationPanel.Class2890();
					@class.itemSpecificationPanel_0 = this;
					@class.slot = enumerator.Current;
					ItemSpecificationPanel.Class2891 class2 = new ItemSpecificationPanel.Class2891();
					class2.class2890_0 = @class;
					num++;
					class2.modSlotView = UnityEngine.Object.Instantiate<ModSlotView>(this._modSlotViewPrefab, this._modsContainer, true);
					Transform transform = class2.modSlotView.transform;
					transform.localPosition = Vector3.zero;
					transform.localScale = Vector3.one;
					class2.modSlotView.Show(class2.class2890_0.slot, parentItemContext, this.traderControllerClass, this.itemUiContext_0);
					class2.modSlotView.SetLocked(this.method_21(class2.class2890_0.slot), class2.class2890_0.slot, this.item_0);
					class2.modSlotView.OnItemHover += class2.class2890_0.method_0;
					class2.modSlotView.OnDragStarted += class2.class2890_0.method_1;
					class2.modSlotView.OnDragCancelled += this.method_18;
					this.compositeDisposableClass.AddDisposable(new Action(class2.method_0));
				}
			}
			int num2 = 0;
			RectTransform rectTransform = this._modsContainer;
			RectTransform y = base.gameObject.RectTransform();
			while (rectTransform != y && !(rectTransform == null))
			{
				LayoutGroup component = rectTransform.GetComponent<LayoutGroup>();
				if (component != null)
				{
					RectOffset padding = component.padding;
					num2 += padding.left + padding.right;
				}
				rectTransform = rectTransform.parent.gameObject.RectTransform();
			}
			int b = Mathf.CeilToInt((float)num / 3f);
			int num3 = Mathf.Max(6, b);
			GridLayoutGroup component2 = this._modsContainer.GetComponent<GridLayoutGroup>();
			float minWidth = (float)num2 + component2.cellSize.x * (float)num3 + component2.spacing.x * (float)(num3 - 1);
			this.layoutElement_0.minWidth = minWidth;
		}

		// Token: 0x0600ED54 RID: 60756 RVA: 0x005C5344 File Offset: 0x005C3544
		public void method_18()
		{
			if (this.item_0 == null)
			{
				return;
			}
			this.slot_0 = null;
			this.method_20(this.item_0);
			this.method_6(null);
			this._itemLabels.method_3((this.Boolean_1 ? this.item_0.GetSingleItemWeightString() : this.item_0.GetTruncatedWeightString()) + " kg".Localized(null));
		}

		// Token: 0x0600ED55 RID: 60757 RVA: 0x005C53B0 File Offset: 0x005C35B0
		public void method_19(Slot slot, ItemContextClass itemContext)
		{
			Item item = null;
			float num = 0f;
			GStruct153 gstruct2;
			if (itemContext == null)
			{
				Item containedItem = slot.ContainedItem;
				if (slot.RemoveItem(false).Succeeded)
				{
					item = this.item_0.CloneItem(null);
					num = item.TotalWeight;
					GStruct154<GClass3414> gstruct = slot.AddWithoutRestrictions(containedItem);
					if (gstruct.Failed)
					{
						Debug.LogError(gstruct.Error);
					}
				}
			}
			else if (itemContext.CanAccept(slot, this.traderControllerClass, out gstruct2, false))
			{
				item = this.item_0.CloneItem(null);
				num = item.TotalWeight;
				gstruct2.Value.RollBack();
			}
			if (item == null)
			{
				return;
			}
			this.method_20(item);
			this.method_6(item);
			float totalWeight = this.item_0.TotalWeight;
			float num2 = num - totalWeight;
			this._itemLabels.method_3(string.Format("{0}({1}{2:F2}){3}", new object[]
			{
				this.Boolean_1 ? this.item_0.GetSingleItemWeightString() : this.item_0.GetTruncatedWeightString(),
				(num2 > 0f) ? "+" : string.Empty,
				num2,
				" kg".Localized(null)
			}));
		}

		// Token: 0x0600ED56 RID: 60758 RVA: 0x005C54D8 File Offset: 0x005C36D8
		public void method_20(Item compareItem)
		{
			ItemSpecificationPanel.Class2892 @class = new ItemSpecificationPanel.Class2892();
			@class.itemSpecificationPanel_0 = this;
			@class.newAttributes = compareItem.Attributes.FindAll(new Predicate<ItemAttributeClass>(@class.method_0));
			foreach (ItemAttributeClass itemAttributeClass in @class.newAttributes)
			{
				if (itemAttributeClass.DisplayType() == EItemAttributeDisplayType.FullBar)
				{
					this.gclass3822_1.Add(itemAttributeClass.Clone());
				}
			}
			foreach (ItemAttributeClass item in this.gclass3822_1.Keys.FindAll(new Predicate<ItemAttributeClass>(@class.method_1)))
			{
				this.gclass3822_1.Remove(item);
			}
		}

		// Token: 0x0600ED57 RID: 60759 RVA: 0x005C55D0 File Offset: 0x005C37D0
		public KeyValuePair<EModLockedState, ModSlotView.GStruct448> method_21(Slot slot)
		{
			string itemName = (slot.ContainedItem != null) ? slot.ContainedItem.Name.Localized(null) : string.Empty;
			InventoryController inventoryController = this.traderControllerClass as InventoryController;
			if (GClass2340.InRaid && slot.ContainedItem is ArmorPlateItemClass && inventoryController != null && inventoryController.IsItemEquipped(this.item_0) && !slot.Locked)
			{
				return new KeyValuePair<EModLockedState, ModSlotView.GStruct448>(EModLockedState.RaidLock, new ModSlotView.GStruct448
				{
					Error = "Equipped locked slot".Localized(null),
					ItemName = string.Empty
				});
			}
			if (slot.Locked)
			{
				return new KeyValuePair<EModLockedState, ModSlotView.GStruct448>(EModLockedState.RaidLock, new ModSlotView.GStruct448
				{
					Error = "Locked slot".Localized(null)
				});
			}
			if (GClass2340.InRaid)
			{
				Mod mod = slot.ContainedItem as Mod;
				if ((mod != null && !mod.RaidModdable) || ((CompoundItem)this.item_0).VitalParts.Contains(slot))
				{
					return new KeyValuePair<EModLockedState, ModSlotView.GStruct448>(EModLockedState.RaidLock, new ModSlotView.GStruct448
					{
						Error = "<color=red>" + "Raid lock".Localized(null) + "</color>",
						ItemName = itemName
					});
				}
			}
			if (!GClass2340.InRaid && ((CompoundItem)this.item_0).VitalParts.Contains(slot) && inventoryController != null && this.inventoryEquipment_0 != null && this.inventoryEquipment_0.IsItemEquipped(this.item_0))
			{
				return new KeyValuePair<EModLockedState, ModSlotView.GStruct448>(EModLockedState.RaidLock, new ModSlotView.GStruct448
				{
					Error = "<color=red>" + "Vital mod weapon in hands".Localized(null) + "</color>",
					ItemName = itemName
				});
			}
			if (!this.method_22(slot))
			{
				return new KeyValuePair<EModLockedState, ModSlotView.GStruct448>(EModLockedState.Unlocked, new ModSlotView.GStruct448
				{
					ItemName = itemName,
					Error = string.Empty
				});
			}
			if (slot.ID.StartsWith("camora"))
			{
				return new KeyValuePair<EModLockedState, ModSlotView.GStruct448>(EModLockedState.ChamberUnchecked, new ModSlotView.GStruct448
				{
					Error = "<color=#d77400>" + "You need to check the revolver drum".Localized(null) + "</color>"
				});
			}
			return new KeyValuePair<EModLockedState, ModSlotView.GStruct448>(EModLockedState.ChamberUnchecked, new ModSlotView.GStruct448
			{
				Error = "<color=#d77400>" + "You need to check chamber in weapon".Localized(null) + "</color>",
				ItemName = string.Empty
			});
		}

		// Token: 0x0600ED58 RID: 60760 RVA: 0x005C5820 File Offset: 0x005C3A20
		public bool method_22(Slot slot)
		{
			if (!GClass2340.InRaid)
			{
				return false;
			}
			if ((slot.ID.StartsWith("chamber") || slot.ID.StartsWith("patron_in_weapon")) && this.item_0 is Weapon)
			{
				return !this.list_0.Contains(this.item_0.Id);
			}
			if (slot.ID.StartsWith("camora"))
			{
				Weapon weapon = this.item_0 as Weapon;
				if (weapon != null && weapon.GetCurrentMagazine() is CylinderMagazineItemClass)
				{
					return !this.list_0.Contains(this.item_0.Id);
				}
			}
			return false;
		}

		// Token: 0x0600ED59 RID: 60761 RVA: 0x005C58D4 File Offset: 0x005C3AD4
		public void method_23(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.item_0.TemplateId)
			{
				return;
			}
			this._wishlistIcon.gameObject.SetActive(true);
			this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSprites[group];
		}

		// Token: 0x0600ED5A RID: 60762 RVA: 0x005C5928 File Offset: 0x005C3B28
		public void method_24(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.item_0.TemplateId)
			{
				return;
			}
			EWishlistGroup key;
			if (this.gclass2067_0.IsInWishlist(templateId, true, out key))
			{
				this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSprites[key];
				return;
			}
			this._wishlistIcon.gameObject.SetActive(false);
		}

		// Token: 0x0600ED5B RID: 60763 RVA: 0x00217088 File Offset: 0x00215288
		public void method_25(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.item_0.TemplateId)
			{
				return;
			}
			this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSprites[group];
		}

		// Token: 0x0600ED5C RID: 60764 RVA: 0x005C598C File Offset: 0x005C3B8C
		public override void Close()
		{
			if (this._wishlistIcon != null)
			{
				GClass2067 wishlistManager = this.itemUiContext_0.WishlistManager;
				wishlistManager.OnAddInWishlist -= this.method_23;
				wishlistManager.OnRemoveFromWishlist -= this.method_24;
				wishlistManager.OnChangeGroup -= this.method_25;
			}
			if (this.iitemOwner_0 != null)
			{
				this.iitemOwner_0.RefreshItemEvent -= this.method_10;
			}
			this._interactionButtonsContainer.Close();
			this._cameraImage.InitCamera(null);
			this.method_8();
			if (this.weaponPreview_0 != null)
			{
				this.weaponPreview_0.Hide();
				this.weaponPreviewPool_0.ReturnToPool(this.weaponPreview_0);
				this.weaponPreview_0 = null;
			}
			base.Close();
			this.traderControllerClass = null;
			this.compoundItem_0 = null;
			this.simpleTooltip_0 = null;
			this.itemUiContext_0 = null;
			this.itemContextAbstractClass = null;
			this.slot_0 = null;
			this.iitemOwner_0 = null;
			this.skillManager_0 = null;
			this.item_0 = null;
		}

		// Token: 0x0600ED5D RID: 60765 RVA: 0x002170BE File Offset: 0x002152BE
		public bool method_26(ItemAddress address)
		{
			return address.IsChildOf(this.item_0, false);
		}

		// Token: 0x0600ED5F RID: 60767 RVA: 0x005C5A9C File Offset: 0x005C3C9C
		[CompilerGenerated]
		public static void smethod_1<T>(GClass3822<ItemAttributeClass, T> viewList, IReadOnlyCollection<ItemAttributeClass> changedList) where T : CompactCharacteristicPanel
		{
			using (IEnumerator<KeyValuePair<ItemAttributeClass, T>> enumerator = viewList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemSpecificationPanel.Class2888<T> @class = new ItemSpecificationPanel.Class2888<T>();
					KeyValuePair<ItemAttributeClass, T> keyValuePair = enumerator.Current;
					ItemAttributeClass attribute;
					T t;
					keyValuePair.Deconstruct(out attribute, out t);
					@class.attribute = attribute;
					T t2 = t;
					ItemAttributeClass attribute2 = (changedList != null) ? changedList.FirstOrDefault(new Func<ItemAttributeClass, bool>(@class.method_0)) : null;
					t2.CompareWith(attribute2);
				}
			}
		}

		// Token: 0x0600ED60 RID: 60768 RVA: 0x002170E0 File Offset: 0x002152E0
		[CompilerGenerated]
		public void method_27()
		{
			this._cameraImage.gameObject.SetActive(false);
			this._loader.SetActive(true);
		}

		// Token: 0x0600ED61 RID: 60769 RVA: 0x002170FF File Offset: 0x002152FF
		[CompilerGenerated]
		public void method_28()
		{
			this._loader.SetActive(false);
			this._cameraImage.gameObject.SetActive(true);
		}

		// Token: 0x0400B430 RID: 46128
		private const int int_0 = 6;

		// Token: 0x0400B431 RID: 46129
		private const int int_1 = 3;

		// Token: 0x0400B432 RID: 46130
		[SerializeField]
		private ItemInfoWindowLabels _itemLabels;

		// Token: 0x0400B433 RID: 46131
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B434 RID: 46132
		[SerializeField]
		private CameraImage _cameraImage;

		// Token: 0x0400B435 RID: 46133
		[SerializeField]
		private QuestItemViewPanel _questItemViewPanel;

		// Token: 0x0400B436 RID: 46134
		[SerializeField]
		private Image _wishlistIcon;

		// Token: 0x0400B437 RID: 46135
		[SerializeField]
		private Scrollbar _modsScrollBar;

		// Token: 0x0400B438 RID: 46136
		[SerializeField]
		private Transform _modsPanel;

		// Token: 0x0400B439 RID: 46137
		[SerializeField]
		private RectTransform _modsContainer;

		// Token: 0x0400B43A RID: 46138
		[SerializeField]
		private GameObject _masteringPanel;

		// Token: 0x0400B43B RID: 46139
		[SerializeField]
		private TextMeshProUGUI _masteringText;

		// Token: 0x0400B43C RID: 46140
		[SerializeField]
		private Image _masteringBg;

		// Token: 0x0400B43D RID: 46141
		[SerializeField]
		private CharacteristicPanel _charPanelTemplate;

		// Token: 0x0400B43E RID: 46142
		[SerializeField]
		private CharacteristicPanel _charDurability;

		// Token: 0x0400B43F RID: 46143
		[SerializeField]
		private CharacteristicPanel _charMastering;

		// Token: 0x0400B440 RID: 46144
		[SerializeField]
		private InteractionButtonsContainer _interactionButtonsContainer;

		// Token: 0x0400B441 RID: 46145
		[SerializeField]
		private CompactCharacteristicPanel _compactCharTemplate;

		// Token: 0x0400B442 RID: 46146
		[SerializeField]
		private CompactCharacteristicDropdownPanel _compactCharDropdownTemplate;

		// Token: 0x0400B443 RID: 46147
		[SerializeField]
		private ExamineCharacteristicPanel _examineCharacteristicPanel;

		// Token: 0x0400B444 RID: 46148
		[SerializeField]
		private Transform _charPanelContainer;

		// Token: 0x0400B445 RID: 46149
		[SerializeField]
		private ModSlotView _modSlotViewPrefab;

		// Token: 0x0400B446 RID: 46150
		[SerializeField]
		private Transform _compactPanel;

		// Token: 0x0400B447 RID: 46151
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B448 RID: 46152
		private Item item_0;

		// Token: 0x0400B449 RID: 46153
		private InventoryEquipment inventoryEquipment_0;

		// Token: 0x0400B44A RID: 46154
		private EntityNodeClass entityNodeClass;

		// Token: 0x0400B44B RID: 46155
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400B44C RID: 46156
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400B44D RID: 46157
		private SkillManager skillManager_0;

		// Token: 0x0400B44E RID: 46158
		private IItemOwner iitemOwner_0;

		// Token: 0x0400B44F RID: 46159
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B450 RID: 46160
		private GridLayoutGroup gridLayoutGroup_0;

		// Token: 0x0400B451 RID: 46161
		private List<MongoID> list_0;

		// Token: 0x0400B452 RID: 46162
		private CompoundItem[] compoundItem_0;

		// Token: 0x0400B453 RID: 46163
		private GClass3822<ItemAttributeClass, CompactCharacteristicPanel> gclass3822_0;

		// Token: 0x0400B454 RID: 46164
		private GClass3822<ItemAttributeClass, CharacteristicPanel> gclass3822_1;

		// Token: 0x0400B455 RID: 46165
		private GClass3822<ItemAttributeClass, CompactCharacteristicDropdownPanel> gclass3822_2;

		// Token: 0x0400B456 RID: 46166
		private WeaponPreviewPool weaponPreviewPool_0;

		// Token: 0x0400B457 RID: 46167
		private WeaponPreview weaponPreview_0;

		// Token: 0x0400B458 RID: 46168
		private float float_0;

		// Token: 0x0400B459 RID: 46169
		private bool bool_0;

		// Token: 0x0400B45A RID: 46170
		private Slot slot_0;

		// Token: 0x0400B45B RID: 46171
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400B45C RID: 46172
		private LayoutElement layoutElement_0;

		// Token: 0x0400B45D RID: 46173
		private GClass2067 gclass2067_0;

		// Token: 0x020034B5 RID: 13493
		public class Class2318 : Slot
		{
			// Token: 0x17003406 RID: 13318
			// (get) Token: 0x06014C62 RID: 85090 RVA: 0x00259786 File Offset: 0x00257986
			public override Item ParentItem
			{
				get
				{
					return this.Item_0.Parent.Container.ParentItem;
				}
			}

			// Token: 0x17003407 RID: 13319
			// (get) Token: 0x06014C63 RID: 85091 RVA: 0x0025979D File Offset: 0x0025799D
			public override Item ContainedItem
			{
				get
				{
					return this.Item_0;
				}
			}

			// Token: 0x06014C64 RID: 85092 RVA: 0x002597A5 File Offset: 0x002579A5
			public Class2318(Item containedItem) : base("patron_in_weapon", Array.Empty<ItemFilter>(), false, EParentMergeType.Merge)
			{
				this.Item_0 = containedItem;
			}

			// Token: 0x04011776 RID: 71542
			[NonSerialized]
			public Item Item_0;
		}

		// Token: 0x020034B6 RID: 13494
		[CompilerGenerated]
		[Serializable]
		public class Class2882
		{
			// Token: 0x06014C67 RID: 85095 RVA: 0x002597D4 File Offset: 0x002579D4
			public string method_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x06014C68 RID: 85096 RVA: 0x002597DD File Offset: 0x002579DD
			public float method_1()
			{
				return 0f;
			}

			// Token: 0x06014C69 RID: 85097 RVA: 0x002597E4 File Offset: 0x002579E4
			public bool method_2(ItemAttributeClass x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x06014C6A RID: 85098 RVA: 0x002597F8 File Offset: 0x002579F8
			public bool method_3(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x06014C6B RID: 85099 RVA: 0x00259808 File Offset: 0x00257A08
			public bool method_4(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C6C RID: 85100 RVA: 0x00259818 File Offset: 0x00257A18
			public bool method_5(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06014C6D RID: 85101 RVA: 0x00259828 File Offset: 0x00257A28
			public bool method_6(ArmorComponent x)
			{
				return x.ArmorClass > 0;
			}

			// Token: 0x06014C6E RID: 85102 RVA: 0x00259833 File Offset: 0x00257A33
			public float method_7(ArmorComponent x)
			{
				return x.Repairable.Durability;
			}

			// Token: 0x06014C6F RID: 85103 RVA: 0x00259840 File Offset: 0x00257A40
			public EItemAttributeDisplayType method_8()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C70 RID: 85104 RVA: 0x00259843 File Offset: 0x00257A43
			public string method_9(Weapon item)
			{
				return item.ShortName.Localized(null) + " (" + ItemSpecificationPanel.smethod_0(item) + ")";
			}

			// Token: 0x06014C71 RID: 85105 RVA: 0x00259866 File Offset: 0x00257A66
			public EItemAttributeDisplayType method_10()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C72 RID: 85106 RVA: 0x00259869 File Offset: 0x00257A69
			public EItemAttributeDisplayType method_11()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C73 RID: 85107 RVA: 0x0025986C File Offset: 0x00257A6C
			public bool method_12(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x06014C74 RID: 85108 RVA: 0x0025987C File Offset: 0x00257A7C
			public bool method_13(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014C75 RID: 85109 RVA: 0x0025988C File Offset: 0x00257A8C
			public bool method_14(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06014C76 RID: 85110 RVA: 0x0025989C File Offset: 0x00257A9C
			public bool method_15(ItemAttributeClass x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x06014C77 RID: 85111 RVA: 0x002598B0 File Offset: 0x00257AB0
			public ItemSpecificationPanel.Class2318 method_16(Item ammo)
			{
				return new ItemSpecificationPanel.Class2318(ammo);
			}

			// Token: 0x04011777 RID: 71543
			public static readonly ItemSpecificationPanel.Class2882 class2882_0 = new ItemSpecificationPanel.Class2882();

			// Token: 0x04011778 RID: 71544
			public static Func<string, string> func_0;

			// Token: 0x04011779 RID: 71545
			public static Func<float> func_1;

			// Token: 0x0401177A RID: 71546
			public static Predicate<ItemAttributeClass> predicate_0;

			// Token: 0x0401177B RID: 71547
			public static Func<ItemAttributeClass, bool> func_2;

			// Token: 0x0401177C RID: 71548
			public static Func<ItemAttributeClass, bool> func_3;

			// Token: 0x0401177D RID: 71549
			public static Func<ItemAttributeClass, bool> func_4;

			// Token: 0x0401177E RID: 71550
			public static Func<ArmorComponent, bool> func_5;

			// Token: 0x0401177F RID: 71551
			public static Func<ArmorComponent, float> func_6;

			// Token: 0x04011780 RID: 71552
			public static Func<EItemAttributeDisplayType> func_7;

			// Token: 0x04011781 RID: 71553
			public static Func<Weapon, string> func_8;

			// Token: 0x04011782 RID: 71554
			public static Func<EItemAttributeDisplayType> func_9;

			// Token: 0x04011783 RID: 71555
			public static Func<EItemAttributeDisplayType> func_10;

			// Token: 0x04011784 RID: 71556
			public static Func<ItemAttributeClass, bool> func_11;

			// Token: 0x04011785 RID: 71557
			public static Func<ItemAttributeClass, bool> func_12;

			// Token: 0x04011786 RID: 71558
			public static Func<ItemAttributeClass, bool> func_13;

			// Token: 0x04011787 RID: 71559
			public static Predicate<ItemAttributeClass> predicate_1;

			// Token: 0x04011788 RID: 71560
			public static Func<Item, ItemSpecificationPanel.Class2318> func_14;
		}

		// Token: 0x020034B7 RID: 13495
		[CompilerGenerated]
		public class Class2883
		{
			// Token: 0x06014C79 RID: 85113 RVA: 0x006FC450 File Offset: 0x006FA650
			public void method_0()
			{
				this.itemSpecificationPanel_0.iitemOwner_0.RefreshItemEvent -= this.itemSpecificationPanel_0.method_10;
				this.itemSpecificationPanel_0.iitemOwner_0.AddItemEvent -= this.itemSpecificationPanel_0.method_12;
				this.itemSpecificationPanel_0.iitemOwner_0.RemoveItemEvent -= this.itemSpecificationPanel_0.method_9;
			}

			// Token: 0x06014C7A RID: 85114 RVA: 0x002598C0 File Offset: 0x00257AC0
			public void method_1()
			{
				this.itemSpecificationPanel_0.traderControllerClass.ExamineEvent -= this.itemSpecificationPanel_0.method_11;
			}

			// Token: 0x06014C7B RID: 85115 RVA: 0x002598E3 File Offset: 0x00257AE3
			public void method_2()
			{
				this.inventoryController.OnChamberCheck -= this.itemSpecificationPanel_0.method_13;
			}

			// Token: 0x04011789 RID: 71561
			public ItemSpecificationPanel itemSpecificationPanel_0;

			// Token: 0x0401178A RID: 71562
			public InventoryController inventoryController;
		}

		// Token: 0x020034B8 RID: 13496
		[CompilerGenerated]
		public class Class2884
		{
			// Token: 0x06014C7D RID: 85117 RVA: 0x00259909 File Offset: 0x00257B09
			public float method_0()
			{
				if (!this.itemSpecificationPanel_0.Boolean_0)
				{
					return 0f;
				}
				return this.mastered.LevelProgress * (float)this.mastered.LevelingThreshold;
			}

			// Token: 0x0401178B RID: 71563
			public ItemSpecificationPanel itemSpecificationPanel_0;

			// Token: 0x0401178C RID: 71564
			public MasterSkillClass mastered;
		}

		// Token: 0x020034B9 RID: 13497
		[CompilerGenerated]
		public class Class2885
		{
			// Token: 0x06014C7F RID: 85119 RVA: 0x006FC4C0 File Offset: 0x006FA6C0
			public string method_0()
			{
				IEnumerable<ArmorHolderComponent> suitableArmorHolders = this.armorPlate.GetSuitableArmorHolders(this.itemSpecificationPanel_0.compoundItem_0);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (ArmorHolderComponent armorHolderComponent in suitableArmorHolders)
				{
					stringBuilder.AppendLine(armorHolderComponent.Item.LocalizedShortName() + " (" + ItemSpecificationPanel.smethod_0(armorHolderComponent.Item) + ")");
				}
				string text = stringBuilder.ToString();
				if (text.Length > 0)
				{
					return text;
				}
				return "NOTHING".Localized(null);
			}

			// Token: 0x06014C80 RID: 85120 RVA: 0x0025993E File Offset: 0x00257B3E
			public void method_1(ItemAttributeClass attribute, CharacteristicPanel viewer)
			{
				viewer.Show(attribute, this.itemSpecificationPanel_0.simpleTooltip_0, this.itemSpecificationPanel_0.Boolean_0, 100);
			}

			// Token: 0x06014C81 RID: 85121 RVA: 0x0025995F File Offset: 0x00257B5F
			public void method_2(ItemAttributeClass attribute, CompactCharacteristicPanel viewer)
			{
				viewer.Show(attribute, this.itemSpecificationPanel_0.simpleTooltip_0, this.itemSpecificationPanel_0.Boolean_0, 100);
			}

			// Token: 0x06014C82 RID: 85122 RVA: 0x00259980 File Offset: 0x00257B80
			public void method_3(ItemAttributeClass attribute, CompactCharacteristicDropdownPanel viewer)
			{
				viewer.Show(attribute, this.itemSpecificationPanel_0.simpleTooltip_0, this.itemSpecificationPanel_0.Boolean_0, 100);
			}

			// Token: 0x0401178D RID: 71565
			public ArmorPlateItemClass armorPlate;

			// Token: 0x0401178E RID: 71566
			public ItemSpecificationPanel itemSpecificationPanel_0;
		}

		// Token: 0x020034BA RID: 13498
		[CompilerGenerated]
		public class Class2886
		{
			// Token: 0x06014C84 RID: 85124 RVA: 0x002599A9 File Offset: 0x00257BA9
			public float method_0()
			{
				return this.maxDurability;
			}

			// Token: 0x06014C85 RID: 85125 RVA: 0x006FC568 File Offset: 0x006FA768
			public string method_1()
			{
				return Math.Round((double)this.maxDurability, 1).ToString(CultureInfo.InvariantCulture);
			}

			// Token: 0x0401178F RID: 71567
			public float maxDurability;
		}

		// Token: 0x020034BB RID: 13499
		[CompilerGenerated]
		public class Class2887
		{
			// Token: 0x06014C87 RID: 85127 RVA: 0x002599B9 File Offset: 0x00257BB9
			public string method_0()
			{
				if (this.weaponNames.Length == 0)
				{
					return "NOTHING".Localized(null);
				}
				return this.weaponNames.CastToStringValue("\n", false);
			}

			// Token: 0x04011790 RID: 71568
			public string[] weaponNames;
		}

		// Token: 0x020034BC RID: 13500
		[CompilerGenerated]
		public class Class2888<T> where T : CompactCharacteristicPanel
		{
			// Token: 0x06014C89 RID: 85129 RVA: 0x002599E9 File Offset: 0x00257BE9
			public bool method_0(ItemAttributeClass attr)
			{
				return this.attribute.Id.Equals(attr.Id);
			}

			// Token: 0x04011791 RID: 71569
			public ItemAttributeClass attribute;
		}

		// Token: 0x020034BD RID: 13501
		[CompilerGenerated]
		public class Class2889
		{
			// Token: 0x06014C8B RID: 85131 RVA: 0x00259A09 File Offset: 0x00257C09
			public bool method_0(KeyValuePair<ItemAttributeClass, CompactCharacteristicPanel> view)
			{
				return 30f + view.Value.TextWidth > this.cellSize;
			}

			// Token: 0x04011792 RID: 71570
			public float cellSize;
		}

		// Token: 0x020034BE RID: 13502
		[CompilerGenerated]
		public class Class2890
		{
			// Token: 0x06014C8D RID: 85133 RVA: 0x006FC590 File Offset: 0x006FA790
			public void method_0(ItemContextClass dragItemContext)
			{
				if (dragItemContext != null)
				{
					this.itemSpecificationPanel_0.method_19(this.slot, dragItemContext);
					return;
				}
				if (this.itemSpecificationPanel_0.slot_0 != null)
				{
					this.itemSpecificationPanel_0.method_19(this.itemSpecificationPanel_0.slot_0, null);
					return;
				}
				this.itemSpecificationPanel_0.method_18();
			}

			// Token: 0x06014C8E RID: 85134 RVA: 0x00259A2D File Offset: 0x00257C2D
			public void method_1()
			{
				this.itemSpecificationPanel_0.slot_0 = this.slot;
				this.itemSpecificationPanel_0.method_19(this.slot, null);
			}

			// Token: 0x04011793 RID: 71571
			public Slot slot;

			// Token: 0x04011794 RID: 71572
			public ItemSpecificationPanel itemSpecificationPanel_0;
		}

		// Token: 0x020034BF RID: 13503
		[CompilerGenerated]
		public class Class2891
		{
			// Token: 0x06014C90 RID: 85136 RVA: 0x006FC5E4 File Offset: 0x006FA7E4
			public void method_0()
			{
				this.modSlotView.OnItemHover -= this.class2890_0.method_0;
				this.modSlotView.OnDragStarted -= this.class2890_0.method_1;
				this.modSlotView.OnDragCancelled -= this.class2890_0.itemSpecificationPanel_0.method_18;
			}

			// Token: 0x04011795 RID: 71573
			public ModSlotView modSlotView;

			// Token: 0x04011796 RID: 71574
			public ItemSpecificationPanel.Class2890 class2890_0;
		}

		// Token: 0x020034C0 RID: 13504
		[CompilerGenerated]
		public class Class2892
		{
			// Token: 0x06014C92 RID: 85138 RVA: 0x006FC64C File Offset: 0x006FA84C
			public bool method_0(ItemAttributeClass attribute)
			{
				ItemSpecificationPanel.Class2893 @class = new ItemSpecificationPanel.Class2893();
				@class.attribute = attribute;
				return this.itemSpecificationPanel_0.item_0.Attributes.Find(new Predicate<ItemAttributeClass>(@class.method_0)) == null;
			}

			// Token: 0x06014C93 RID: 85139 RVA: 0x006FC68C File Offset: 0x006FA88C
			public bool method_1(ItemAttributeClass attribute)
			{
				ItemSpecificationPanel.Class2894 @class = new ItemSpecificationPanel.Class2894();
				@class.attribute = attribute;
				return this.itemSpecificationPanel_0.item_0.Attributes.Find(new Predicate<ItemAttributeClass>(@class.method_0)) == null && this.newAttributes.Find(new Predicate<ItemAttributeClass>(@class.method_1)) == null;
			}

			// Token: 0x04011797 RID: 71575
			public ItemSpecificationPanel itemSpecificationPanel_0;

			// Token: 0x04011798 RID: 71576
			public List<ItemAttributeClass> newAttributes;
		}

		// Token: 0x020034C1 RID: 13505
		[CompilerGenerated]
		public class Class2893
		{
			// Token: 0x06014C95 RID: 85141 RVA: 0x00259A6A File Offset: 0x00257C6A
			public bool method_0(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x04011799 RID: 71577
			public ItemAttributeClass attribute;
		}

		// Token: 0x020034C2 RID: 13506
		[CompilerGenerated]
		public class Class2894
		{
			// Token: 0x06014C97 RID: 85143 RVA: 0x00259A8A File Offset: 0x00257C8A
			public bool method_0(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x06014C98 RID: 85144 RVA: 0x00259AA2 File Offset: 0x00257CA2
			public bool method_1(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x0401179A RID: 71578
			public ItemAttributeClass attribute;
		}
	}
}
