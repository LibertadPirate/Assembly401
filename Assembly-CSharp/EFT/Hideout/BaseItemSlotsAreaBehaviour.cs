using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013EC RID: 5100
	public abstract class BaseItemSlotsAreaBehaviour : GClass2447, GInterface255
	{
		// Token: 0x14000276 RID: 630
		// (add) Token: 0x0600A418 RID: 42008 RVA: 0x004ED978 File Offset: 0x004EBB78
		// (remove) Token: 0x0600A419 RID: 42009 RVA: 0x004ED9B0 File Offset: 0x004EBBB0
		public event Action<Item, int> OnItemInSlotChanged
		{
			[CompilerGenerated]
			add
			{
				Action<Item, int> action = this.action_0;
				Action<Item, int> action2;
				do
				{
					action2 = action;
					Action<Item, int> value2 = (Action<Item, int>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, int> action = this.action_0;
				Action<Item, int> action2;
				do
				{
					action2 = action;
					Action<Item, int> value2 = (Action<Item, int>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700186A RID: 6250
		// (get) Token: 0x0600A41A RID: 42010 RVA: 0x001E4E7C File Offset: 0x001E307C
		// (set) Token: 0x0600A41B RID: 42011 RVA: 0x001E4E84 File Offset: 0x001E3084
		public Item[] UsingItems { get; set; }

		// Token: 0x1700186B RID: 6251
		// (get) Token: 0x0600A41C RID: 42012 RVA: 0x001E4E8D File Offset: 0x001E308D
		public bool Changeable
		{
			get
			{
				return !base.Data.Template.TakeFromSlotLocked;
			}
		}

		// Token: 0x0600A41D RID: 42013 RVA: 0x004ED9E8 File Offset: 0x004EBBE8
		public void InitializeItemSlots(GClass2204 profileInfo)
		{
			int numberOfSlots = base.Slots.NumberOfSlots;
			Item[] array = new Item[numberOfSlots];
			int num = 0;
			while (num < profileInfo.Slots.Length && num < numberOfSlots)
			{
				GClass2426 gclass = profileInfo.Slots[num];
				if (((gclass != null) ? gclass.Items : null) != null && gclass.Items.Length != 0)
				{
					Dictionary<string, Item> items = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(gclass.Items, false, null).Items;
					try
					{
						Item value = items.FirstOrDefault<KeyValuePair<string, Item>>().Value;
						array[num] = value;
						if (value != null)
						{
							this.OnInitializeItemInserted(value, num);
						}
					}
					catch (IndexOutOfRangeException arg)
					{
						Debug.LogError(string.Format("Error loading item from slot {0}: {1}", num, arg));
					}
				}
				num++;
			}
			this.UsingItems = new Item[numberOfSlots];
			this.SetItems(array);
		}

		// Token: 0x0600A41E RID: 42014 RVA: 0x004EDAC8 File Offset: 0x004EBCC8
		public virtual void SetItems(Item[] installedSupplies)
		{
			for (int i = 0; i < this.UsingItems.Length; i++)
			{
				if (installedSupplies.Length <= i)
				{
					this.UsingItems[i] = null;
				}
				else
				{
					this.UsingItems[i] = installedSupplies[i];
				}
			}
		}

		// Token: 0x0600A41F RID: 42015 RVA: 0x004EDB04 File Offset: 0x004EBD04
		public virtual void InstallConsumableItems(Item[] installedSupplies)
		{
			int num = Math.Min(installedSupplies.Length, this.UsingItems.Length);
			Item[] array = new Item[this.UsingItems.Length];
			for (int i = 0; i < num; i++)
			{
				Item item = installedSupplies[i];
				if (item != null && this.CanAcceptItem(item))
				{
					array[i] = item;
				}
			}
			this.SetItems(array);
			for (int j = 0; j < this.UsingItems.Length; j++)
			{
				Action<Item, int> action = this.action_0;
				if (action != null)
				{
					action(this.UsingItems[j], j);
				}
			}
		}

		// Token: 0x0600A420 RID: 42016 RVA: 0x001E4EA2 File Offset: 0x001E30A2
		public virtual bool IsItemMatchesFilters(Item item)
		{
			return base.Slots.Filters.Contains(item.TemplateId);
		}

		// Token: 0x0600A421 RID: 42017 RVA: 0x001E4EBA File Offset: 0x001E30BA
		public virtual void OnInitializeItemInserted(Item item, int slotIndex)
		{
		}

		// Token: 0x0600A422 RID: 42018 RVA: 0x001E4EBC File Offset: 0x001E30BC
		public virtual void OnItemRemoved(Item item, int slotIndex)
		{
		}

		// Token: 0x0600A423 RID: 42019
		public abstract bool CanAcceptItem(Item item);

		// Token: 0x0600A424 RID: 42020 RVA: 0x001E4EBE File Offset: 0x001E30BE
		public BaseItemSlotsAreaBehaviour()
		{
		}

		// Token: 0x04008513 RID: 34067
		[CompilerGenerated]
		private Action<Item, int> action_0;

		// Token: 0x04008514 RID: 34068
		[CompilerGenerated]
		[NonSerialized]
		public Item[] Item_0;
	}
}
