using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x0200134C RID: 4940
	public class NightVisionMount : MonoBehaviour, GInterface236, IOnItemAdded, GInterface179, IOnItemRemoved
	{
		// Token: 0x06009E6A RID: 40554 RVA: 0x001E13B4 File Offset: 0x001DF5B4
		public void Init(Item item, bool isAnimated)
		{
			this.item_0 = item;
			this.method_1(true);
			if (item.CurrentAddress == null)
			{
				return;
			}
			this.iitemOwner_0 = item.Parent.GetOwnerOrNull();
			IItemOwner itemOwner = this.iitemOwner_0;
			if (itemOwner == null)
			{
				return;
			}
			itemOwner.RegisterView(this);
		}

		// Token: 0x06009E6B RID: 40555 RVA: 0x001E13EF File Offset: 0x001DF5EF
		public void OnItemRemoved(GEventArgs3 obj)
		{
			if (obj.Status == CommandStatus.Succeed && obj.From is GClass3391)
			{
				this.method_0(obj.From.Container);
			}
		}

		// Token: 0x06009E6C RID: 40556 RVA: 0x001E1418 File Offset: 0x001DF618
		public void OnItemAdded(GEventArgs2 obj)
		{
			if (obj.Status == CommandStatus.Succeed && obj.To is GClass3391)
			{
				this.method_0(obj.To.Container);
			}
		}

		// Token: 0x06009E6D RID: 40557 RVA: 0x001E1441 File Offset: 0x001DF641
		public void method_0(EFT.InventoryLogic.IContainer slot)
		{
			if (this.slot_0.Contains(slot))
			{
				this.method_1(false);
			}
		}

		// Token: 0x06009E6E RID: 40558 RVA: 0x004DD454 File Offset: 0x004DB654
		public void method_1(bool initial)
		{
			this.slot_0 = ((this.item_0 is CompoundItem) ? ((CompoundItem)this.item_0).AllSlots.ToArray<Slot>() : Array.Empty<Slot>());
			TogglableComponent togglableComponent = this.item_0.GetItemComponentsInChildren(true).FirstOrDefault<TogglableComponent>();
			this.method_2(togglableComponent, initial);
		}

		// Token: 0x06009E6F RID: 40559 RVA: 0x004DD4AC File Offset: 0x004DB6AC
		public void method_2([CanBeNull] TogglableComponent togglableComponent, bool initial)
		{
			if (togglableComponent == this.togglableComponent_0)
			{
				return;
			}
			if (this.togglableComponent_0 != null)
			{
				this.action_0();
			}
			this.togglableComponent_0 = togglableComponent;
			if (this.togglableComponent_0 != null)
			{
				this.action_0 = this.togglableComponent_0.OnChanged.Subscribe(new Action(this.method_4));
			}
			this.method_3(initial);
		}

		// Token: 0x06009E70 RID: 40560 RVA: 0x004DD510 File Offset: 0x004DB710
		public void method_3(bool initial)
		{
			if (this._rotator == null)
			{
				Debug.LogError("Rotator is null in [" + this.item_0.Name.Localized(null) + "]! FIX THIS!");
				return;
			}
			this._rotator.Set(this.togglableComponent_0 != null && this.togglableComponent_0.On, initial);
		}

		// Token: 0x06009E71 RID: 40561 RVA: 0x001E1458 File Offset: 0x001DF658
		public void Deinit()
		{
			this.method_2(null, false);
			IItemOwner itemOwner = this.iitemOwner_0;
			if (itemOwner == null)
			{
				return;
			}
			itemOwner.UnregisterView(this);
		}

		// Token: 0x06009E73 RID: 40563 RVA: 0x001E147B File Offset: 0x001DF67B
		[CompilerGenerated]
		public void method_4()
		{
			this.method_3(false);
		}

		// Token: 0x040080B4 RID: 32948
		[SerializeField]
		private CurveRotator _rotator;

		// Token: 0x040080B5 RID: 32949
		private Item item_0;

		// Token: 0x040080B6 RID: 32950
		private Slot[] slot_0;

		// Token: 0x040080B7 RID: 32951
		private IItemOwner iitemOwner_0;

		// Token: 0x040080B8 RID: 32952
		private TogglableComponent togglableComponent_0;

		// Token: 0x040080B9 RID: 32953
		private Action action_0;
	}
}
