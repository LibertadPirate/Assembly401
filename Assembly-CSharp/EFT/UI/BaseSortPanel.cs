using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E9F RID: 7839
	public abstract class BaseSortPanel<TSortProperty> : UIElement where TSortProperty : struct, Enum
	{
		// Token: 0x140003F0 RID: 1008
		// (add) Token: 0x0600F1B9 RID: 61881 RVA: 0x005D8554 File Offset: 0x005D6754
		// (remove) Token: 0x0600F1BA RID: 61882 RVA: 0x005D858C File Offset: 0x005D678C
		public event Action<TSortProperty, bool> OnSort
		{
			[CompilerGenerated]
			add
			{
				Action<TSortProperty, bool> action = this.action_0;
				Action<TSortProperty, bool> action2;
				do
				{
					action2 = action;
					Action<TSortProperty, bool> value2 = (Action<TSortProperty, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<TSortProperty, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<TSortProperty, bool> action = this.action_0;
				Action<TSortProperty, bool> action2;
				do
				{
					action2 = action;
					Action<TSortProperty, bool> value2 = (Action<TSortProperty, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<TSortProperty, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600F1BB RID: 61883 RVA: 0x005D85C4 File Offset: 0x005D67C4
		public void Show(SerializableEnumDictionary<TSortProperty, FilterButton> buttons, TSortProperty defaultSortingType, bool defaultAscending)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.bool_0 = defaultAscending;
			this.serializableEnumDictionary_0 = buttons;
			this.filterButton_0 = null;
			foreach (KeyValuePair<TSortProperty, FilterButton> keyValuePair in buttons)
			{
				TSortProperty tsortProperty;
				FilterButton filterButton;
				keyValuePair.Deconstruct(out tsortProperty, out filterButton);
				TSortProperty sortType = tsortProperty;
				FilterButton button = filterButton;
				this.method_0(sortType, button);
			}
			this.method_1(defaultSortingType, this.serializableEnumDictionary_0[defaultSortingType]);
		}

		// Token: 0x0600F1BC RID: 61884 RVA: 0x005D8660 File Offset: 0x005D6860
		public void method_0(TSortProperty sortType, FilterButton button)
		{
			BaseSortPanel<TSortProperty>.Class3021 @class = new BaseSortPanel<TSortProperty>.Class3021();
			@class.baseSortPanel_0 = this;
			@class.sortType = sortType;
			@class.button = button;
			@class.button.Show();
			this.UI.SubscribeEvent(@class.button.OnClicked, new UnityAction(@class.method_0));
			this.UI.AddDisposable<FilterButton>(@class.button);
		}

		// Token: 0x0600F1BD RID: 61885 RVA: 0x005D86C8 File Offset: 0x005D68C8
		public void method_1(TSortProperty sortType, FilterButton button)
		{
			if (this.filterButton_0 == button)
			{
				this.bool_0 = !this.bool_0;
			}
			this.filterButton_0 = button;
			if (this.bool_0)
			{
				button.ApplyDescend();
			}
			else
			{
				button.ApplyAscend();
			}
			button.ShowIcon();
			foreach (KeyValuePair<TSortProperty, FilterButton> keyValuePair in this.serializableEnumDictionary_0)
			{
				TSortProperty tsortProperty;
				FilterButton filterButton;
				keyValuePair.Deconstruct(out tsortProperty, out filterButton);
				FilterButton filterButton2 = filterButton;
				if (!(filterButton2 == button))
				{
					filterButton2.HideIcon();
				}
			}
			Action<TSortProperty, bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(sortType, this.bool_0);
		}

		// Token: 0x0600F1BE RID: 61886 RVA: 0x0021A59E File Offset: 0x0021879E
		public BaseSortPanel()
		{
		}

		// Token: 0x0400B854 RID: 47188
		private SerializableEnumDictionary<TSortProperty, FilterButton> serializableEnumDictionary_0;

		// Token: 0x0400B855 RID: 47189
		private FilterButton filterButton_0;

		// Token: 0x0400B856 RID: 47190
		[CompilerGenerated]
		private Action<TSortProperty, bool> action_0;

		// Token: 0x0400B857 RID: 47191
		private bool bool_0;

		// Token: 0x02003592 RID: 13714
		[CompilerGenerated]
		public class Class3021
		{
			// Token: 0x06014F11 RID: 85777 RVA: 0x0025B5C2 File Offset: 0x002597C2
			public void method_0()
			{
				this.baseSortPanel_0.method_1(this.sortType, this.button);
			}

			// Token: 0x04011A4A RID: 72266
			public BaseSortPanel<T> baseSortPanel_0;

			// Token: 0x04011A4B RID: 72267
			public T sortType;

			// Token: 0x04011A4C RID: 72268
			public FilterButton button;
		}
	}
}
