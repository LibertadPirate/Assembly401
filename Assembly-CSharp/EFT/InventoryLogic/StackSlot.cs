using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x0200192E RID: 6446
	public class StackSlot : IContainer, IItemContainer
	{
		// Token: 0x17002080 RID: 8320
		// (get) Token: 0x0600C828 RID: 51240 RVA: 0x001FC02D File Offset: 0x001FA22D
		public string ID { get; }

		// Token: 0x17002081 RID: 8321
		// (get) Token: 0x0600C829 RID: 51241 RVA: 0x001FC035 File Offset: 0x001FA235
		// (set) Token: 0x0600C82A RID: 51242 RVA: 0x001FC03D File Offset: 0x001FA23D
		public ItemFilter[] Filters { get; set; }

		// Token: 0x17002082 RID: 8322
		// (get) Token: 0x0600C82B RID: 51243 RVA: 0x005529D0 File Offset: 0x00550BD0
		public int Count
		{
			get
			{
				int count = this.Items_1.Count;
				if (count == 0)
				{
					return 0;
				}
				int num = 0;
				for (int i = 0; i < count; i++)
				{
					num += this.Items_1[i].StackObjectsCount;
				}
				return num;
			}
		}

		// Token: 0x17002083 RID: 8323
		// (get) Token: 0x0600C82C RID: 51244 RVA: 0x001FC046 File Offset: 0x001FA246
		public IEnumerable<Item> Items
		{
			get
			{
				return this.Items_1;
			}
		}

		// Token: 0x0600C82D RID: 51245 RVA: 0x00552A14 File Offset: 0x00550C14
		public bool TryFindItem(Func<Item, bool> predicate, out Item result)
		{
			for (int i = 0; i < this.Items_1.Count; i++)
			{
				Item item = this.Items_1[i];
				if (predicate(item))
				{
					result = item;
					return true;
				}
				GClass3248 gclass = item as GClass3248;
				if (gclass != null && gclass.TryFindItem(predicate, out result))
				{
					return true;
				}
			}
			result = null;
			return false;
		}

		// Token: 0x17002084 RID: 8324
		// (get) Token: 0x0600C82E RID: 51246 RVA: 0x001FC04E File Offset: 0x001FA24E
		[CanBeNull]
		public Item Last
		{
			get
			{
				if (this.Items_1.Count == 0)
				{
					return null;
				}
				return this.Items_1[this.Items_1.Count - 1];
			}
		}

		// Token: 0x0600C82F RID: 51247 RVA: 0x00552A6C File Offset: 0x00550C6C
		public bool TryFindItem(string itemId, out Item item)
		{
			foreach (Item item2 in this.Items_1)
			{
				if (item2.Id == itemId)
				{
					item = item2;
					return true;
				}
				GClass3248 gclass = item2 as GClass3248;
				if (gclass != null && gclass.TryFindItem(itemId, out item))
				{
					return true;
				}
			}
			item = null;
			return false;
		}

		// Token: 0x17002085 RID: 8325
		// (get) Token: 0x0600C830 RID: 51248 RVA: 0x001FC077 File Offset: 0x001FA277
		public Item ParentItem { get; }

		// Token: 0x17002086 RID: 8326
		// (get) Token: 0x0600C831 RID: 51249 RVA: 0x001FC07F File Offset: 0x001FA27F
		public EParentMergeType MergeContainerWithChildren
		{
			get
			{
				return EParentMergeType.InheritFromItem;
			}
		}

		// Token: 0x0600C832 RID: 51250 RVA: 0x001FC082 File Offset: 0x001FA282
		public StackSlot(string id, int maxCount, ItemFilter[] filters)
		{
			this.ID = id;
			this.MaxCount = maxCount;
			this.Filters = filters;
		}

		// Token: 0x0600C833 RID: 51251 RVA: 0x001FC0AA File Offset: 0x001FA2AA
		public StackSlot(StackSlot stackSlot, Item parentItem)
		{
			this.ID = stackSlot.ID;
			this.ParentItem = parentItem;
			this.Filters = stackSlot.Filters;
			this.MaxCount = stackSlot.MaxCount;
		}

		// Token: 0x0600C834 RID: 51252 RVA: 0x00552AEC File Offset: 0x00550CEC
		public void AddAtPosition(Item item, int position)
		{
			Item item2;
			if (this.DeserializationList != null && this.DeserializationList.TryGetValue(position, out item2))
			{
				string[] array = new string[9];
				array[0] = "Trying to add ";
				array[1] = ((item != null) ? item.ToString() : null);
				array[2] = " to slot ";
				array[3] = ((this != null) ? this.ToString() : null);
				array[4] = " at position ";
				array[5] = position.ToString();
				array[6] = " but the slot already contains ";
				int num = 7;
				Item item3 = item2;
				array[num] = ((item3 != null) ? item3.ToString() : null);
				array[8] = " at this position.";
				throw new GException16(string.Concat(array));
			}
			this.DeserializationList = this.DeserializationList.AddElement(position, item);
		}

		// Token: 0x0600C835 RID: 51253 RVA: 0x00552B9C File Offset: 0x00550D9C
		public GStruct155 FinalizeDeserialization()
		{
			int num = 0;
			GStruct155 result = default(GStruct155);
			foreach (KeyValuePair<int, Item> keyValuePair in this.DeserializationList.EmptyIfNull<KeyValuePair<int, Item>>())
			{
				if (keyValuePair.Key != num)
				{
					throw new GException16("Slot " + ((this != null) ? this.ToString() : null) + " expects an item at position " + num.ToString());
				}
				num++;
				GStruct154<GClass3414> gstruct = this.Add(keyValuePair.Value, false);
				if (!gstruct.Succeeded)
				{
					result = gstruct.Error;
					break;
				}
			}
			this.DeserializationList.Clear();
			return result;
		}

		// Token: 0x0600C836 RID: 51254 RVA: 0x00552C60 File Offset: 0x00550E60
		public GStruct156<int> GetMaxAddCount(Item item)
		{
			if (this.Items_1.Contains(item))
			{
				Debug.LogError("Attempt to add already added ammo to mag");
				return new GClass1584(item, this);
			}
			if (!this.CheckCompatibility(item))
			{
				return new GClass1585(item, this);
			}
			return Mathf.Min(this.MaxCount - this.Count, item.StackObjectsCount);
		}

		// Token: 0x0600C837 RID: 51255 RVA: 0x001FC0E8 File Offset: 0x001FA2E8
		public bool TryFindLocationForItem(Item item, out ItemAddress location)
		{
			location = null;
			return false;
		}

		// Token: 0x0600C838 RID: 51256 RVA: 0x001FC0EE File Offset: 0x001FA2EE
		public bool CheckCompatibility(Item item)
		{
			return this.Filters.CheckItemFilter(item);
		}

		// Token: 0x0600C839 RID: 51257 RVA: 0x00552CC8 File Offset: 0x00550EC8
		public GStruct154<GClass3414> Add(Item item, bool simulate)
		{
			GStruct156<int> maxAddCount = this.GetMaxAddCount(item);
			if (maxAddCount.Failed)
			{
				return maxAddCount.Error;
			}
			if (maxAddCount.Value != item.StackObjectsCount)
			{
				return new GClass1586(item, this, this.MaxCount - this.Count);
			}
			ItemAddress itemAddress = this.CreateItemAddress();
			if (simulate)
			{
				return new GClass3414(item, itemAddress, item.StackObjectsCount, true);
			}
			if (item.CurrentAddress != null)
			{
				throw new GException16(string.Format("Trying to add {0} to {1} when it is already in {2}", item, this, item.Parent));
			}
			this.Items_1.Add(item);
			item.CurrentAddress = itemAddress;
			return new GClass3414(item, itemAddress, item.StackObjectsCount, false);
		}

		// Token: 0x0600C83A RID: 51258 RVA: 0x00552D80 File Offset: 0x00550F80
		public GStruct154<GClass3413> Remove(Item item, bool simulate)
		{
			if (this.Items_1.IndexOf(item) != this.Items_1.Count - 1)
			{
				return new GClass1587(item, this);
			}
			ItemAddress parent = item.Parent;
			if (simulate)
			{
				return new GClass3413(item, parent, true);
			}
			this.Items_1.RemoveAt(this.Items_1.Count - 1);
			item.CurrentAddress = null;
			return new GClass3413(item, parent, false);
		}

		// Token: 0x0600C83B RID: 51259 RVA: 0x00552DFC File Offset: 0x00550FFC
		public GStruct154<GInterface424> PopTo(TraderControllerClass itemController, ItemAddress to)
		{
			if (this.Count <= 0)
			{
				return new GClass1522("Nothing to pop");
			}
			Item item = this.Items_1.Last<Item>();
			int stackObjectsCount = item.StackObjectsCount;
			if (stackObjectsCount == 1)
			{
				return InteractionsHandlerClass.Move(item, to, itemController, false).Cast<GClass3411, GInterface424>();
			}
			if (stackObjectsCount > 1)
			{
				return InteractionsHandlerClass.SplitExact(item, 1, to, itemController, itemController, false).Cast<GClass3424, GInterface424>();
			}
			return new GClass1522("Nothing to pop");
		}

		// Token: 0x0600C83C RID: 51260 RVA: 0x00552E6C File Offset: 0x0055106C
		public GStruct154<GInterface424> PopToNowhere(TraderControllerClass itemController)
		{
			if (this.Count <= 0)
			{
				return new GClass1522("Nothing to pop");
			}
			Item item = this.Items_1.Last<Item>();
			int stackObjectsCount = item.StackObjectsCount;
			if (stackObjectsCount == 1)
			{
				return InteractionsHandlerClass.Remove(item, itemController, false).Cast<GClass3410, GInterface424>();
			}
			if (stackObjectsCount > 1)
			{
				return InteractionsHandlerClass.SplitToNowhere(item, 1, itemController, itemController, false).Cast<GClass3422, GInterface424>();
			}
			return new GClass1522("Nothing to pop");
		}

		// Token: 0x0600C83D RID: 51261 RVA: 0x00552EDC File Offset: 0x005510DC
		public Item GetItemAtPosition(int index)
		{
			if (index >= this.Count)
			{
				throw new IndexOutOfRangeException();
			}
			int num = 0;
			foreach (Item item in this.Items_1)
			{
				num += item.StackObjectsCount;
				if (index < num)
				{
					return item;
				}
			}
			throw new GException16("Item not found for index: " + index.ToString());
		}

		// Token: 0x0600C83E RID: 51262 RVA: 0x00552F64 File Offset: 0x00551164
		public int GetItemPosition(Item testedItem)
		{
			for (int i = 0; i < this.Items_1.Count; i++)
			{
				if (testedItem.Equals(this.Items_1[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600C83F RID: 51263 RVA: 0x001FC0FC File Offset: 0x001FA2FC
		public ItemAddress CreateItemAddress()
		{
			return new StackSlot.Class2457(this);
		}

		// Token: 0x0600C840 RID: 51264 RVA: 0x001FC104 File Offset: 0x001FA304
		public ItemAddress CreateItemAddress_1(GClass1950 descriptor)
		{
			return this.CreateItemAddress();
		}

		// Token: 0x0600C841 RID: 51265 RVA: 0x001FC10C File Offset: 0x001FA30C
		public override string ToString()
		{
			return string.Format("StackSlot {0} in {1}", this.ID, this.ParentItem);
		}

		// Token: 0x0600C842 RID: 51266 RVA: 0x00552FA0 File Offset: 0x005511A0
		public int GetHashSum()
		{
			int num = 17;
			num = 391 + this.ParentItem.Id.GetHashCode();
			num = num * 23 + this.ID.GetHashCode();
			foreach (Item item in this.Items_1)
			{
				num = num * 23 + item.GetHashSum();
			}
			return num;
		}

		// Token: 0x04009CCA RID: 40138
		public readonly int MaxCount;

		// Token: 0x04009CCB RID: 40139
		[NonSerialized]
		public List<Item> Items_1 = new List<Item>();

		// Token: 0x04009CCC RID: 40140
		[NonSerialized]
		public SortedList<int, Item> DeserializationList;

		// Token: 0x0200311E RID: 12574
		public class Class2457 : GClass3392
		{
			// Token: 0x06013ECA RID: 81610 RVA: 0x0025081F File Offset: 0x0024EA1F
			public Class2457(StackSlot stackSlot) : base(stackSlot)
			{
			}
		}
	}
}
