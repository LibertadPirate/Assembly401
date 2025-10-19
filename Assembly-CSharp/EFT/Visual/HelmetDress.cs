using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001346 RID: 4934
	public class HelmetDress : MonoBehaviour, GInterface236, IOnItemAdded, GInterface179, IOnItemRemoved
	{
		// Token: 0x06009E44 RID: 40516 RVA: 0x004DCFA4 File Offset: 0x004DB1A4
		public void Init(Item item, bool isAnimated)
		{
			this.Filter.Init(new Action<float>(this.method_4));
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

		// Token: 0x06009E45 RID: 40517 RVA: 0x001E11B1 File Offset: 0x001DF3B1
		public void OnItemRemoved(GEventArgs3 obj)
		{
			if (obj.Status == CommandStatus.Succeed && obj.From is GClass3391)
			{
				this.method_0(obj.From.Container);
			}
		}

		// Token: 0x06009E46 RID: 40518 RVA: 0x001E11DA File Offset: 0x001DF3DA
		public void OnItemAdded(GEventArgs2 obj)
		{
			if (obj.Status == CommandStatus.Succeed && obj.To is GClass3391)
			{
				this.method_0(obj.To.Container);
			}
		}

		// Token: 0x06009E47 RID: 40519 RVA: 0x001E1203 File Offset: 0x001DF403
		public void method_0(EFT.InventoryLogic.IContainer slot)
		{
			if (this.slot_0.Contains(slot))
			{
				this.method_1(false);
			}
		}

		// Token: 0x06009E48 RID: 40520 RVA: 0x004DD004 File Offset: 0x004DB204
		public void method_1(bool initial)
		{
			CompoundItem compoundItem = this.item_0 as CompoundItem;
			this.slot_0 = ((compoundItem != null) ? compoundItem.AllSlots.ToArray<Slot>() : Array.Empty<Slot>());
			FaceShieldComponent faceShield = this.item_0.GetItemComponentsInChildren(true).FirstOrDefault<FaceShieldComponent>();
			this.method_2(faceShield, initial);
		}

		// Token: 0x06009E49 RID: 40521 RVA: 0x004DD054 File Offset: 0x004DB254
		public void method_2([CanBeNull] FaceShieldComponent faceShield, bool initial)
		{
			if (faceShield == this.faceShieldComponent_0)
			{
				return;
			}
			FaceShieldComponent faceShieldComponent = this.faceShieldComponent_0;
			if (((faceShieldComponent != null) ? faceShieldComponent.Togglable : null) != null)
			{
				this.action_0();
			}
			this.faceShieldComponent_0 = faceShield;
			FaceShieldComponent faceShieldComponent2 = this.faceShieldComponent_0;
			if (((faceShieldComponent2 != null) ? faceShieldComponent2.Togglable : null) != null)
			{
				this.action_0 = this.faceShieldComponent_0.Togglable.OnChanged.Subscribe(new Action(this.method_5));
			}
			this.method_3(initial);
		}

		// Token: 0x06009E4A RID: 40522 RVA: 0x001E121A File Offset: 0x001DF41A
		public void method_3(bool initial)
		{
			HysteresisFilter filter = this.Filter;
			FaceShieldComponent faceShieldComponent = this.faceShieldComponent_0;
			filter.Set(((faceShieldComponent != null) ? faceShieldComponent.Togglable : null) == null || this.faceShieldComponent_0.Togglable.On, initial);
		}

		// Token: 0x06009E4B RID: 40523 RVA: 0x001E124F File Offset: 0x001DF44F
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

		// Token: 0x06009E4D RID: 40525 RVA: 0x001E1272 File Offset: 0x001DF472
		[CompilerGenerated]
		public void method_4(float x)
		{
			this.HingeTransform.localRotation = Quaternion.Lerp(this.OffRotation, this.OnRotation, x);
		}

		// Token: 0x06009E4E RID: 40526 RVA: 0x001E1291 File Offset: 0x001DF491
		[CompilerGenerated]
		public void method_5()
		{
			this.method_3(false);
		}

		// Token: 0x0400809F RID: 32927
		public Quaternion OffRotation;

		// Token: 0x040080A0 RID: 32928
		public Quaternion OnRotation;

		// Token: 0x040080A1 RID: 32929
		public Transform HingeTransform;

		// Token: 0x040080A2 RID: 32930
		public HysteresisFilter Filter;

		// Token: 0x040080A3 RID: 32931
		private Item item_0;

		// Token: 0x040080A4 RID: 32932
		private Slot[] slot_0;

		// Token: 0x040080A5 RID: 32933
		private IItemOwner iitemOwner_0;

		// Token: 0x040080A6 RID: 32934
		private FaceShieldComponent faceShieldComponent_0;

		// Token: 0x040080A7 RID: 32935
		private Action action_0;
	}
}
