using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;

namespace EFT.InventoryLogic
{
	// Token: 0x020018D4 RID: 6356
	public class HealthEffectsComponent : StimulatorBuffsComponent
	{
		// Token: 0x17001FDB RID: 8155
		// (get) Token: 0x0600C658 RID: 50776 RVA: 0x001FAF61 File Offset: 0x001F9161
		public float UseTime
		{
			get
			{
				return this.IHealthEffect.UseTime;
			}
		}

		// Token: 0x17001FDC RID: 8156
		// (get) Token: 0x0600C659 RID: 50777 RVA: 0x001FAF6E File Offset: 0x001F916E
		public KeyValuePair<EBodyPart, float>[] BodyPartTimeMults
		{
			get
			{
				return this.IHealthEffect.BodyPartTimeMults;
			}
		}

		// Token: 0x17001FDD RID: 8157
		// (get) Token: 0x0600C65A RID: 50778 RVA: 0x001FAF7B File Offset: 0x001F917B
		public Dictionary<EHealthFactorType, GClass1444> HealthEffects
		{
			get
			{
				return this.IHealthEffect.HealthEffects;
			}
		}

		// Token: 0x17001FDE RID: 8158
		// (get) Token: 0x0600C65B RID: 50779 RVA: 0x001FAF88 File Offset: 0x001F9188
		public Dictionary<EDamageEffectType, GClass1443> DamageEffects
		{
			get
			{
				return this.IHealthEffect.DamageEffects;
			}
		}

		// Token: 0x17001FDF RID: 8159
		// (get) Token: 0x0600C65C RID: 50780 RVA: 0x0054EC10 File Offset: 0x0054CE10
		public string String_0
		{
			get
			{
				return this.UseTime.ToString("0.#");
			}
		}

		// Token: 0x0600C65D RID: 50781 RVA: 0x0054EC30 File Offset: 0x0054CE30
		public HealthEffectsComponent(Item item, IHealthEffect template) : base(item, template)
		{
			this.IHealthEffect = template;
			List<ItemAttributeClass> attributes = this.Item.Attributes;
			GClass3378 gclass = new GClass3378(EItemAttributeId.UseTime);
			gclass.Name = EItemAttributeId.UseTime.GetName();
			gclass.StringValue = new Func<string>(this.method_0);
			gclass.FullStringValue = new Func<string>(this.method_1);
			gclass.DisplayType = new Func<EItemAttributeDisplayType>(HealthEffectsComponent.Class2297.class2297_0.method_0);
			attributes.Add(gclass);
			this.Item.CreateAttributesFromDictionary<EHealthFactorType, GClass1444>(this.HealthEffects, EItemAttributeDisplayType.Compact, EItemAttributeLabelVariations.Colored, "");
			this.Item.CreateAttributesFromDictionary<EDamageEffectType>(this.DamageEffects, EItemAttributeDisplayType.Compact);
			base.SetupStimulatorBuffsAttributes(item);
		}

		// Token: 0x0600C65E RID: 50782 RVA: 0x001FAF95 File Offset: 0x001F9195
		public bool AffectsAny(params EDamageEffectType[] effectTypes)
		{
			return effectTypes.Any(new Func<EDamageEffectType, bool>(this.method_2));
		}

		// Token: 0x0600C65F RID: 50783 RVA: 0x0054ECEC File Offset: 0x0054CEEC
		public float UseTimeFor(EBodyPart bodyPart)
		{
			if (this.BodyPartTimeMults == null)
			{
				return this.UseTime;
			}
			foreach (KeyValuePair<EBodyPart, float> keyValuePair in this.BodyPartTimeMults)
			{
				EBodyPart ebodyPart;
				float num;
				keyValuePair.Deconstruct(out ebodyPart, out num);
				EBodyPart ebodyPart2 = ebodyPart;
				float num2 = num;
				if (ebodyPart2 == bodyPart)
				{
					return this.UseTime * num2;
				}
			}
			return this.UseTime;
		}

		// Token: 0x0600C660 RID: 50784 RVA: 0x001FAFA9 File Offset: 0x001F91A9
		[CompilerGenerated]
		public string method_0()
		{
			return this.String_0 + "sec".Localized(null);
		}

		// Token: 0x0600C661 RID: 50785 RVA: 0x001FAFC1 File Offset: 0x001F91C1
		[CompilerGenerated]
		public string method_1()
		{
			return "USE TIME".Localized(null) + " " + this.String_0 + "sec".Localized(null);
		}

		// Token: 0x0600C662 RID: 50786 RVA: 0x001FAFE9 File Offset: 0x001F91E9
		[CompilerGenerated]
		public bool method_2(EDamageEffectType type)
		{
			return this.DamageEffects.ContainsKey(type);
		}

		// Token: 0x04009C21 RID: 39969
		[NonSerialized]
		public IHealthEffect IHealthEffect;

		// Token: 0x020030E8 RID: 12520
		[CompilerGenerated]
		[Serializable]
		public class Class2297
		{
			// Token: 0x06013E2D RID: 81453 RVA: 0x0024FF3B File Offset: 0x0024E13B
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010975 RID: 67957
			public static readonly HealthEffectsComponent.Class2297 class2297_0 = new HealthEffectsComponent.Class2297();

			// Token: 0x04010976 RID: 67958
			public static Func<EItemAttributeDisplayType> func_0;
		}
	}
}
