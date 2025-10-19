using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018BB RID: 6331
	public class BuffComponent : GClass3379
	{
		// Token: 0x17001FA3 RID: 8099
		// (get) Token: 0x0600C5F1 RID: 50673 RVA: 0x0054DD8C File Offset: 0x0054BF8C
		public bool IsActive
		{
			get
			{
				return this.BuffType >= ERepairBuffType.WeaponSpread && this.Rarity >= EBuffRarity.Common && !this.Value.Equals(1.0);
			}
		}

		// Token: 0x17001FA4 RID: 8100
		// (get) Token: 0x0600C5F2 RID: 50674 RVA: 0x001FABE3 File Offset: 0x001F8DE3
		public override bool Serialized
		{
			get
			{
				return this.IsActive;
			}
		}

		// Token: 0x17001FA5 RID: 8101
		// (get) Token: 0x0600C5F3 RID: 50675 RVA: 0x001FABEB File Offset: 0x001F8DEB
		// (set) Token: 0x0600C5F4 RID: 50676 RVA: 0x001FABF3 File Offset: 0x001F8DF3
		[JsonProperty("buffType")]
		[GAttribute25]
		public ERepairBuffType BuffType
		{
			get
			{
				return this.ErepairBuffType_0;
			}
			set
			{
				this.ErepairBuffType_0 = value;
				this.method_0();
			}
		}

		// Token: 0x17001FA6 RID: 8102
		// (get) Token: 0x0600C5F5 RID: 50677 RVA: 0x001FAC02 File Offset: 0x001F8E02
		// (set) Token: 0x0600C5F6 RID: 50678 RVA: 0x001FAC0A File Offset: 0x001F8E0A
		[JsonProperty("value")]
		[GAttribute25]
		public double Value
		{
			get
			{
				return this.Double_0;
			}
			set
			{
				this.Double_0 = value;
				this.method_0();
			}
		}

		// Token: 0x17001FA7 RID: 8103
		// (get) Token: 0x0600C5F7 RID: 50679 RVA: 0x001FAC19 File Offset: 0x001F8E19
		// (set) Token: 0x0600C5F8 RID: 50680 RVA: 0x001FAC21 File Offset: 0x001F8E21
		[JsonProperty("thresholdDurability")]
		[GAttribute25]
		public double ThresholdDurability
		{
			get
			{
				return this.Double_1;
			}
			set
			{
				this.Double_1 = value;
				this.method_0();
			}
		}

		// Token: 0x17001FA8 RID: 8104
		// (get) Token: 0x0600C5F9 RID: 50681 RVA: 0x001FAC30 File Offset: 0x001F8E30
		// (set) Token: 0x0600C5FA RID: 50682 RVA: 0x001FAC38 File Offset: 0x001F8E38
		public EItemAttributeId BuffAttributeId { get; set; }

		// Token: 0x17001FA9 RID: 8105
		// (get) Token: 0x0600C5FB RID: 50683 RVA: 0x001FAC41 File Offset: 0x001F8E41
		// (set) Token: 0x0600C5FC RID: 50684 RVA: 0x001FAC49 File Offset: 0x001F8E49
		public double WeaponSpread { get; set; }

		// Token: 0x17001FAA RID: 8106
		// (get) Token: 0x0600C5FD RID: 50685 RVA: 0x001FAC52 File Offset: 0x001F8E52
		// (set) Token: 0x0600C5FE RID: 50686 RVA: 0x001FAC5A File Offset: 0x001F8E5A
		public double DamageReduction { get; set; }

		// Token: 0x17001FAB RID: 8107
		// (get) Token: 0x0600C5FF RID: 50687 RVA: 0x001FAC63 File Offset: 0x001F8E63
		// (set) Token: 0x0600C600 RID: 50688 RVA: 0x001FAC6B File Offset: 0x001F8E6B
		public double MalfunctionProtections { get; set; }

		// Token: 0x0600C601 RID: 50689 RVA: 0x001FAC74 File Offset: 0x001F8E74
		public BuffComponent(Item item) : base(item)
		{
			this.Bool_0 = false;
			this.DisableComponent();
		}

		// Token: 0x0600C602 RID: 50690 RVA: 0x001FAC8A File Offset: 0x001F8E8A
		public void DisableComponent()
		{
			this.ErepairBuffType_0 = (ERepairBuffType)(-1);
			this.Rarity = (EBuffRarity)(-1);
			this.Double_0 = 1.0;
			this.Double_1 = -1.0;
			this.method_0();
		}

		// Token: 0x0600C603 RID: 50691 RVA: 0x001FACBE File Offset: 0x001F8EBE
		public void TryDisableComponent(float durability)
		{
			if ((double)durability < Math.Max(this.Double_1, 0.5))
			{
				this.DisableComponent();
			}
		}

		// Token: 0x0600C604 RID: 50692 RVA: 0x0054DDC8 File Offset: 0x0054BFC8
		public void method_0()
		{
			BuffComponent.Class2287 @class = new BuffComponent.Class2287();
			this.WeaponSpread = 1.0;
			this.DamageReduction = 1.0;
			this.MalfunctionProtections = 1.0;
			EItemAttributeId eitemAttributeId;
			switch (this.ErepairBuffType_0)
			{
			case ERepairBuffType.WeaponSpread:
				this.WeaponSpread = this.Double_0;
				eitemAttributeId = ((this.Rarity == EBuffRarity.Common) ? EItemAttributeId.WeaponSpreadCommonBuff : EItemAttributeId.WeaponSpreadRareBuff);
				break;
			case ERepairBuffType.DamageReduction:
				this.DamageReduction = this.Double_0;
				eitemAttributeId = ((this.Rarity == EBuffRarity.Common) ? EItemAttributeId.DamageReductionCommonBuff : EItemAttributeId.DamageReductionRareBuff);
				break;
			case ERepairBuffType.MalfunctionProtections:
				this.MalfunctionProtections = this.Double_0;
				eitemAttributeId = ((this.Rarity == EBuffRarity.Common) ? EItemAttributeId.MalfunctionProtectionCommonBuff : EItemAttributeId.MalfunctionProtectionRareBuff);
				break;
			default:
				this.method_1();
				return;
			}
			@class.value = (int)((1.0 - this.Double_0) * 100.0);
			RepairableComponent itemComponent = this.Item.GetItemComponent<RepairableComponent>();
			float durability = itemComponent.Durability;
			GClass3376 gclass = new GClass3376(eitemAttributeId, itemComponent, this);
			gclass.Name = eitemAttributeId.GetName();
			gclass.Base = new Func<float>(@class.method_0);
			gclass.StringValue = new Func<string>(@class.method_1);
			gclass.DisplayType = new Func<EItemAttributeDisplayType>(BuffComponent.Class2286.class2286_0.method_0);
			GClass3376 buff = gclass;
			this.method_2(buff);
			float val = (float)itemComponent.TemplateDurability * Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.maxDurabilityLossToRemoveBuff;
			float val2 = durability * Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.currentDurabilityLossToRemoveBuff;
			if (this.Double_1.Negative() && GClass866<ERepairBuffType>.IsDefined(this.ErepairBuffType_0) && GClass866<EBuffRarity>.IsDefined(this.Rarity) && this.Value.Equals(1.0) && !this.Bool_0)
			{
				float num = Math.Max(durability - Math.Max(val, val2), 0f);
				Debug.LogError(string.Concat(new string[]
				{
					"Threshold durability should never be negative on an active repair buff. Overriding ThresholdDurability. Turning off this log for same subsequent errors",
					string.Format("Old threshold durability: {0}, ", this.Double_1),
					string.Format("New threshold durability: {0}, ", num),
					string.Format("Buff type: {0}, ", this.ErepairBuffType_0),
					string.Format("Rarity: {0}, ", this.Rarity),
					string.Format("Value: {0}, ", this.Value),
					"ItemId: ",
					this.Item.Id
				}));
				this.Double_1 = (double)num;
				this.Bool_0 = true;
			}
		}

		// Token: 0x0600C605 RID: 50693 RVA: 0x0054E068 File Offset: 0x0054C268
		public void method_1()
		{
			if (this.BuffAttributeId == EItemAttributeId.Undefined)
			{
				return;
			}
			EItemAttributeId eitemAttributeId;
			this.method_3(this.BuffAttributeId, out eitemAttributeId);
			for (int i = this.Item.Attributes.Count - 1; i >= 0; i--)
			{
				ItemAttributeClass itemAttributeClass = this.Item.Attributes[i];
				if (itemAttributeClass.Id.Equals(eitemAttributeId))
				{
					itemAttributeClass.Enhancement = null;
				}
				if (itemAttributeClass.Id.Equals(this.BuffAttributeId))
				{
					this.Item.Attributes.Remove(itemAttributeClass);
				}
			}
			this.BuffAttributeId = EItemAttributeId.Undefined;
		}

		// Token: 0x0600C606 RID: 50694 RVA: 0x0054E108 File Offset: 0x0054C308
		public void method_2(GClass3376 buff)
		{
			this.method_1();
			this.BuffAttributeId = (EItemAttributeId)buff.Id;
			this.Item.Attributes.Add(buff);
			EItemAttributeId eitemAttributeId;
			if (!this.method_3(this.BuffAttributeId, out eitemAttributeId))
			{
				return;
			}
			foreach (ItemAttributeClass itemAttributeClass in this.Item.Attributes)
			{
				if (itemAttributeClass.Id.Equals(eitemAttributeId))
				{
					itemAttributeClass.Enhancement = buff;
				}
			}
		}

		// Token: 0x0600C607 RID: 50695 RVA: 0x001FACDE File Offset: 0x001F8EDE
		public bool method_3(EItemAttributeId buffAttributeId, out EItemAttributeId enhancedAttributeId)
		{
			if (buffAttributeId != EItemAttributeId.WeaponSpreadCommonBuff)
			{
				if (buffAttributeId != EItemAttributeId.WeaponSpreadRareBuff)
				{
					enhancedAttributeId = EItemAttributeId.Undefined;
					return false;
				}
			}
			enhancedAttributeId = EItemAttributeId.CenterOfImpact;
			return true;
		}

		// Token: 0x04009BE7 RID: 39911
		[NonSerialized]
		public const float Float_0 = 0.5f;

		// Token: 0x04009BE8 RID: 39912
		[NonSerialized]
		public ERepairBuffType ErepairBuffType_0;

		// Token: 0x04009BE9 RID: 39913
		[NonSerialized]
		public double Double_0;

		// Token: 0x04009BEA RID: 39914
		[NonSerialized]
		public double Double_1;

		// Token: 0x04009BEB RID: 39915
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x04009BEC RID: 39916
		[JsonProperty("rarity")]
		[GAttribute25]
		public EBuffRarity Rarity;

		// Token: 0x04009BED RID: 39917
		[CompilerGenerated]
		[NonSerialized]
		public EItemAttributeId EitemAttributeId_0;

		// Token: 0x04009BEE RID: 39918
		[CompilerGenerated]
		[NonSerialized]
		public double Double_2;

		// Token: 0x04009BEF RID: 39919
		[CompilerGenerated]
		[NonSerialized]
		public double Double_3;

		// Token: 0x04009BF0 RID: 39920
		[CompilerGenerated]
		[NonSerialized]
		public double Double_4;

		// Token: 0x020030DC RID: 12508
		[CompilerGenerated]
		[Serializable]
		public class Class2286
		{
			// Token: 0x06013DFD RID: 81405 RVA: 0x0024FD0B File Offset: 0x0024DF0B
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010952 RID: 67922
			public static readonly BuffComponent.Class2286 class2286_0 = new BuffComponent.Class2286();

			// Token: 0x04010953 RID: 67923
			public static Func<EItemAttributeDisplayType> func_0;
		}

		// Token: 0x020030DD RID: 12509
		[CompilerGenerated]
		public class Class2287
		{
			// Token: 0x06013DFF RID: 81407 RVA: 0x0024FD16 File Offset: 0x0024DF16
			public float method_0()
			{
				return (float)this.value;
			}

			// Token: 0x06013E00 RID: 81408 RVA: 0x0024FD1F File Offset: 0x0024DF1F
			public string method_1()
			{
				return this.value.ToString() + " " + "%".Localized(null);
			}

			// Token: 0x04010954 RID: 67924
			public int value;
		}
	}
}
