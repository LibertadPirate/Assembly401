using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x0200193A RID: 6458
	public class FastAccess
	{
		// Token: 0x0600C86E RID: 51310 RVA: 0x0055378C File Offset: 0x0055198C
		public FastAccess(InventoryEquipment equipment, Dictionary<EBoundItem, MongoID> boundItems)
		{
			this.BoundCells[EBoundItem.ItemV] = equipment.GetSlot(EquipmentSlot.Scabbard);
			this.BoundCells[EBoundItem.Item1] = equipment.GetSlot(EquipmentSlot.Holster);
			this.BoundCells[EBoundItem.Item2] = equipment.GetSlot(EquipmentSlot.FirstPrimaryWeapon);
			this.BoundCells[EBoundItem.Item3] = equipment.GetSlot(EquipmentSlot.SecondPrimaryWeapon);
			this.BoundItems = new Dictionary<EBoundItem, Item>(boundItems.Count);
			foreach (KeyValuePair<EBoundItem, MongoID> keyValuePair in boundItems)
			{
				EBoundItem eboundItem;
				MongoID mongoID;
				keyValuePair.Deconstruct(out eboundItem, out mongoID);
				EBoundItem eboundItem2 = eboundItem;
				MongoID mongoID2 = mongoID;
				Item value;
				if (equipment.TryFindItem(mongoID2, out value))
				{
					this.BoundItems[eboundItem2] = value;
				}
				else
				{
					Debug.LogError(string.Format("FastAccess item {0} for index {1} not found", mongoID2, eboundItem2));
				}
			}
		}

		// Token: 0x0600C86F RID: 51311 RVA: 0x00553890 File Offset: 0x00551A90
		[CanBeNull]
		public Item GetBoundItem(EBoundItem boundItem)
		{
			Item result;
			if (!this.BoundItems.TryGetValue(boundItem, out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x04009D0B RID: 40203
		public readonly Dictionary<EBoundItem, Slot> BoundCells = GClass866<EBoundItem>.GetDictWith<Slot>();

		// Token: 0x04009D0C RID: 40204
		public readonly Dictionary<EBoundItem, Item> BoundItems;
	}
}
