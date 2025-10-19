using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E5C RID: 7772
	public class CharacteristicsPanel : UIElement
	{
		// Token: 0x0600EF61 RID: 61281 RVA: 0x005CE868 File Offset: 0x005CCA68
		public void Awake()
		{
			base.gameObject.AddComponent<UIDragComponent>().Init(base.RectTransform, false);
			this.method_3(this._expanded);
			this._infoButton.onClick.AddListener(new UnityAction(this.method_2));
			this._charPanelButton.onClick.AddListener(new UnityAction(this.method_2));
		}

		// Token: 0x0600EF62 RID: 61282 RVA: 0x005CE8D0 File Offset: 0x005CCAD0
		public void Show([CanBeNull] Item item, Item compareItem)
		{
			this.UI.Dispose();
			this.item_0 = item;
			this.item_1 = compareItem;
			if (item != null && item.Attributes.Count != 0)
			{
				this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
				base.ShowGameObject();
				this.method_0(item, compareItem);
				return;
			}
			this.Close();
		}

		// Token: 0x0600EF63 RID: 61283 RVA: 0x005CE92C File Offset: 0x005CCB2C
		public void method_0([CanBeNull] Item item, Item compareItem)
		{
			CharacteristicsPanel.Class2958 @class = new CharacteristicsPanel.Class2958();
			@class.characteristicsPanel_0 = this;
			@class.item = item;
			if (this.gclass3822_0 != null && this.gclass3822_1 != null)
			{
				this.gclass3822_0.Dispose();
				this.gclass3822_1.Dispose();
				this._charDurability.Close();
				this._charWeight.Close();
			}
			if (@class.item == null)
			{
				return;
			}
			if (@class.item.Attributes.Count > 0)
			{
				@class.item.UpdateAttributes();
				List<ItemAttributeClass> changedList = compareItem.Attributes.Where(new Func<ItemAttributeClass, bool>(CharacteristicsPanel.Class2957.class2957_0.method_0)).ToList<ItemAttributeClass>();
				List<ItemAttributeClass> changedList2 = compareItem.Attributes.Where(new Func<ItemAttributeClass, bool>(CharacteristicsPanel.Class2957.class2957_0.method_1)).ToList<ItemAttributeClass>();
				List<ItemAttributeClass> list = new List<ItemAttributeClass>();
				List<ItemAttributeClass> list2 = new List<ItemAttributeClass>();
				foreach (ItemAttributeClass itemAttributeClass in @class.item.Attributes)
				{
					EItemAttributeDisplayType eitemAttributeDisplayType = itemAttributeClass.DisplayType();
					if (eitemAttributeDisplayType != EItemAttributeDisplayType.Compact)
					{
						if (eitemAttributeDisplayType == EItemAttributeDisplayType.FullBar)
						{
							list.Add(itemAttributeClass);
						}
					}
					else
					{
						list2.Add(itemAttributeClass);
					}
				}
				this.gclass3822_0 = new GClass3822<ItemAttributeClass, CharacteristicPanel>(list, this._charPanelTemplate, this._charPanelContainer, new Action<ItemAttributeClass, CharacteristicPanel>(@class.method_0));
				this.gclass3822_1 = new GClass3822<ItemAttributeClass, CompactCharacteristicPanel>(list2, this._compactCharTemplate, this._charPanelContainer, new Action<ItemAttributeClass, CompactCharacteristicPanel>(@class.method_1));
				CharacteristicsPanel.smethod_0<CharacteristicPanel>(this.gclass3822_0, changedList);
				CharacteristicsPanel.smethod_0<CompactCharacteristicPanel>(this.gclass3822_1, changedList2);
			}
			if (!(@class.item is Weapon))
			{
				if (@class.item is ArmoredEquipmentItemClass)
				{
					CharacteristicsPanel.Class2960 class2 = new CharacteristicsPanel.Class2960();
					RepairableComponent[] source = @class.item.GetItemComponentsInChildren(true).Select(new Func<ArmorComponent, RepairableComponent>(CharacteristicsPanel.Class2957.class2957_0.method_3)).ToArray<RepairableComponent>();
					class2.allDurability = source.Sum(new Func<RepairableComponent, float>(CharacteristicsPanel.Class2957.class2957_0.method_4));
					float num = source.Sum(new Func<RepairableComponent, float>(CharacteristicsPanel.Class2957.class2957_0.method_5));
					CompactCharacteristicPanel charDurability = this._charDurability;
					GClass3378 gclass = new GClass3378(EItemAttributeId.ArmorPoints);
					gclass.Name = EItemAttributeId.ArmorPoints.GetName();
					gclass.Base = new Func<float>(class2.method_0);
					gclass.StringValue = new Func<string>(class2.method_1);
					gclass.Range = new Vector2(0f, num);
					gclass.DisplayType = new Func<EItemAttributeDisplayType>(CharacteristicsPanel.Class2957.class2957_0.method_6);
					charDurability.Show(gclass, this.simpleTooltip_0, true, (int)num);
				}
			}
			else
			{
				this._charDurability.Show(@class.item.Attributes.Find(new Predicate<ItemAttributeClass>(CharacteristicsPanel.Class2957.class2957_0.method_2)), this.simpleTooltip_0, true, 100);
			}
			this._charDurability.CompareWith(null);
			Vector2 range = new Vector2(0f, 15f);
			string name = EItemAttributeId.Weight.GetName();
			GClass3378 itemAttribute = new GClass3378(EItemAttributeId.Weight)
			{
				Name = name,
				Range = range,
				Base = new Func<float>(@class.method_2),
				StringValue = new Func<string>(@class.item.GetSingleItemWeightString),
				LessIsGood = true
			};
			this.gclass3378_0 = new GClass3378(EItemAttributeId.Weight)
			{
				Name = name,
				Range = range,
				Base = new Func<float>(@class.method_3),
				StringValue = new Func<string>(this.item_1.GetSingleItemWeightString),
				LessIsGood = true
			};
			this._charWeight.Show(itemAttribute, this.simpleTooltip_0, true, 100);
			this._charWeight.CompareWith(this.gclass3378_0);
		}

		// Token: 0x0600EF64 RID: 61284 RVA: 0x005CED58 File Offset: 0x005CCF58
		public void ResetCompare(Slot slot)
		{
			int index = ((CompoundItem)this.item_0).AllSlots.ToList<Slot>().IndexOf(slot);
			Slot slot2 = ((CompoundItem)this.item_1).AllSlots.ToList<Slot>()[index];
			if (slot2.ContainedItem != null && !slot2.Locked)
			{
				GStruct154<GClass3413> gstruct = slot2.RemoveItem(false);
				if (gstruct.Failed)
				{
					Debug.LogError(gstruct.Error);
				}
			}
			if (slot.ContainedItem != null && !slot2.Locked)
			{
				GStruct154<GClass3414> gstruct2 = slot2.AddWithoutRestrictions(slot.ContainedItem.CloneItem(null));
				if (gstruct2.Failed)
				{
					Debug.LogError(gstruct2.Error);
				}
			}
			this.method_1();
			slot2.ApplyContainedItem();
			this.item_1.UpdateAttributes();
			this.gclass3378_0.Update();
		}

		// Token: 0x0600EF65 RID: 61285 RVA: 0x005CEE24 File Offset: 0x005CD024
		public void OnCompareRequired(Item compareWith, Slot slot)
		{
			int index = ((CompoundItem)this.item_0).AllSlots.ToList<Slot>().IndexOf(slot);
			Slot slot2 = ((CompoundItem)this.item_1).AllSlots.ToList<Slot>()[index];
			if (slot2.ContainedItem != null && !slot2.Locked)
			{
				GStruct154<GClass3413> gstruct = slot2.RemoveItem(false);
				if (gstruct.Failed)
				{
					Debug.LogError(gstruct.Error);
				}
			}
			if (compareWith != null && !slot2.Locked)
			{
				GStruct154<GClass3414> gstruct2 = slot2.AddWithoutRestrictions(compareWith.CloneItem(null));
				if (gstruct2.Failed)
				{
					Debug.LogError(gstruct2.Error);
				}
			}
			this.method_1();
			slot2.ApplyContainedItem();
			this.item_1.UpdateAttributes();
			this.gclass3378_0.Update();
		}

		// Token: 0x0600EF66 RID: 61286 RVA: 0x005CEEE8 File Offset: 0x005CD0E8
		public void method_1()
		{
			CharacteristicsPanel.Class2961 @class = new CharacteristicsPanel.Class2961();
			@class.characteristicsPanel_0 = this;
			@class.newAttributes = this.item_1.Attributes.FindAll(new Predicate<ItemAttributeClass>(@class.method_0));
			foreach (ItemAttributeClass itemAttributeClass in @class.newAttributes)
			{
				if (itemAttributeClass.DisplayType() == EItemAttributeDisplayType.FullBar)
				{
					this.gclass3822_0.Add(itemAttributeClass.Clone());
				}
			}
			foreach (ItemAttributeClass item in this.gclass3822_0.Keys.FindAll(new Predicate<ItemAttributeClass>(@class.method_1)))
			{
				this.gclass3822_0.Remove(item);
			}
		}

		// Token: 0x0600EF67 RID: 61287 RVA: 0x002187AF File Offset: 0x002169AF
		public void method_2()
		{
			this.method_3(!this._expanded);
		}

		// Token: 0x0600EF68 RID: 61288 RVA: 0x005CEFE4 File Offset: 0x005CD1E4
		public void method_3(bool expanded)
		{
			this._expanded = expanded;
			this._infoButtonPanel.gameObject.SetActive(!expanded);
			this._characteristics.gameObject.SetActive(expanded);
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)base.transform);
			this.CorrectPosition(this.marginsStruct);
		}

		// Token: 0x0600EF69 RID: 61289 RVA: 0x005CF03C File Offset: 0x005CD23C
		public override void Close()
		{
			SimpleTooltip simpleTooltip = this.simpleTooltip_0;
			if (simpleTooltip != null && simpleTooltip.isActiveAndEnabled)
			{
				this.simpleTooltip_0.Close();
			}
			foreach (object obj in this._charPanelContainer)
			{
				((Transform)obj).gameObject.SetActive(false);
			}
			base.Close();
		}

		// Token: 0x0600EF6B RID: 61291 RVA: 0x005CF0C0 File Offset: 0x005CD2C0
		[CompilerGenerated]
		public static void smethod_0<T>(GClass3822<ItemAttributeClass, T> viewList, List<ItemAttributeClass> changedList) where T : CompactCharacteristicPanel
		{
			using (IEnumerator<KeyValuePair<ItemAttributeClass, T>> enumerator = viewList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CharacteristicsPanel.Class2959<T> @class = new CharacteristicsPanel.Class2959<T>();
					KeyValuePair<ItemAttributeClass, T> keyValuePair = enumerator.Current;
					ItemAttributeClass attribute;
					T t;
					keyValuePair.Deconstruct(out attribute, out t);
					@class.attribute = attribute;
					T t2 = t;
					ItemAttributeClass itemAttributeClass = changedList.FirstOrDefault(new Func<ItemAttributeClass, bool>(@class.method_0));
					if (itemAttributeClass != null)
					{
						t2.CompareWith(itemAttributeClass);
					}
				}
			}
		}

		// Token: 0x0400B64D RID: 46669
		[SerializeField]
		private GameObject _infoButtonPanel;

		// Token: 0x0400B64E RID: 46670
		[SerializeField]
		private GameObject _characteristics;

		// Token: 0x0400B64F RID: 46671
		[SerializeField]
		private Button _infoButton;

		// Token: 0x0400B650 RID: 46672
		[SerializeField]
		private Button _charPanelButton;

		// Token: 0x0400B651 RID: 46673
		[SerializeField]
		private CharacteristicPanel _charPanelTemplate;

		// Token: 0x0400B652 RID: 46674
		[SerializeField]
		private CharacteristicPanel _charDurability;

		// Token: 0x0400B653 RID: 46675
		[SerializeField]
		private CharacteristicPanel _charWeight;

		// Token: 0x0400B654 RID: 46676
		[SerializeField]
		private CompactCharacteristicPanel _compactCharTemplate;

		// Token: 0x0400B655 RID: 46677
		[SerializeField]
		private Transform _charPanelContainer;

		// Token: 0x0400B656 RID: 46678
		[SerializeField]
		private bool _expanded;

		// Token: 0x0400B657 RID: 46679
		private Item item_0;

		// Token: 0x0400B658 RID: 46680
		private Item item_1;

		// Token: 0x0400B659 RID: 46681
		private GClass3378 gclass3378_0;

		// Token: 0x0400B65A RID: 46682
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B65B RID: 46683
		private GClass3822<ItemAttributeClass, CharacteristicPanel> gclass3822_0;

		// Token: 0x0400B65C RID: 46684
		private GClass3822<ItemAttributeClass, CompactCharacteristicPanel> gclass3822_1;

		// Token: 0x0400B65D RID: 46685
		private MarginsStruct marginsStruct = new MarginsStruct(0f, 0f, 0f, 28f);

		// Token: 0x02003529 RID: 13609
		[CompilerGenerated]
		[Serializable]
		public class Class2957
		{
			// Token: 0x06014DD0 RID: 85456 RVA: 0x0025A81D File Offset: 0x00258A1D
			public bool method_0(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x06014DD1 RID: 85457 RVA: 0x0025A82D File Offset: 0x00258A2D
			public bool method_1(ItemAttributeClass x)
			{
				return x.DisplayType() == EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014DD2 RID: 85458 RVA: 0x0025A83D File Offset: 0x00258A3D
			public bool method_2(ItemAttributeClass x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x06014DD3 RID: 85459 RVA: 0x0025A851 File Offset: 0x00258A51
			public RepairableComponent method_3(ArmorComponent x)
			{
				return x.Repairable;
			}

			// Token: 0x06014DD4 RID: 85460 RVA: 0x0025A859 File Offset: 0x00258A59
			public float method_4(RepairableComponent x)
			{
				return x.Durability;
			}

			// Token: 0x06014DD5 RID: 85461 RVA: 0x0025A861 File Offset: 0x00258A61
			public float method_5(RepairableComponent x)
			{
				return x.MaxDurability;
			}

			// Token: 0x06014DD6 RID: 85462 RVA: 0x0025A869 File Offset: 0x00258A69
			public EItemAttributeDisplayType method_6()
			{
				return EItemAttributeDisplayType.Special;
			}

			// Token: 0x04011906 RID: 71942
			public static readonly CharacteristicsPanel.Class2957 class2957_0 = new CharacteristicsPanel.Class2957();

			// Token: 0x04011907 RID: 71943
			public static Func<ItemAttributeClass, bool> func_0;

			// Token: 0x04011908 RID: 71944
			public static Func<ItemAttributeClass, bool> func_1;

			// Token: 0x04011909 RID: 71945
			public static Predicate<ItemAttributeClass> predicate_0;

			// Token: 0x0401190A RID: 71946
			public static Func<ArmorComponent, RepairableComponent> func_2;

			// Token: 0x0401190B RID: 71947
			public static Func<RepairableComponent, float> func_3;

			// Token: 0x0401190C RID: 71948
			public static Func<RepairableComponent, float> func_4;

			// Token: 0x0401190D RID: 71949
			public static Func<EItemAttributeDisplayType> func_5;
		}

		// Token: 0x0200352A RID: 13610
		[CompilerGenerated]
		public class Class2958
		{
			// Token: 0x06014DD8 RID: 85464 RVA: 0x0025A874 File Offset: 0x00258A74
			public void method_0(ItemAttributeClass attribute, CharacteristicPanel full)
			{
				full.Show(attribute, this.characteristicsPanel_0.simpleTooltip_0, true, 100);
			}

			// Token: 0x06014DD9 RID: 85465 RVA: 0x0025A88B File Offset: 0x00258A8B
			public void method_1(ItemAttributeClass attribute, CompactCharacteristicPanel compact)
			{
				compact.Show(attribute, this.characteristicsPanel_0.simpleTooltip_0, true, 100);
			}

			// Token: 0x06014DDA RID: 85466 RVA: 0x0025A8A2 File Offset: 0x00258AA2
			public float method_2()
			{
				return this.item.TotalWeight / (float)Math.Max(this.item.StackObjectsCount, 1);
			}

			// Token: 0x06014DDB RID: 85467 RVA: 0x0025A8C2 File Offset: 0x00258AC2
			public float method_3()
			{
				return this.characteristicsPanel_0.item_1.TotalWeight / (float)Math.Max(this.characteristicsPanel_0.item_1.StackObjectsCount, 1);
			}

			// Token: 0x0401190E RID: 71950
			public CharacteristicsPanel characteristicsPanel_0;

			// Token: 0x0401190F RID: 71951
			public Item item;
		}

		// Token: 0x0200352B RID: 13611
		[CompilerGenerated]
		public class Class2959<T> where T : CompactCharacteristicPanel
		{
			// Token: 0x06014DDD RID: 85469 RVA: 0x0025A8F4 File Offset: 0x00258AF4
			public bool method_0(ItemAttributeClass attr)
			{
				return this.attribute.Id.Equals(attr.Id);
			}

			// Token: 0x04011910 RID: 71952
			public ItemAttributeClass attribute;
		}

		// Token: 0x0200352C RID: 13612
		[CompilerGenerated]
		public class Class2960
		{
			// Token: 0x06014DDF RID: 85471 RVA: 0x0025A914 File Offset: 0x00258B14
			public float method_0()
			{
				return this.allDurability;
			}

			// Token: 0x06014DE0 RID: 85472 RVA: 0x006FFFBC File Offset: 0x006FE1BC
			public string method_1()
			{
				return Math.Round((double)this.allDurability, 1).ToString(CultureInfo.InvariantCulture);
			}

			// Token: 0x04011911 RID: 71953
			public float allDurability;
		}

		// Token: 0x0200352D RID: 13613
		[CompilerGenerated]
		public class Class2961
		{
			// Token: 0x06014DE2 RID: 85474 RVA: 0x006FFFE4 File Offset: 0x006FE1E4
			public bool method_0(ItemAttributeClass attribute)
			{
				CharacteristicsPanel.Class2962 @class = new CharacteristicsPanel.Class2962();
				@class.attribute = attribute;
				return this.characteristicsPanel_0.item_0.Attributes.Find(new Predicate<ItemAttributeClass>(@class.method_0)) == null;
			}

			// Token: 0x06014DE3 RID: 85475 RVA: 0x00700024 File Offset: 0x006FE224
			public bool method_1(ItemAttributeClass attribute)
			{
				CharacteristicsPanel.Class2963 @class = new CharacteristicsPanel.Class2963();
				@class.attribute = attribute;
				return this.characteristicsPanel_0.item_0.Attributes.Find(new Predicate<ItemAttributeClass>(@class.method_0)) == null && this.newAttributes.Find(new Predicate<ItemAttributeClass>(@class.method_1)) == null;
			}

			// Token: 0x04011912 RID: 71954
			public CharacteristicsPanel characteristicsPanel_0;

			// Token: 0x04011913 RID: 71955
			public List<ItemAttributeClass> newAttributes;
		}

		// Token: 0x0200352E RID: 13614
		[CompilerGenerated]
		public class Class2962
		{
			// Token: 0x06014DE5 RID: 85477 RVA: 0x0025A92C File Offset: 0x00258B2C
			public bool method_0(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x04011914 RID: 71956
			public ItemAttributeClass attribute;
		}

		// Token: 0x0200352F RID: 13615
		[CompilerGenerated]
		public class Class2963
		{
			// Token: 0x06014DE7 RID: 85479 RVA: 0x0025A94C File Offset: 0x00258B4C
			public bool method_0(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x06014DE8 RID: 85480 RVA: 0x0025A964 File Offset: 0x00258B64
			public bool method_1(ItemAttributeClass a)
			{
				return a.Id.Equals(this.attribute.Id);
			}

			// Token: 0x04011915 RID: 71957
			public ItemAttributeClass attribute;
		}
	}
}
