using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DB1 RID: 7601
	public class EffectsPanel : UIElement
	{
		// Token: 0x0600E8D2 RID: 59602 RVA: 0x0021371E File Offset: 0x0021191E
		public void Update()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.bool_0 = false;
			this.method_0();
		}

		// Token: 0x0600E8D3 RID: 59603 RVA: 0x005B4054 File Offset: 0x005B2254
		public void Show(IHealthController healthController, EBodyPart bodyPart, SimpleTooltip tooltip)
		{
			EffectsPanel.Class2788 @class = new EffectsPanel.Class2788();
			@class.tooltip = tooltip;
			base.ShowGameObject();
			this.method_6();
			this.ebodyPart_0 = bodyPart;
			this.ihealthController_0 = healthController;
			this.gclass1628_0 = new GClass1628<GClass3056>();
			this.dictionary_0 = EFTHardSettings.Instance.StaticIcons.EffectIcons.EffectIcons;
			this.bool_0 = true;
			this.ihealthController_0.EffectStartedEvent += this.method_1;
			this.ihealthController_0.EffectUpdatedEvent += this.method_2;
			this.ihealthController_0.EffectResidualEvent += this.method_3;
			this.ihealthController_0.EffectRemovedEvent += this.method_4;
			this.ihealthController_0.StimulatorBuffEvent += this.method_5;
			this.UI.AddDisposable(new Action(this.method_6));
			this.UI.AddDisposable<GClass3823<GClass3056, EffectIcon>>(new GClass3823<GClass3056, EffectIcon>(this.gclass1628_0, this._effectIconTemplate, base.transform, new Action<GClass3056, EffectIcon>(@class.method_0)));
		}

		// Token: 0x0600E8D4 RID: 59604 RVA: 0x00213736 File Offset: 0x00211936
		public void SetEffectsFilter(IEnumerable<Type> effectsFilter)
		{
			this.ienumerable_0 = effectsFilter;
		}

		// Token: 0x0600E8D5 RID: 59605 RVA: 0x005B4170 File Offset: 0x005B2370
		public void method_0()
		{
			List<GClass3056> list = new List<GClass3056>();
			List<IEffect> list2 = this.ihealthController_0.GetAllActiveEffects(this.ebodyPart_0).ToList<IEffect>();
			List<IEffect> list3 = this.ihealthController_0.GetAllResidualEffects(this.ebodyPart_0).ToList<IEffect>();
			IEffect[] array = new IEffect[list2.Count + list3.Count];
			list2.CopyTo(array, 0);
			list3.CopyTo(array, list2.Count);
			foreach (IEffect effect in array)
			{
				if (this.method_7(effect.Type))
				{
					using (IEnumerator<GClass3056> enumerator = effect.DisplayableVariations.Where(new Func<GClass3056, bool>(this.method_8)).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							EffectsPanel.Class2786 @class = new EffectsPanel.Class2786();
							@class.newEffect = enumerator.Current;
							GClass3056.EBuffType buffType = @class.newEffect.BuffType;
							if (buffType != GClass3056.EBuffType.Stackable)
							{
								if (buffType == GClass3056.EBuffType.Stimulant)
								{
									if (list.FirstOrDefault(new Func<GClass3056, bool>(@class.method_1)) != null)
									{
										continue;
									}
								}
							}
							else
							{
								GClass3056 gclass = list.FirstOrDefault(new Func<GClass3056, bool>(@class.method_0));
								if (gclass != null)
								{
									if (gclass.TimeLeft > @class.newEffect.TimeLeft)
									{
										continue;
									}
									list.Remove(gclass);
								}
							}
							list.Add(@class.newEffect);
						}
					}
				}
			}
			foreach (GInterface377 ginterface in this.ihealthController_0.FindActiveEffects<GInterface377>(EBodyPart.Common))
			{
				IPlayerBuff[] activeBuffs = ginterface.ActiveBuffs;
				for (int i = 0; i < activeBuffs.Length; i++)
				{
					EffectsPanel.Class2787 class2 = new EffectsPanel.Class2787();
					class2.activeBuff = activeBuffs[i];
					GClass3055 description = new GClass3055(class2.activeBuff);
					GClass3056 gclass2 = list.FirstOrDefault(new Func<GClass3056, bool>(class2.method_0));
					if (gclass2 != null && class2.activeBuff.Active)
					{
						gclass2.Add(description);
					}
				}
			}
			this.bool_1 = GClass3747.DoFilter(list, this.ihealthController_0.GetAllEffects(EBodyPart.Common).Where(new Func<IEffect, bool>(EffectsPanel.Class2784.class2784_0.method_0)));
			this.gclass1628_0.Clear();
			this.gclass1628_0.AddRange(list);
		}

		// Token: 0x0600E8D6 RID: 59606 RVA: 0x0021373F File Offset: 0x0021193F
		public void method_1(IEffect effect)
		{
			if (effect.BodyPart == this.ebodyPart_0 || this.bool_1)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x0600E8D7 RID: 59607 RVA: 0x0021375E File Offset: 0x0021195E
		public void method_2(IEffect effect)
		{
			if (effect.BodyPart == this.ebodyPart_0)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x0600E8D8 RID: 59608 RVA: 0x00213775 File Offset: 0x00211975
		public void method_3(IEffect effect)
		{
			if (effect.BodyPart == this.ebodyPart_0)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x0600E8D9 RID: 59609 RVA: 0x0021378C File Offset: 0x0021198C
		public void method_4(IEffect effect)
		{
			if (effect.BodyPart == this.ebodyPart_0 || this.bool_1)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x0600E8DA RID: 59610 RVA: 0x002137AB File Offset: 0x002119AB
		public void method_5(IPlayerBuff buff)
		{
			if (buff.BodyPart == this.ebodyPart_0)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x0600E8DB RID: 59611 RVA: 0x005B43E8 File Offset: 0x005B25E8
		public void method_6()
		{
			this.bool_0 = false;
			this.bool_1 = false;
			if (this.ihealthController_0 == null)
			{
				return;
			}
			this.ihealthController_0.EffectStartedEvent -= this.method_1;
			this.ihealthController_0.EffectUpdatedEvent -= this.method_2;
			this.ihealthController_0.EffectResidualEvent -= this.method_3;
			this.ihealthController_0.EffectRemovedEvent -= this.method_4;
			this.ihealthController_0.StimulatorBuffEvent -= this.method_5;
			this.ihealthController_0 = null;
			this.gclass1628_0.Clear();
			this.gclass1628_0 = null;
		}

		// Token: 0x0600E8DD RID: 59613 RVA: 0x005B4498 File Offset: 0x005B2698
		[CompilerGenerated]
		public bool method_7(Type effect)
		{
			EffectsPanel.Class2785 @class = new EffectsPanel.Class2785();
			@class.effect = effect;
			return this.ienumerable_0 == null || this.ienumerable_0.Any(new Func<Type, bool>(@class.method_0));
		}

		// Token: 0x0600E8DE RID: 59614 RVA: 0x002137CA File Offset: 0x002119CA
		[CompilerGenerated]
		public bool method_8(GClass3056 variation)
		{
			return this.dictionary_0.ContainsKey(variation.Type);
		}

		// Token: 0x0400B070 RID: 45168
		[SerializeField]
		private EffectIcon _effectIconTemplate;

		// Token: 0x0400B071 RID: 45169
		private EBodyPart ebodyPart_0;

		// Token: 0x0400B072 RID: 45170
		private IHealthController ihealthController_0;

		// Token: 0x0400B073 RID: 45171
		private GClass1628<GClass3056> gclass1628_0;

		// Token: 0x0400B074 RID: 45172
		private Dictionary<Type, Sprite> dictionary_0;

		// Token: 0x0400B075 RID: 45173
		private bool bool_0;

		// Token: 0x0400B076 RID: 45174
		private bool bool_1;

		// Token: 0x0400B077 RID: 45175
		private IEnumerable<Type> ienumerable_0;

		// Token: 0x020033F9 RID: 13305
		[CompilerGenerated]
		[Serializable]
		public class Class2784
		{
			// Token: 0x06014A3A RID: 84538 RVA: 0x0025817A File Offset: 0x0025637A
			public bool method_0(IEffect effect)
			{
				return effect.Active;
			}

			// Token: 0x040114D4 RID: 70868
			public static readonly EffectsPanel.Class2784 class2784_0 = new EffectsPanel.Class2784();

			// Token: 0x040114D5 RID: 70869
			public static Func<IEffect, bool> func_0;
		}

		// Token: 0x020033FA RID: 13306
		[CompilerGenerated]
		public class Class2785
		{
			// Token: 0x06014A3C RID: 84540 RVA: 0x0025818A File Offset: 0x0025638A
			public bool method_0(Type filter)
			{
				return filter.IsAssignableFrom(this.effect);
			}

			// Token: 0x040114D6 RID: 70870
			public Type effect;
		}

		// Token: 0x020033FB RID: 13307
		[CompilerGenerated]
		public class Class2786
		{
			// Token: 0x06014A3E RID: 84542 RVA: 0x002581A0 File Offset: 0x002563A0
			public bool method_0(GClass3056 d)
			{
				return d.Type == this.newEffect.Type;
			}

			// Token: 0x06014A3F RID: 84543 RVA: 0x002581B8 File Offset: 0x002563B8
			public bool method_1(GClass3056 d)
			{
				return d.Type == this.newEffect.Type;
			}

			// Token: 0x040114D7 RID: 70871
			public GClass3056 newEffect;
		}

		// Token: 0x020033FC RID: 13308
		[CompilerGenerated]
		public class Class2787
		{
			// Token: 0x06014A41 RID: 84545 RVA: 0x002581D8 File Offset: 0x002563D8
			public bool method_0(GClass3056 x)
			{
				return x.Type == this.activeBuff.BuffType;
			}

			// Token: 0x040114D8 RID: 70872
			public IPlayerBuff activeBuff;
		}

		// Token: 0x020033FD RID: 13309
		[CompilerGenerated]
		public class Class2788
		{
			// Token: 0x06014A43 RID: 84547 RVA: 0x002581F8 File Offset: 0x002563F8
			public void method_0(GClass3056 effect, EffectIcon view)
			{
				view.Show(effect, this.tooltip, effect.EffectState() == EEffectState.Residued);
			}

			// Token: 0x040114D9 RID: 70873
			public SimpleTooltip tooltip;
		}
	}
}
