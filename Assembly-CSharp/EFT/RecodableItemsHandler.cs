using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x02001027 RID: 4135
	public class RecodableItemsHandler
	{
		// Token: 0x0600800E RID: 32782 RVA: 0x00476AB0 File Offset: 0x00474CB0
		public RecodableItemsHandler(Player player)
		{
			this.RecodableItems = new List<GInterface412>();
			this.Player = player;
			this.Player.InventoryController.AddItemEvent += this.method_1;
			this.Player.InventoryController.RemoveItemEvent += this.method_2;
			this.method_0();
		}

		// Token: 0x0600800F RID: 32783 RVA: 0x00476B14 File Offset: 0x00474D14
		public void method_0()
		{
			foreach (Item item in this.Player.Profile.Inventory.GetPlayerItems(EPlayerItems.Equipment))
			{
				if (item is GInterface412)
				{
					GInterface412 ginterface = (GInterface412)item;
					if (ginterface != null)
					{
						ginterface.InitializeHandler(this.Player);
					}
					this.RecodableItems.Add((GInterface412)item);
				}
			}
		}

		// Token: 0x06008010 RID: 32784 RVA: 0x00476B9C File Offset: 0x00474D9C
		public void method_1(GEventArgs2 args)
		{
			if (args.Item is GInterface412)
			{
				GInterface412 ginterface = (GInterface412)args.Item;
				if (ginterface != null)
				{
					ginterface.OnAddRecodableItem(this.Player);
				}
				this.RecodableItems.Add(ginterface);
			}
		}

		// Token: 0x06008011 RID: 32785 RVA: 0x00476BE0 File Offset: 0x00474DE0
		public void method_2(GEventArgs3 args)
		{
			if (args.Item is GInterface412)
			{
				GInterface412 ginterface = (GInterface412)args.Item;
				if (ginterface != null)
				{
					ginterface.OnRemoveRecodableItem();
				}
				this.RecodableItems.Remove(ginterface);
			}
		}

		// Token: 0x06008012 RID: 32786 RVA: 0x00476C1C File Offset: 0x00474E1C
		public T GetRecodableComponent<T>() where T : RecodableComponent
		{
			foreach (GInterface412 ginterface in this.RecodableItems)
			{
				if (ginterface is GInterface411<T>)
				{
					return ((GInterface411<T>)ginterface).GetRecodableComponent();
				}
			}
			return default(T);
		}

		// Token: 0x06008013 RID: 32787 RVA: 0x00476C8C File Offset: 0x00474E8C
		public bool TryToGetRecodableComponent<T>(out T component) where T : RecodableComponent
		{
			component = default(T);
			foreach (GInterface412 ginterface in this.RecodableItems)
			{
				if (ginterface is GInterface411<T>)
				{
					component = ((GInterface411<T>)ginterface).GetRecodableComponent();
					return true;
				}
			}
			return false;
		}

		// Token: 0x06008014 RID: 32788 RVA: 0x00476D00 File Offset: 0x00474F00
		public List<T> GetRecodableComponents<T>() where T : RecodableComponent
		{
			List<T> list = new List<T>();
			foreach (GInterface412 ginterface in this.RecodableItems)
			{
				if (ginterface is GInterface411<T>)
				{
					list.Add(((GInterface411<T>)ginterface).GetRecodableComponent());
				}
			}
			return list;
		}

		// Token: 0x04006C40 RID: 27712
		[NonSerialized]
		public Player Player;

		// Token: 0x04006C41 RID: 27713
		[NonSerialized]
		public List<GInterface412> RecodableItems;
	}
}
