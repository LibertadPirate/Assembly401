using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018D3 RID: 6355
	public class StimulatorBuffsComponent : GClass3379
	{
		// Token: 0x17001FD9 RID: 8153
		// (get) Token: 0x0600C654 RID: 50772 RVA: 0x001FAF44 File Offset: 0x001F9144
		public string StimulatorBuffs
		{
			get
			{
				return this.Ginterface392_0.StimulatorBuffs;
			}
		}

		// Token: 0x17001FDA RID: 8154
		// (get) Token: 0x0600C655 RID: 50773 RVA: 0x0054E9E8 File Offset: 0x0054CBE8
		public GClass3019.GClass3044.GClass3045[] BuffSettings
		{
			get
			{
				if (!Singleton<BackendConfigSettingsClass>.Instantiated)
				{
					return new GClass3019.GClass3044.GClass3045[0];
				}
				GClass3019.GClass3044 stimulator = Singleton<BackendConfigSettingsClass>.Instance.Health.Effects.Stimulator;
				if (string.IsNullOrEmpty(this.StimulatorBuffs) || stimulator == null)
				{
					return new GClass3019.GClass3044.GClass3045[0];
				}
				if (stimulator.Buffs.ContainsKey(this.StimulatorBuffs))
				{
					return stimulator.Buffs[this.StimulatorBuffs];
				}
				Debug.LogError("Buffs missing key [" + this.StimulatorBuffs + "] in globals. Kick Belov!");
				return new GClass3019.GClass3044.GClass3045[0];
			}
		}

		// Token: 0x0600C656 RID: 50774 RVA: 0x001FAF51 File Offset: 0x001F9151
		public StimulatorBuffsComponent(Item item, GInterface392 template) : base(item)
		{
			this.Ginterface392_0 = template;
		}

		// Token: 0x0600C657 RID: 50775 RVA: 0x0054EA74 File Offset: 0x0054CC74
		public void SetupStimulatorBuffsAttributes(Item item)
		{
			if (!Singleton<BackendConfigSettingsClass>.Instantiated)
			{
				return;
			}
			GClass3019.GClass3044 stimulator = Singleton<BackendConfigSettingsClass>.Instance.Health.Effects.Stimulator;
			if (string.IsNullOrEmpty(this.StimulatorBuffs) || stimulator == null)
			{
				return;
			}
			GClass3019.GClass3044.GClass3045[] array;
			if (!stimulator.Buffs.TryGetValue(this.StimulatorBuffs, out array))
			{
				Debug.LogError("Buffs missing key [" + this.StimulatorBuffs + "] in globals. Kick Belov!");
				return;
			}
			GClass3019.GClass3044.GClass3045[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				StimulatorBuffsComponent.Class2295 @class = new StimulatorBuffsComponent.Class2295();
				@class.buff = array2[i];
				StimulatorBuffsComponent.Class2296 class2 = new StimulatorBuffsComponent.Class2296();
				class2.class2295_0 = @class;
				class2.name = ((class2.class2295_0.buff.BuffType == EStimulatorBuffType.SkillRate) ? null : class2.class2295_0.buff.BuffType.ToString());
				Func<string> displayNameFunc = (class2.class2295_0.buff.BuffType == EStimulatorBuffType.SkillRate) ? new Func<string>(class2.class2295_0.method_0) : null;
				List<ItemAttributeClass> attributes = item.Attributes;
				GClass3377 gclass = new GClass3377(class2.class2295_0.buff.BuffType);
				gclass.Name = class2.name;
				gclass.DisplayNameFunc = displayNameFunc;
				gclass.StringValue = new Func<string>(class2.class2295_0.method_1);
				gclass.DisplayType = new Func<EItemAttributeDisplayType>(StimulatorBuffsComponent.Class2294.class2294_0.method_0);
				gclass.FullStringValue = new Func<string>(class2.method_0);
				gclass.LabelVariations = EItemAttributeLabelVariations.Colored;
				attributes.Add(gclass);
			}
		}

		// Token: 0x04009C20 RID: 39968
		[NonSerialized]
		public GInterface392 Ginterface392_0;

		// Token: 0x020030E5 RID: 12517
		[CompilerGenerated]
		[Serializable]
		public class Class2294
		{
			// Token: 0x06013E25 RID: 81445 RVA: 0x0024FEC2 File Offset: 0x0024E0C2
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010970 RID: 67952
			public static readonly StimulatorBuffsComponent.Class2294 class2294_0 = new StimulatorBuffsComponent.Class2294();

			// Token: 0x04010971 RID: 67953
			public static Func<EItemAttributeDisplayType> func_0;
		}

		// Token: 0x020030E6 RID: 12518
		[CompilerGenerated]
		public class Class2295
		{
			// Token: 0x06013E27 RID: 81447 RVA: 0x0024FECD File Offset: 0x0024E0CD
			public string method_0()
			{
				return "Skill".Localized(null) + " \"" + this.buff.SkillName.Localized(null) + "\"";
			}

			// Token: 0x06013E28 RID: 81448 RVA: 0x0024FEFA File Offset: 0x0024E0FA
			public string method_1()
			{
				return this.buff.GetStringValue();
			}

			// Token: 0x04010972 RID: 67954
			public GClass3019.GClass3044.GClass3045 buff;
		}

		// Token: 0x020030E7 RID: 12519
		[CompilerGenerated]
		public class Class2296
		{
			// Token: 0x06013E2A RID: 81450 RVA: 0x0024FF0F File Offset: 0x0024E10F
			public string method_0()
			{
				return this.class2295_0.buff.GetFullStringValue(this.name);
			}

			// Token: 0x04010973 RID: 67955
			public string name;

			// Token: 0x04010974 RID: 67956
			public StimulatorBuffsComponent.Class2295 class2295_0;
		}
	}
}
