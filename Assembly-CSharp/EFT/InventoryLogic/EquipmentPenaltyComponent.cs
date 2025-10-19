using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x020018C2 RID: 6338
	public class EquipmentPenaltyComponent : GClass3379
	{
		// Token: 0x0600C618 RID: 50712 RVA: 0x0054E54C File Offset: 0x0054C74C
		public EquipmentPenaltyComponent(Item item, GInterface385 template, bool anyArmorPlateSlots)
		{
			EquipmentPenaltyComponent.Class2290 @class = new EquipmentPenaltyComponent.Class2290();
			@class.item = item;
			base..ctor(@class.item);
			@class.equipmentPenaltyComponent_0 = this;
			this.Template = template;
			if (anyArmorPlateSlots || this.Template.SpeedPenaltyPercent != 0f)
			{
				List<ItemAttributeClass> attributes = @class.item.Attributes;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.ChangeMovementSpeed);
				itemAttributeClass.Name = EItemAttributeId.ChangeMovementSpeed.GetName();
				itemAttributeClass.Base = new Func<float>(@class.method_1);
				itemAttributeClass.StringValue = new Func<string>(@class.method_2);
				itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(EquipmentPenaltyComponent.Class2289.class2289_0.method_2);
				itemAttributeClass.LabelVariations = EItemAttributeLabelVariations.Colored;
				attributes.Add(itemAttributeClass);
			}
			if (anyArmorPlateSlots || this.Template.MousePenalty != 0f)
			{
				List<ItemAttributeClass> attributes2 = @class.item.Attributes;
				ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.ChangeTurningSpeed);
				itemAttributeClass2.Name = EItemAttributeId.ChangeTurningSpeed.GetName();
				itemAttributeClass2.Base = new Func<float>(@class.method_3);
				itemAttributeClass2.StringValue = new Func<string>(@class.method_4);
				itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(EquipmentPenaltyComponent.Class2289.class2289_0.method_5);
				itemAttributeClass2.LabelVariations = EItemAttributeLabelVariations.Colored;
				attributes2.Add(itemAttributeClass2);
			}
			if (anyArmorPlateSlots || this.Template.WeaponErgonomicPenalty != 0f)
			{
				List<ItemAttributeClass> attributes3 = @class.item.Attributes;
				ItemAttributeClass itemAttributeClass3 = new ItemAttributeClass(EItemAttributeId.Ergonomics);
				itemAttributeClass3.Name = EItemAttributeId.Ergonomics.GetName();
				itemAttributeClass3.Base = new Func<float>(@class.method_5);
				itemAttributeClass3.StringValue = new Func<string>(@class.method_6);
				itemAttributeClass3.DisplayType = new Func<EItemAttributeDisplayType>(EquipmentPenaltyComponent.Class2289.class2289_0.method_8);
				itemAttributeClass3.LabelVariations = EItemAttributeLabelVariations.Colored;
				attributes3.Add(itemAttributeClass3);
			}
		}

		// Token: 0x04009C06 RID: 39942
		public readonly GInterface385 Template;

		// Token: 0x020030DF RID: 12511
		[CompilerGenerated]
		[Serializable]
		public class Class2289
		{
			// Token: 0x06013E0B RID: 81419 RVA: 0x0024FD7B File Offset: 0x0024DF7B
			public float method_0(CompositeArmorComponent subArmor)
			{
				return subArmor.SpeedPenalty;
			}

			// Token: 0x06013E0C RID: 81420 RVA: 0x0024FD83 File Offset: 0x0024DF83
			public float method_1(CompositeArmorComponent subArmor)
			{
				return subArmor.SpeedPenalty;
			}

			// Token: 0x06013E0D RID: 81421 RVA: 0x0024FD8B File Offset: 0x0024DF8B
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E0E RID: 81422 RVA: 0x0024FD8E File Offset: 0x0024DF8E
			public float method_3(CompositeArmorComponent subArmor)
			{
				return subArmor.MousePenalty;
			}

			// Token: 0x06013E0F RID: 81423 RVA: 0x0024FD96 File Offset: 0x0024DF96
			public float method_4(CompositeArmorComponent subArmor)
			{
				return subArmor.MousePenalty;
			}

			// Token: 0x06013E10 RID: 81424 RVA: 0x0024FD9E File Offset: 0x0024DF9E
			public EItemAttributeDisplayType method_5()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E11 RID: 81425 RVA: 0x0024FDA1 File Offset: 0x0024DFA1
			public float method_6(CompositeArmorComponent subArmor)
			{
				return subArmor.WeaponErgonomicPenalty;
			}

			// Token: 0x06013E12 RID: 81426 RVA: 0x0024FDA9 File Offset: 0x0024DFA9
			public float method_7(CompositeArmorComponent subArmor)
			{
				return subArmor.WeaponErgonomicPenalty;
			}

			// Token: 0x06013E13 RID: 81427 RVA: 0x0024FDB1 File Offset: 0x0024DFB1
			public EItemAttributeDisplayType method_8()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0401095C RID: 67932
			public static readonly EquipmentPenaltyComponent.Class2289 class2289_0 = new EquipmentPenaltyComponent.Class2289();

			// Token: 0x0401095D RID: 67933
			public static Func<CompositeArmorComponent, float> func_0;

			// Token: 0x0401095E RID: 67934
			public static Func<CompositeArmorComponent, float> func_1;

			// Token: 0x0401095F RID: 67935
			public static Func<EItemAttributeDisplayType> func_2;

			// Token: 0x04010960 RID: 67936
			public static Func<CompositeArmorComponent, float> func_3;

			// Token: 0x04010961 RID: 67937
			public static Func<CompositeArmorComponent, float> func_4;

			// Token: 0x04010962 RID: 67938
			public static Func<EItemAttributeDisplayType> func_5;

			// Token: 0x04010963 RID: 67939
			public static Func<CompositeArmorComponent, float> func_6;

			// Token: 0x04010964 RID: 67940
			public static Func<CompositeArmorComponent, float> func_7;

			// Token: 0x04010965 RID: 67941
			public static Func<EItemAttributeDisplayType> func_8;
		}

		// Token: 0x020030E0 RID: 12512
		[CompilerGenerated]
		public class Class2290
		{
			// Token: 0x06013E15 RID: 81429 RVA: 0x006DE0D0 File Offset: 0x006DC2D0
			public float method_0(Func<CompositeArmorComponent, float> sumPredicate)
			{
				float num = this.item.GetItemComponentsInChildren(true).Sum(sumPredicate);
				CompositeArmorComponent arg;
				if (this.item.TryGetItemComponent<CompositeArmorComponent>(out arg))
				{
					num -= sumPredicate(arg);
				}
				return num;
			}

			// Token: 0x06013E16 RID: 81430 RVA: 0x0024FDBC File Offset: 0x0024DFBC
			public float method_1()
			{
				return this.method_0(new Func<CompositeArmorComponent, float>(EquipmentPenaltyComponent.Class2289.class2289_0.method_0)) + this.equipmentPenaltyComponent_0.Template.SpeedPenaltyPercent;
			}

			// Token: 0x06013E17 RID: 81431 RVA: 0x006DE10C File Offset: 0x006DC30C
			public string method_2()
			{
				return (this.method_0(new Func<CompositeArmorComponent, float>(EquipmentPenaltyComponent.Class2289.class2289_0.method_1)) + this.equipmentPenaltyComponent_0.Template.SpeedPenaltyPercent).ToString() + " %";
			}

			// Token: 0x06013E18 RID: 81432 RVA: 0x0024FDF4 File Offset: 0x0024DFF4
			public float method_3()
			{
				return this.method_0(new Func<CompositeArmorComponent, float>(EquipmentPenaltyComponent.Class2289.class2289_0.method_3)) + this.equipmentPenaltyComponent_0.Template.MousePenalty;
			}

			// Token: 0x06013E19 RID: 81433 RVA: 0x006DE164 File Offset: 0x006DC364
			public string method_4()
			{
				return (this.method_0(new Func<CompositeArmorComponent, float>(EquipmentPenaltyComponent.Class2289.class2289_0.method_4)) + this.equipmentPenaltyComponent_0.Template.MousePenalty).ToString() + " %";
			}

			// Token: 0x06013E1A RID: 81434 RVA: 0x0024FE2C File Offset: 0x0024E02C
			public float method_5()
			{
				return this.method_0(new Func<CompositeArmorComponent, float>(EquipmentPenaltyComponent.Class2289.class2289_0.method_6)) + this.equipmentPenaltyComponent_0.Template.WeaponErgonomicPenalty;
			}

			// Token: 0x06013E1B RID: 81435 RVA: 0x006DE1BC File Offset: 0x006DC3BC
			public string method_6()
			{
				return string.Format("{0} %", this.method_0(new Func<CompositeArmorComponent, float>(EquipmentPenaltyComponent.Class2289.class2289_0.method_7)) + this.equipmentPenaltyComponent_0.Template.WeaponErgonomicPenalty);
			}

			// Token: 0x04010966 RID: 67942
			public Item item;

			// Token: 0x04010967 RID: 67943
			public EquipmentPenaltyComponent equipmentPenaltyComponent_0;
		}
	}
}
