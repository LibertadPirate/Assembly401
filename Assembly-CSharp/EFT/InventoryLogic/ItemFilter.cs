using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Sirenix.Utilities;

namespace EFT.InventoryLogic
{
	// Token: 0x0200192A RID: 6442
	public class ItemFilter
	{
		// Token: 0x0600C7EC RID: 51180 RVA: 0x001FBE08 File Offset: 0x001FA008
		public ItemFilter()
		{
		}

		// Token: 0x0600C7ED RID: 51181 RVA: 0x001FBE10 File Offset: 0x001FA010
		public ItemFilter(IEnumerable<ItemFilter> itemFilters)
		{
			this.method_0(itemFilters);
		}

		// Token: 0x0600C7EE RID: 51182 RVA: 0x001FBE1F File Offset: 0x001FA01F
		public bool CheckItemFilter(Item item)
		{
			return ItemFilter.CheckItem(item, this.Filter);
		}

		// Token: 0x0600C7EF RID: 51183 RVA: 0x001FBE2D File Offset: 0x001FA02D
		public bool CheckItemExcludedFilter(Item item)
		{
			return this.ExcludedFilter == null || this.ExcludedFilter.Length == 0 || !ItemFilter.CheckItem(item, this.ExcludedFilter);
		}

		// Token: 0x0600C7F0 RID: 51184 RVA: 0x00551DC8 File Offset: 0x0054FFC8
		public static bool CheckItem(Item item, MongoID[] acceptableNodes)
		{
			foreach (MongoID mongoID in acceptableNodes)
			{
				if (item.TemplateId == mongoID)
				{
					return true;
				}
				if (TemplateIdToObjectMappingsClass.TypeTable.ContainsKey(mongoID) && TemplateIdToObjectMappingsClass.TypeTable[mongoID].IsInstanceOfType(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C7F1 RID: 51185 RVA: 0x00551E2C File Offset: 0x0055002C
		public void method_0(IEnumerable<ItemFilter> filters)
		{
			HashSet<MongoID> hashSet = new HashSet<MongoID>();
			HashSet<MongoID> hashSet2 = new HashSet<MongoID>();
			foreach (ItemFilter itemFilter in filters)
			{
				if (!itemFilter.Filter.IsNullOrEmpty<MongoID>())
				{
					hashSet.AddRange(itemFilter.Filter);
				}
				if (!itemFilter.ExcludedFilter.IsNullOrEmpty<MongoID>())
				{
					hashSet2.AddRange(itemFilter.ExcludedFilter);
				}
				MongoID? plate = this.Plate;
				this.Plate = ((plate != null) ? plate : itemFilter.Plate);
			}
			this.Filter = hashSet.ToArray<MongoID>();
			this.ExcludedFilter = hashSet2.ToArray<MongoID>();
		}

		// Token: 0x04009CAA RID: 40106
		public bool bluntDamageReduceFromSoftArmor;

		// Token: 0x04009CAB RID: 40107
		public bool locked;

		// Token: 0x04009CAC RID: 40108
		public MongoID[] Filter;

		// Token: 0x04009CAD RID: 40109
		[JsonProperty("Plate")]
		public MongoID? Plate;

		// Token: 0x04009CAE RID: 40110
		[CanBeNull]
		public EBodyPartColliderType[] armorColliders;

		// Token: 0x04009CAF RID: 40111
		[CanBeNull]
		public EArmorPlateCollider[] armorPlateColliders;

		// Token: 0x04009CB0 RID: 40112
		[CanBeNull]
		public MongoID[] ExcludedFilter;
	}
}
