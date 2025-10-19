using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018CA RID: 6346
	public class FoldableComponent : GClass3379
	{
		// Token: 0x17001FCE RID: 8142
		// (get) Token: 0x0600C644 RID: 50756 RVA: 0x001FAEA8 File Offset: 0x001F90A8
		public int SizeReduceRight
		{
			get
			{
				return this.Ginterface389_0.SizeReduceRight;
			}
		}

		// Token: 0x17001FCF RID: 8143
		// (get) Token: 0x0600C645 RID: 50757 RVA: 0x001FAEB5 File Offset: 0x001F90B5
		public bool CanBeFolded
		{
			get
			{
				return this.FoldedSlot == null || this.FoldedSlot.ContainedItem != null;
			}
		}

		// Token: 0x0600C646 RID: 50758 RVA: 0x001FAECF File Offset: 0x001F90CF
		public void SetFolded(bool value)
		{
			this.Folded = value;
			this.OnChanged.Invoke();
			this.Item.UpdateAttributes();
		}

		// Token: 0x0600C647 RID: 50759 RVA: 0x0054E930 File Offset: 0x0054CB30
		public FoldableComponent(Item item, GInterface389 template)
		{
			FoldableComponent.Class2293 @class = new FoldableComponent.Class2293();
			@class.template = template;
			base..ctor(item);
			this.Ginterface389_0 = @class.template;
			if (string.IsNullOrEmpty(@class.template.FoldedSlot))
			{
				return;
			}
			Slot slot = ((CompoundItem)this.Item).Slots.FirstOrDefault(new Func<Slot, bool>(@class.method_0));
			if (slot == null)
			{
				Debug.LogErrorFormat("Slot with id {0} has not been found on {1}({2})", new object[]
				{
					@class.template.FoldedSlot,
					this.Item.Id,
					this.Item.Template._name
				});
			}
			this.FoldedSlot = slot;
		}

		// Token: 0x04009C0F RID: 39951
		[CanBeNull]
		public readonly Slot FoldedSlot;

		// Token: 0x04009C10 RID: 39952
		[GAttribute25]
		public bool Folded;

		// Token: 0x04009C11 RID: 39953
		[NonSerialized]
		public readonly BindableEvent OnChanged = new BindableEvent();

		// Token: 0x04009C12 RID: 39954
		[NonSerialized]
		public GInterface389 Ginterface389_0;

		// Token: 0x020030E4 RID: 12516
		[CompilerGenerated]
		public class Class2293
		{
			// Token: 0x06013E22 RID: 81442 RVA: 0x0024FE96 File Offset: 0x0024E096
			public bool method_0(Slot x)
			{
				return x.ID == this.template.FoldedSlot;
			}

			// Token: 0x0401096F RID: 67951
			public GInterface389 template;
		}
	}
}
