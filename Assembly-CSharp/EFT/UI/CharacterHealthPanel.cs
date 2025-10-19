using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.UI.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D9B RID: 7579
	[RequireComponent(typeof(BattleUIComponentAnimation))]
	public class CharacterHealthPanel : UIElement
	{
		// Token: 0x170027F7 RID: 10231
		// (get) Token: 0x0600E820 RID: 59424 RVA: 0x00212C1B File Offset: 0x00210E1B
		// (set) Token: 0x0600E821 RID: 59425 RVA: 0x00212C23 File Offset: 0x00210E23
		public bool AutoHide { get; set; }

		// Token: 0x170027F8 RID: 10232
		// (get) Token: 0x0600E822 RID: 59426 RVA: 0x00212C2C File Offset: 0x00210E2C
		public bool AnyCriticalEffects
		{
			get
			{
				return this.method_2().Any(new Func<IEffect, bool>(CharacterHealthPanel.Class2775.class2775_0.method_0));
			}
		}

		// Token: 0x0600E823 RID: 59427 RVA: 0x00212C58 File Offset: 0x00210E58
		public void Update()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.bool_0 = false;
			this.method_1();
		}

		// Token: 0x0600E824 RID: 59428 RVA: 0x005B1E50 File Offset: 0x005B0050
		public void Show(IHealthController healthController)
		{
			CharacterHealthPanel.Class2776 @class = new CharacterHealthPanel.Class2776();
			this.UI.Dispose();
			base.ShowGameObject();
			if (this.battleUIComponentAnimation_0 == null)
			{
				this.battleUIComponentAnimation_0 = base.gameObject.GetComponent<BattleUIComponentAnimation>();
			}
			this.ihealthController_0 = healthController;
			this.gclass1628_0 = new GClass1628<GClass3056>();
			this.ihealthController_0.EffectStartedEvent += this.method_3;
			this.ihealthController_0.EffectUpdatedEvent += this.method_4;
			this.ihealthController_0.EffectResidualEvent += this.method_5;
			this.ihealthController_0.EffectRemovedEvent += this.method_6;
			this.ihealthController_0.StimulatorBuffEvent += this.method_7;
			this._headImage.Show(this.ihealthController_0, EBodyPart.Head);
			this._chestImage.Show(this.ihealthController_0, EBodyPart.Chest);
			this._stomachImage.Show(this.ihealthController_0, EBodyPart.Stomach);
			this._leftHandImage.Show(this.ihealthController_0, EBodyPart.LeftArm);
			this._rightHandImage.Show(this.ihealthController_0, EBodyPart.RightArm);
			this._leftLegImage.Show(this.ihealthController_0, EBodyPart.LeftLeg);
			this._rightLegImage.Show(this.ihealthController_0, EBodyPart.RightLeg);
			Color white = Color.white;
			if (Singleton<SharedGameSettingsClass>.Instance.Game.Settings.HealthColor.Value == EHealthColorScheme.GreenToRed)
			{
				white.a = 0.2f;
			}
			this._background.color = white;
			this.UI.AddDisposable(new Action(this.method_0));
			@class.icons = EFTHardSettings.Instance.StaticIcons.EffectIcons.EffectIcons;
			this.UI.AddDisposable<GClass3823<GClass1654<GClass3056>, StackedEffectIcon>>(new GClass3823<GClass1654<GClass3056>, StackedEffectIcon>(this.gclass1628_0.BindWhere(new Predicate<GClass3056>(@class.method_0)).Counted(new Func<GClass3056, Sprite>(@class.method_1)), this._effectIconTemplate, this._effectsPanel.transform, new Action<GClass1654<GClass3056>, StackedEffectIcon>(CharacterHealthPanel.Class2775.class2775_0.method_1)));
			this.bool_0 = true;
			this.battleUIComponentAnimation_0.Close();
		}

		// Token: 0x0600E825 RID: 59429 RVA: 0x00212C70 File Offset: 0x00210E70
		public void AnimatedShow(bool autohide)
		{
			this.AutoHide = autohide;
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Show(autohide, 0f).HandleExceptions();
			}
		}

		// Token: 0x0600E826 RID: 59430 RVA: 0x00212C9D File Offset: 0x00210E9D
		public void AnimatedHide(float delaySeconds = 0f)
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Hide(delaySeconds).HandleExceptions();
			}
		}

		// Token: 0x0600E827 RID: 59431 RVA: 0x005B207C File Offset: 0x005B027C
		public void method_0()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.StopAnimation();
			}
			this.bool_0 = false;
			if (this.ihealthController_0 == null)
			{
				return;
			}
			this.ihealthController_0.EffectStartedEvent -= this.method_3;
			this.ihealthController_0.EffectUpdatedEvent -= this.method_4;
			this.ihealthController_0.EffectResidualEvent -= this.method_5;
			this.ihealthController_0.EffectRemovedEvent -= this.method_6;
			this.ihealthController_0.StimulatorBuffEvent -= this.method_7;
			this.ihealthController_0 = null;
		}

		// Token: 0x0600E828 RID: 59432 RVA: 0x005B2130 File Offset: 0x005B0330
		public void method_1()
		{
			List<GClass3056> list = new List<GClass3056>();
			using (List<GClass3056>.Enumerator enumerator = this.method_2().SelectMany(new Func<IEffect, IEnumerable<GClass3056>>(CharacterHealthPanel.Class2775.class2775_0.method_3)).ToList<GClass3056>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CharacterHealthPanel.Class2777 @class = new CharacterHealthPanel.Class2777();
					@class.effectDescription = enumerator.Current;
					GClass3056 gclass = list.FirstOrDefault(new Func<GClass3056, bool>(@class.method_0));
					if (gclass != null && gclass.BuffType == GClass3056.EBuffType.Stimulant)
					{
						gclass.Buffs.AddRange(@class.effectDescription.Buffs);
					}
					else
					{
						list.Add(@class.effectDescription);
					}
				}
			}
			GClass3747.DoFilter(list, null);
			this.gclass1628_0.Clear();
			this.gclass1628_0.AddRange(list);
		}

		// Token: 0x0600E829 RID: 59433 RVA: 0x00212CBE File Offset: 0x00210EBE
		public IEnumerable<IEffect> method_2()
		{
			return this.ihealthController_0.GetAllEffects(EBodyPart.Common).Where(new Func<IEffect, bool>(CharacterHealthPanel.Class2775.class2775_0.method_4));
		}

		// Token: 0x0600E82A RID: 59434 RVA: 0x00212CF0 File Offset: 0x00210EF0
		public void method_3(IEffect effect)
		{
			this.bool_0 = true;
		}

		// Token: 0x0600E82B RID: 59435 RVA: 0x00212CF9 File Offset: 0x00210EF9
		public void method_4(IEffect effect)
		{
			this.bool_0 = true;
		}

		// Token: 0x0600E82C RID: 59436 RVA: 0x00212D02 File Offset: 0x00210F02
		public void method_5(IEffect effect)
		{
			this.bool_0 = true;
		}

		// Token: 0x0600E82D RID: 59437 RVA: 0x00212D0B File Offset: 0x00210F0B
		public void method_6(IEffect effect)
		{
			this.bool_0 = true;
		}

		// Token: 0x0600E82E RID: 59438 RVA: 0x00212D14 File Offset: 0x00210F14
		public void method_7(IPlayerBuff buff)
		{
			this.bool_0 = true;
		}

		// Token: 0x0400AFBD RID: 44989
		[SerializeField]
		private Image _background;

		// Token: 0x0400AFBE RID: 44990
		[SerializeField]
		private BodyPartImage _headImage;

		// Token: 0x0400AFBF RID: 44991
		[SerializeField]
		private BodyPartImage _chestImage;

		// Token: 0x0400AFC0 RID: 44992
		[SerializeField]
		private BodyPartImage _stomachImage;

		// Token: 0x0400AFC1 RID: 44993
		[SerializeField]
		private BodyPartImage _leftHandImage;

		// Token: 0x0400AFC2 RID: 44994
		[SerializeField]
		private BodyPartImage _rightHandImage;

		// Token: 0x0400AFC3 RID: 44995
		[SerializeField]
		private BodyPartImage _leftLegImage;

		// Token: 0x0400AFC4 RID: 44996
		[SerializeField]
		private BodyPartImage _rightLegImage;

		// Token: 0x0400AFC5 RID: 44997
		[SerializeField]
		private GameObject _effectsPanel;

		// Token: 0x0400AFC6 RID: 44998
		[SerializeField]
		private StackedEffectIcon _effectIconTemplate;

		// Token: 0x0400AFC7 RID: 44999
		private BattleUIComponentAnimation battleUIComponentAnimation_0;

		// Token: 0x0400AFC8 RID: 45000
		private IHealthController ihealthController_0;

		// Token: 0x0400AFC9 RID: 45001
		private GClass1628<GClass3056> gclass1628_0;

		// Token: 0x0400AFCA RID: 45002
		private bool bool_0;

		// Token: 0x0400AFCB RID: 45003
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x020033E7 RID: 13287
		[CompilerGenerated]
		[Serializable]
		public class Class2775
		{
			// Token: 0x06014A0A RID: 84490 RVA: 0x00257F93 File Offset: 0x00256193
			public bool method_0(IEffect effect)
			{
				return effect.Critical;
			}

			// Token: 0x06014A0B RID: 84491 RVA: 0x006F4FE8 File Offset: 0x006F31E8
			public void method_1(GClass1654<GClass3056> effect, StackedEffectIcon icon)
			{
				icon.Show(effect, new Func<GClass3056, bool>(CharacterHealthPanel.Class2775.class2775_0.method_2), effect.Count.Value == 1 && effect.Value.EffectState() == EEffectState.Residued);
			}

			// Token: 0x06014A0C RID: 84492 RVA: 0x00257F9B File Offset: 0x0025619B
			public bool method_2(GClass3056 e)
			{
				return e.BuffType != GClass3056.EBuffType.Stackable && e.BuffType != GClass3056.EBuffType.Stimulant;
			}

			// Token: 0x06014A0D RID: 84493 RVA: 0x00257FB4 File Offset: 0x002561B4
			public IEnumerable<GClass3056> method_3(IEffect x)
			{
				return x.DisplayableVariations;
			}

			// Token: 0x06014A0E RID: 84494 RVA: 0x00257FBC File Offset: 0x002561BC
			public bool method_4(IEffect effect)
			{
				return effect.Active || (effect.Critical && effect.Residual);
			}

			// Token: 0x04011495 RID: 70805
			public static readonly CharacterHealthPanel.Class2775 class2775_0 = new CharacterHealthPanel.Class2775();

			// Token: 0x04011496 RID: 70806
			public static Func<IEffect, bool> func_0;

			// Token: 0x04011497 RID: 70807
			public static Func<GClass3056, bool> func_1;

			// Token: 0x04011498 RID: 70808
			public static Action<GClass1654<GClass3056>, StackedEffectIcon> action_0;

			// Token: 0x04011499 RID: 70809
			public static Func<IEffect, IEnumerable<GClass3056>> func_2;

			// Token: 0x0401149A RID: 70810
			public static Func<IEffect, bool> func_3;
		}

		// Token: 0x020033E8 RID: 13288
		[CompilerGenerated]
		public class Class2776
		{
			// Token: 0x06014A10 RID: 84496 RVA: 0x00257FE0 File Offset: 0x002561E0
			public bool method_0(GClass3056 x)
			{
				return this.icons.ContainsKey(x.Type);
			}

			// Token: 0x06014A11 RID: 84497 RVA: 0x00257FF3 File Offset: 0x002561F3
			public Sprite method_1(GClass3056 x)
			{
				return this.icons[x.Type];
			}

			// Token: 0x0401149B RID: 70811
			public Dictionary<Type, Sprite> icons;
		}

		// Token: 0x020033E9 RID: 13289
		[CompilerGenerated]
		public class Class2777
		{
			// Token: 0x06014A13 RID: 84499 RVA: 0x0025800E File Offset: 0x0025620E
			public bool method_0(GClass3056 b)
			{
				return b.Type == this.effectDescription.Type;
			}

			// Token: 0x0401149C RID: 70812
			public GClass3056 effectDescription;
		}
	}
}
