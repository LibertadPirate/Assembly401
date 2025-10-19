using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.ProfileEditor.UI
{
	// Token: 0x02001540 RID: 5440
	public class SimpleEquipmentItemSelector : UIElement
	{
		// Token: 0x0600ACAE RID: 44206 RVA: 0x0050390C File Offset: 0x00501B0C
		public void Show(string profileName, Item equipped, Item[] items, Action<Item> onItemSelected)
		{
			SimpleEquipmentItemSelector.Class2090 @class = new SimpleEquipmentItemSelector.Class2090();
			@class.onItemSelected = onItemSelected;
			@class.simpleEquipmentItemSelector_0 = this;
			base.ShowGameObject();
			this.inputField.onValueChanged.RemoveListener(new UnityAction<string>(this.method_0));
			this.inputField.onValueChanged.AddListener(new UnityAction<string>(this.method_0));
			this.backButton.interactable = true;
			this.backButton.onClick.RemoveListener(new UnityAction(this.method_1));
			this.backButton.onClick.AddListener(new UnityAction(this.method_1));
			this.clearButton.onClick.RemoveAllListeners();
			this.clearButton.onClick.AddListener(new UnityAction(@class.method_0));
			GameObject[] array = this.listContainer.GetComponentsInChildren<RectTransform>(true).Where(new Func<RectTransform, bool>(@class.method_1)).Select(new Func<RectTransform, GameObject>(SimpleEquipmentItemSelector.Class2089.class2089_0.method_0)).ToArray<GameObject>();
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Object.Destroy(array[i]);
			}
			this.gclass3822_0 = this.UI.AddViewList<Item, DressRoomEquipmentItemView>(items.Where(new Func<Item, bool>(SimpleEquipmentItemSelector.Class2089.class2089_0.method_1)), this.itemTemplate, this.listContainer, new Action<Item, DressRoomEquipmentItemView>(@class.method_2));
			this.Equip(equipped);
		}

		// Token: 0x0600ACAF RID: 44207 RVA: 0x00503A90 File Offset: 0x00501C90
		public void Equip(Item item)
		{
			if (this.gclass3822_0 == null)
			{
				return;
			}
			foreach (KeyValuePair<Item, DressRoomEquipmentItemView> keyValuePair in this.gclass3822_0)
			{
				keyValuePair.Value.SetEquipped(keyValuePair.Key.StringTemplateId == ((item != null) ? item.StringTemplateId : null));
			}
		}

		// Token: 0x0600ACB0 RID: 44208 RVA: 0x00503B0C File Offset: 0x00501D0C
		public void method_0(string value)
		{
			if (this.gclass3822_0 == null)
			{
				return;
			}
			foreach (KeyValuePair<Item, DressRoomEquipmentItemView> keyValuePair in this.gclass3822_0)
			{
				bool active = keyValuePair.Key.Name.Localized(null).ToLower().Contains(value.ToLower()) || keyValuePair.Key.ShortName.Localized(null).ToLower().Contains(value.ToLower());
				keyValuePair.Value.gameObject.SetActive(active);
			}
		}

		// Token: 0x0600ACB1 RID: 44209 RVA: 0x001EAC64 File Offset: 0x001E8E64
		public void method_1()
		{
			this.backButton.interactable = false;
			base.StartCoroutine(this.method_2());
		}

		// Token: 0x0600ACB2 RID: 44210 RVA: 0x001EAC7F File Offset: 0x001E8E7F
		public IEnumerator method_2()
		{
			SimpleEquipmentItemSelector.Class2092 @class = new SimpleEquipmentItemSelector.Class2092(0);
			@class.simpleEquipmentItemSelector_0 = this;
			return @class;
		}

		// Token: 0x04008AE7 RID: 35559
		[SerializeField]
		private RectTransform listContainer;

		// Token: 0x04008AE8 RID: 35560
		[SerializeField]
		private DressRoomEquipmentItemView itemTemplate;

		// Token: 0x04008AE9 RID: 35561
		[SerializeField]
		private Button clearButton;

		// Token: 0x04008AEA RID: 35562
		[SerializeField]
		private Button backButton;

		// Token: 0x04008AEB RID: 35563
		[SerializeField]
		private ValidationInputField inputField;

		// Token: 0x04008AEC RID: 35564
		private GClass3822<Item, DressRoomEquipmentItemView> gclass3822_0;

		// Token: 0x02002ED7 RID: 11991
		[CompilerGenerated]
		[Serializable]
		public class Class2089
		{
			// Token: 0x0601376D RID: 79725 RVA: 0x0024B640 File Offset: 0x00249840
			public GameObject method_0(RectTransform x)
			{
				return x.gameObject;
			}

			// Token: 0x0601376E RID: 79726 RVA: 0x0024B648 File Offset: 0x00249848
			public bool method_1(Item x)
			{
				return x != null;
			}

			// Token: 0x04010350 RID: 66384
			public static readonly SimpleEquipmentItemSelector.Class2089 class2089_0 = new SimpleEquipmentItemSelector.Class2089();

			// Token: 0x04010351 RID: 66385
			public static Func<RectTransform, GameObject> func_0;

			// Token: 0x04010352 RID: 66386
			public static Func<Item, bool> func_1;
		}

		// Token: 0x02002ED8 RID: 11992
		[CompilerGenerated]
		public class Class2090
		{
			// Token: 0x06013770 RID: 79728 RVA: 0x0024B656 File Offset: 0x00249856
			public void method_0()
			{
				Action<Item> action = this.onItemSelected;
				if (action == null)
				{
					return;
				}
				action(null);
			}

			// Token: 0x06013771 RID: 79729 RVA: 0x0024B669 File Offset: 0x00249869
			public bool method_1(RectTransform x)
			{
				return x != this.simpleEquipmentItemSelector_0.listContainer;
			}

			// Token: 0x06013772 RID: 79730 RVA: 0x006CB06C File Offset: 0x006C926C
			public void method_2(Item item, DressRoomEquipmentItemView itemView)
			{
				SimpleEquipmentItemSelector.Class2091 @class = new SimpleEquipmentItemSelector.Class2091();
				@class.class2090_0 = this;
				@class.item = item;
				itemView.Show(@class.item, new Action(@class.method_0));
			}

			// Token: 0x04010353 RID: 66387
			public Action<Item> onItemSelected;

			// Token: 0x04010354 RID: 66388
			public SimpleEquipmentItemSelector simpleEquipmentItemSelector_0;
		}

		// Token: 0x02002ED9 RID: 11993
		[CompilerGenerated]
		public class Class2091
		{
			// Token: 0x06013774 RID: 79732 RVA: 0x0024B684 File Offset: 0x00249884
			public void method_0()
			{
				Action<Item> onItemSelected = this.class2090_0.onItemSelected;
				if (onItemSelected == null)
				{
					return;
				}
				onItemSelected(this.item);
			}

			// Token: 0x04010355 RID: 66389
			public Item item;

			// Token: 0x04010356 RID: 66390
			public SimpleEquipmentItemSelector.Class2090 class2090_0;
		}
	}
}
