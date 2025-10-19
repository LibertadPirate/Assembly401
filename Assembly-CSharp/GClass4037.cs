using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x0200216D RID: 8557
public class GClass4037 : ConditionProgressChecker
{
	// Token: 0x06010A3A RID: 68154 RVA: 0x0022D13E File Offset: 0x0022B33E
	public GClass4037(ConditionEquipment condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A3B RID: 68155 RVA: 0x006367EC File Offset: 0x006349EC
	public override bool Test(object testValue)
	{
		GClass4037.Class3593 @class = new GClass4037.Class3593();
		@class.gclass4037_0 = this;
		Inventory inventory = testValue as Inventory;
		if (inventory == null)
		{
			return base.Test(testValue);
		}
		GClass4037.Class3593 class2 = @class;
		List<string> playerEquipment;
		if (!this.Condition.IncludeNotEquippedItems)
		{
			playerEquipment = inventory.EquippedInSlotsTemplateIds;
		}
		else
		{
			playerEquipment = inventory.GetPlayerItems(EPlayerItems.Equipment).Select(new Func<Item, string>(GClass4037.Class3592.class3592_0.method_0)).ToList<string>();
		}
		class2.playerEquipment = playerEquipment;
		@class.handbook = Singleton<GInterface447>.Instance;
		return (this.Condition.equipmentInclusive == null || this.Condition.equipmentInclusive.Length == 0 || this.Condition.equipmentInclusive.Any(new Func<string[], bool>(@class.method_0))) && (this.Condition.equipmentExclusive == null || this.Condition.equipmentExclusive.Length == 0 || !this.Condition.equipmentExclusive.Any(new Func<string[], bool>(@class.method_2)));
	}

	// Token: 0x0400CC5B RID: 52315
	public new ConditionEquipment Condition;

	// Token: 0x020038B9 RID: 14521
	[CompilerGenerated]
	[Serializable]
	public class Class3592
	{
		// Token: 0x0601590B RID: 88331 RVA: 0x00262DF4 File Offset: 0x00260FF4
		public string method_0(Item item)
		{
			return item.StringTemplateId;
		}

		// Token: 0x04012516 RID: 75030
		public static readonly GClass4037.Class3592 class3592_0 = new GClass4037.Class3592();

		// Token: 0x04012517 RID: 75031
		public static Func<Item, string> func_0;
	}

	// Token: 0x020038BA RID: 14522
	[CompilerGenerated]
	public class Class3593
	{
		// Token: 0x0601590D RID: 88333 RVA: 0x0071B4AC File Offset: 0x007196AC
		public bool method_0(string[] list)
		{
			Func<string, bool> predicate;
			if ((predicate = this.func_0) == null)
			{
				predicate = (this.func_0 = new Func<string, bool>(this.method_1));
			}
			return list.All(predicate);
		}

		// Token: 0x0601590E RID: 88334 RVA: 0x0071B4E0 File Offset: 0x007196E0
		public bool method_1(string item)
		{
			GClass4037.Class3594 @class = new GClass4037.Class3594();
			@class.class3593_0 = this;
			@class.item = item;
			return this.playerEquipment.Contains(@class.item) || (this.gclass4037_0.Condition.TargetIsCategory && this.playerEquipment.Any(new Func<string, bool>(@class.method_0)));
		}

		// Token: 0x0601590F RID: 88335 RVA: 0x0071B544 File Offset: 0x00719744
		public bool method_2(string[] list)
		{
			Func<string, bool> predicate;
			if ((predicate = this.func_1) == null)
			{
				predicate = (this.func_1 = new Func<string, bool>(this.method_3));
			}
			return list.All(predicate);
		}

		// Token: 0x06015910 RID: 88336 RVA: 0x00262E04 File Offset: 0x00261004
		public bool method_3(string item)
		{
			return this.playerEquipment.Contains(item);
		}

		// Token: 0x04012518 RID: 75032
		public List<string> playerEquipment;

		// Token: 0x04012519 RID: 75033
		public GClass4037 gclass4037_0;

		// Token: 0x0401251A RID: 75034
		public GInterface447 handbook;

		// Token: 0x0401251B RID: 75035
		public Func<string, bool> func_0;

		// Token: 0x0401251C RID: 75036
		public Func<string, bool> func_1;
	}

	// Token: 0x020038BB RID: 14523
	[CompilerGenerated]
	public class Class3594
	{
		// Token: 0x06015912 RID: 88338 RVA: 0x00262E1A File Offset: 0x0026101A
		public bool method_0(string eq)
		{
			return this.class3593_0.handbook.IsChildOf(eq, this.item);
		}

		// Token: 0x0401251D RID: 75037
		public string item;

		// Token: 0x0401251E RID: 75038
		public GClass4037.Class3593 class3593_0;
	}
}
