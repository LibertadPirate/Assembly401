using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A5C RID: 6748
	public class InventoryEquipment : CompoundItem
	{
		// Token: 0x170022FC RID: 8956
		// (get) Token: 0x0600CDC7 RID: 52679 RVA: 0x001FF889 File Offset: 0x001FDA89
		public override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170022FD RID: 8957
		// (get) Token: 0x0600CDC8 RID: 52680 RVA: 0x001FF88C File Offset: 0x001FDA8C
		public override bool CanBePickedUp
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CDC9 RID: 52681 RVA: 0x001FF88F File Offset: 0x001FDA8F
		public Slot GetSlot(EquipmentSlot slotName)
		{
			return this.CachedSlots[(int)slotName];
		}

		// Token: 0x170022FE RID: 8958
		// (get) Token: 0x0600CDCA RID: 52682 RVA: 0x0055E9DC File Offset: 0x0055CBDC
		public IReadOnlyList<Slot> ContainerSlots
		{
			get
			{
				if (this.ContainerSlots_1 == null)
				{
					this.ContainerSlots_1 = new List<Slot>
					{
						this.GetSlot(EquipmentSlot.Backpack),
						this.GetSlot(EquipmentSlot.TacticalVest),
						this.GetSlot(EquipmentSlot.Pockets)
					};
				}
				return this.ContainerSlots_1;
			}
		}

		// Token: 0x170022FF RID: 8959
		// (get) Token: 0x0600CDCB RID: 52683 RVA: 0x0055EA2C File Offset: 0x0055CC2C
		public IReadOnlyList<Slot> PaymentSlots
		{
			get
			{
				IReadOnlyList<Slot> result;
				if ((result = this.PaymentSlots_1) == null)
				{
					List<Slot> list = new List<Slot>();
					list.Add(this.GetSlot(EquipmentSlot.Backpack));
					list.Add(this.GetSlot(EquipmentSlot.TacticalVest));
					list.Add(this.GetSlot(EquipmentSlot.Pockets));
					list.Add(this.GetSlot(EquipmentSlot.SecuredContainer));
					IReadOnlyList<Slot> readOnlyList = list;
					this.PaymentSlots_1 = list;
					result = readOnlyList;
				}
				return result;
			}
		}

		// Token: 0x17002300 RID: 8960
		// (get) Token: 0x0600CDCC RID: 52684 RVA: 0x0055EA88 File Offset: 0x0055CC88
		public IReadOnlyList<Slot> GrenadeThrowingSlots
		{
			get
			{
				IReadOnlyList<Slot> result;
				if ((result = this.PaymentSlots_1) == null)
				{
					List<Slot> list = new List<Slot>();
					list.Add(this.GetSlot(EquipmentSlot.TacticalVest));
					list.Add(this.GetSlot(EquipmentSlot.Pockets));
					IReadOnlyList<Slot> readOnlyList = list;
					this.PaymentSlots_1 = list;
					result = readOnlyList;
				}
				return result;
			}
		}

		// Token: 0x0600CDCD RID: 52685 RVA: 0x0055EAC8 File Offset: 0x0055CCC8
		public InventoryEquipment(string id, InventoryTemplateClass template) : base(id, template)
		{
			this.CachedSlots = new Slot[this.Slots.Length];
			foreach (Slot slot in this.Slots)
			{
				this.CachedSlots[(int)Enum.Parse(typeof(EquipmentSlot), slot.ID)] = slot;
			}
			Slot[] slots = this.Slots;
			for (int i = 0; i < slots.Length; i++)
			{
				slots[i].ConflictingSlots = this.CachedSlots.ToDictionary(new Func<Slot, string>(InventoryEquipment.Class2408.class2408_0.method_0));
			}
		}

		// Token: 0x0600CDCE RID: 52686 RVA: 0x001FF899 File Offset: 0x001FDA99
		public static float smethod_1(IEnumerable<Slot> slots)
		{
			return slots.Sum(new Func<Slot, float>(InventoryEquipment.Class2408.class2408_0.method_1));
		}

		// Token: 0x0600CDCF RID: 52687 RVA: 0x001FF8C0 File Offset: 0x001FDAC0
		public float GetEquipmentWeight()
		{
			return InventoryEquipment.smethod_1(this.GetAllSlots());
		}

		// Token: 0x0600CDD0 RID: 52688 RVA: 0x001FF8CD File Offset: 0x001FDACD
		public float GetEquipmentWeightEliteSkill()
		{
			return InventoryEquipment.smethod_1(this.EliteStrengthNoWeaponsWeight.Select(new Func<EquipmentSlot, Slot>(this.GetSlot)));
		}

		// Token: 0x0400A04A RID: 41034
		public static readonly EquipmentSlot[] AllSlotNames = (EquipmentSlot[])Enum.GetValues(typeof(EquipmentSlot));

		// Token: 0x0400A04B RID: 41035
		public static readonly EquipmentSlot[] AllVisualSlotNames = new EquipmentSlot[]
		{
			EquipmentSlot.Backpack,
			EquipmentSlot.TacticalVest,
			EquipmentSlot.ArmorVest,
			EquipmentSlot.Eyewear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.Headwear,
			EquipmentSlot.Earpiece,
			EquipmentSlot.ArmBand
		};

		// Token: 0x0400A04C RID: 41036
		public static readonly EquipmentSlot[] TraderServicesEligibleSlots = new EquipmentSlot[]
		{
			EquipmentSlot.Backpack,
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Pockets,
			EquipmentSlot.SecuredContainer
		};

		// Token: 0x0400A04D RID: 41037
		[NonSerialized]
		public Slot[] CachedSlots;

		// Token: 0x0400A04E RID: 41038
		[NonSerialized]
		public EquipmentSlot[] EliteStrengthNoWeaponsWeight = new EquipmentSlot[]
		{
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Pockets,
			EquipmentSlot.Backpack,
			EquipmentSlot.SecuredContainer,
			EquipmentSlot.Earpiece,
			EquipmentSlot.Headwear,
			EquipmentSlot.Eyewear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.ArmorVest
		};

		// Token: 0x0400A04F RID: 41039
		[NonSerialized]
		public IReadOnlyList<Slot> ContainerSlots_1;

		// Token: 0x0400A050 RID: 41040
		[NonSerialized]
		public IReadOnlyList<Slot> PaymentSlots_1;

		// Token: 0x0400A051 RID: 41041
		public ThrowWeapItemClass TopPriorityGrenade;

		// Token: 0x0200317A RID: 12666
		[CompilerGenerated]
		[Serializable]
		public class Class2408
		{
			// Token: 0x06014140 RID: 82240 RVA: 0x002522C2 File Offset: 0x002504C2
			public string method_0(Slot x)
			{
				return x.ID;
			}

			// Token: 0x06014141 RID: 82241 RVA: 0x002522CA File Offset: 0x002504CA
			public float method_1(Slot slot)
			{
				Item containedItem = slot.ContainedItem;
				if (containedItem == null)
				{
					return 0f;
				}
				return containedItem.TotalWeight;
			}

			// Token: 0x04010B93 RID: 68499
			public static readonly InventoryEquipment.Class2408 class2408_0 = new InventoryEquipment.Class2408();

			// Token: 0x04010B94 RID: 68500
			public static Func<Slot, string> func_0;

			// Token: 0x04010B95 RID: 68501
			public static Func<Slot, float> func_1;
		}
	}
}
