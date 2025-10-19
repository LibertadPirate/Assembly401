using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F26 RID: 7974
	public class QuestItemsUnloadWindow : BaseMessageWindow
	{
		// Token: 0x0600F5AE RID: 62894 RVA: 0x0021D76E File Offset: 0x0021B96E
		public void Start()
		{
			this._moveOutAll.OnClick.AddListener(new UnityAction(this.method_8));
		}

		// Token: 0x0600F5AF RID: 62895 RVA: 0x0021D78C File Offset: 0x0021B98C
		public bool TryShow(InventoryController inventoryController, AbstractQuestControllerClass questController, Profile profile, out GClass3834 context)
		{
			context = null;
			if (this.Open)
			{
				return false;
			}
			context = this.Show(inventoryController, questController, profile);
			return this.dictionary_0.Count > 0;
		}

		// Token: 0x0600F5B0 RID: 62896 RVA: 0x005E95D8 File Offset: 0x005E77D8
		public GClass3834 Show(InventoryController inventoryController, AbstractQuestControllerClass questController, Profile profile)
		{
			this.inventoryController_0 = inventoryController;
			GClass3834 result = base.Show("QuestItemNotification/Caption".Localized(null), true);
			this.method_7();
			Item[] array = profile.Inventory.QuestRaidItems.SingleItemAsEnumerable<StashItemClass>().GetAllItemsFromCollections().ToArray<Item>();
			Dictionary<string, QuestClass> dictionary = this.method_3(questController);
			foreach (Item item in array)
			{
				QuestClass targetQuest;
				QuestItemRow value;
				if (item.QuestItem && dictionary.TryGetValue(item.TemplateId, out targetQuest) && this.method_4(targetQuest, item, out value))
				{
					this.dictionary_0.Add(item, value);
				}
			}
			if (this.dictionary_0.Count == 0)
			{
				this.Accept();
			}
			return result;
		}

		// Token: 0x0600F5B1 RID: 62897 RVA: 0x005E968C File Offset: 0x005E788C
		public Dictionary<string, QuestClass> method_3(AbstractQuestControllerClass questController)
		{
			this.dictionary_1.Clear();
			foreach (QuestClass questClass in questController.Quests)
			{
				foreach (GClass1631 gclass in questClass.Conditions.Values)
				{
					foreach (Condition condition in gclass)
					{
						ConditionZone conditionZone = condition as ConditionZone;
						if (conditionZone != null)
						{
							foreach (string key in conditionZone.target)
							{
								this.dictionary_1.TryAdd(key, questClass);
							}
						}
						else
						{
							ConditionItem conditionItem = condition as ConditionItem;
							if (conditionItem != null)
							{
								foreach (string key2 in conditionItem.target)
								{
									this.dictionary_1.TryAdd(key2, questClass);
								}
							}
						}
					}
				}
			}
			return this.dictionary_1;
		}

		// Token: 0x0600F5B2 RID: 62898 RVA: 0x005E980C File Offset: 0x005E7A0C
		public bool method_4(QuestClass targetQuest, Item item, out QuestItemRow questItemRow)
		{
			QuestItemsUnloadWindow.Class3130 @class = new QuestItemsUnloadWindow.Class3130();
			@class.questItemsUnloadWindow_0 = this;
			@class.item = item;
			questItemRow = null;
			if (!@class.item.QuestItem)
			{
				return false;
			}
			if (this.dictionary_0.ContainsKey(@class.item))
			{
				return false;
			}
			@class.view = UnityEngine.Object.Instantiate<QuestItemRow>(this._questItemRowOriginal, this._container, false);
			@class.view.Show(targetQuest, @class.item, false, new Action(@class.method_0));
			questItemRow = @class.view;
			return true;
		}

		// Token: 0x0600F5B3 RID: 62899 RVA: 0x005E9894 File Offset: 0x005E7A94
		public Task method_5()
		{
			QuestItemsUnloadWindow.Struct1156 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.questItemsUnloadWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<QuestItemsUnloadWindow.Struct1156>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F5B4 RID: 62900 RVA: 0x005E98D8 File Offset: 0x005E7AD8
		public Task method_6(KeyValuePair<Item, QuestItemRow> pair)
		{
			QuestItemsUnloadWindow.Struct1155 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.questItemsUnloadWindow_0 = this;
			@struct.pair = pair;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<QuestItemsUnloadWindow.Struct1155>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F5B5 RID: 62901 RVA: 0x005E9924 File Offset: 0x005E7B24
		public void method_7()
		{
			this._moveOutAll.Interactable = true;
			foreach (QuestItemRow questItemRow in this.dictionary_0.Values)
			{
				if (!(questItemRow == null))
				{
					UnityEngine.Object.Destroy(questItemRow.gameObject);
				}
			}
			this.dictionary_0.Clear();
		}

		// Token: 0x0600F5B7 RID: 62903 RVA: 0x0021D7D4 File Offset: 0x0021B9D4
		[CompilerGenerated]
		public void method_8()
		{
			this.method_5().HandleExceptions();
		}

		// Token: 0x0400BCA5 RID: 48293
		[SerializeField]
		private QuestItemRow _questItemRowOriginal;

		// Token: 0x0400BCA6 RID: 48294
		[SerializeField]
		private Transform _container;

		// Token: 0x0400BCA7 RID: 48295
		[SerializeField]
		private DefaultUIButton _moveOutAll;

		// Token: 0x0400BCA8 RID: 48296
		private Dictionary<Item, QuestItemRow> dictionary_0 = new Dictionary<Item, QuestItemRow>();

		// Token: 0x0400BCA9 RID: 48297
		private InventoryController inventoryController_0;

		// Token: 0x0400BCAA RID: 48298
		private Dictionary<string, QuestClass> dictionary_1 = new Dictionary<string, QuestClass>();

		// Token: 0x0200363A RID: 13882
		[CompilerGenerated]
		public class Class3130
		{
			// Token: 0x060150C5 RID: 86213 RVA: 0x0025CC29 File Offset: 0x0025AE29
			public void method_0()
			{
				this.questItemsUnloadWindow_0.method_6(new KeyValuePair<Item, QuestItemRow>(this.item, this.view)).HandleExceptions();
			}

			// Token: 0x04011C98 RID: 72856
			public QuestItemsUnloadWindow questItemsUnloadWindow_0;

			// Token: 0x04011C99 RID: 72857
			public Item item;

			// Token: 0x04011C9A RID: 72858
			public QuestItemRow view;
		}
	}
}
