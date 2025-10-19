using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001462 RID: 5218
	public class StashItemModelSpawnPoint : MonoBehaviour
	{
		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x0600A72C RID: 42796 RVA: 0x001E7098 File Offset: 0x001E5298
		public bool IsEmpty
		{
			get
			{
				return this._items.IsNullOrEmpty<StashItemModel>();
			}
		}

		// Token: 0x0600A72D RID: 42797 RVA: 0x001E70A5 File Offset: 0x001E52A5
		public bool HasItem(StashItemModel item)
		{
			return this._items.Contains(item);
		}

		// Token: 0x0600A72E RID: 42798 RVA: 0x001E70B3 File Offset: 0x001E52B3
		public void AddItem(StashItemModel item)
		{
			if (!this.HasItem(item))
			{
				this._items.Add(item);
			}
		}

		// Token: 0x0600A72F RID: 42799 RVA: 0x001E70CA File Offset: 0x001E52CA
		public virtual void RemoveItem(StashItemModel item)
		{
			this._items.Remove(item);
		}

		// Token: 0x0600A730 RID: 42800 RVA: 0x001E70D9 File Offset: 0x001E52D9
		public virtual void Clear()
		{
			this._items.Clear();
		}

		// Token: 0x04008724 RID: 34596
		protected readonly List<StashItemModel> _items = new List<StashItemModel>();
	}
}
