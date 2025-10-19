using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using UnityEngine;

namespace EFT.UI.Health
{
	// Token: 0x0200205F RID: 8287
	public class DamagePanel : UIElement
	{
		// Token: 0x17002A9A RID: 10906
		// (get) Token: 0x060101D4 RID: 66004 RVA: 0x006146B4 File Offset: 0x006128B4
		public bool Boolean_0
		{
			get
			{
				IHealthController healthController = this.ihealthController_0;
				return healthController != null && healthController.GetBodyPartHealth(this.ebodyPart_0, false).AtMaximum;
			}
		}

		// Token: 0x060101D5 RID: 66005 RVA: 0x006146E4 File Offset: 0x006128E4
		public void Show(IHealthController healthController, EBodyPart bodyPart, GClass2198 damage)
		{
			DamagePanel.Class3393 @class = new DamagePanel.Class3393();
			@class.healthController = healthController;
			@class.damagePanel_0 = this;
			this.method_2();
			this.ebodyPart_0 = bodyPart;
			this.ihealthController_0 = @class.healthController;
			List<GClass2200> list;
			if (damage.BodyParts.TryGetValue(this.ebodyPart_0, out list) && list.Count != 0 && !this.Boolean_0)
			{
				base.ShowGameObject();
				this.gclass1628_0 = new GClass1628<DamagePanel.Class3391>
				{
					this.method_1(GClass2200.EDamageResult.Regular, list)
				};
				if (damage.LethalDamagePart == this.ebodyPart_0 && damage.LethalDamage != null)
				{
					this.gclass1628_0.Add(this.method_1(GClass2200.EDamageResult.Lethal, new List<GClass2200>
					{
						damage.LethalDamage
					}));
				}
				this.UI.AddDisposable(new Action(this.method_2));
				this.UI.AddDisposable<GClass3823<DamagePanel.Class3391, DamageIcon>>(new GClass3823<DamagePanel.Class3391, DamageIcon>(this.gclass1628_0, this._damageIconTemplate, base.transform, new Action<DamagePanel.Class3391, DamageIcon>(DamagePanel.Class3392.class3392_0.method_0)));
				@class.healthController.HealthChangedEvent += this.method_0;
				this.UI.AddDisposable(new Action(@class.method_0));
				return;
			}
			this.Close();
		}

		// Token: 0x060101D6 RID: 66006 RVA: 0x00227240 File Offset: 0x00225440
		public void method_0(EBodyPart bodyPart, float diff, DamageInfoStruct damageInfo)
		{
			if (this.Boolean_0)
			{
				this.Close();
			}
		}

		// Token: 0x060101D7 RID: 66007 RVA: 0x00614834 File Offset: 0x00612A34
		public DamagePanel.Class3391 method_1(GClass2200.EDamageResult resultType, List<GClass2200> damageHistory)
		{
			GClass2200 gclass = null;
			DamagePanel.Class3391 @class = new DamagePanel.Class3391(resultType);
			foreach (GClass2200 gclass2 in damageHistory)
			{
				if (gclass != null && gclass.IsEqual(gclass2, true))
				{
					gclass.Add(gclass2);
				}
				else
				{
					if (gclass != null)
					{
						@class.Add(gclass);
					}
					gclass = gclass2.Clone();
				}
			}
			if (gclass != null)
			{
				@class.Add(gclass);
			}
			return @class;
		}

		// Token: 0x060101D8 RID: 66008 RVA: 0x00227250 File Offset: 0x00225450
		public void method_2()
		{
			GClass1628<DamagePanel.Class3391> gclass = this.gclass1628_0;
			if (gclass != null)
			{
				gclass.Clear();
			}
			this.gclass1628_0 = null;
			this.ihealthController_0 = null;
		}

		// Token: 0x0400C605 RID: 50693
		[SerializeField]
		private DamageIcon _damageIconTemplate;

		// Token: 0x0400C606 RID: 50694
		private GClass1628<DamagePanel.Class3391> gclass1628_0;

		// Token: 0x0400C607 RID: 50695
		private IHealthController ihealthController_0;

		// Token: 0x0400C608 RID: 50696
		private EBodyPart ebodyPart_0;

		// Token: 0x020037A8 RID: 14248
		public class Class3391 : List<GClass2200>
		{
			// Token: 0x0601558C RID: 87436 RVA: 0x00260322 File Offset: 0x0025E522
			public Class3391(GClass2200.EDamageResult resultType)
			{
				this.ResultType = resultType;
			}

			// Token: 0x04012157 RID: 74071
			public readonly GClass2200.EDamageResult ResultType;
		}

		// Token: 0x020037A9 RID: 14249
		[CompilerGenerated]
		[Serializable]
		public class Class3392
		{
			// Token: 0x0601558F RID: 87439 RVA: 0x00260345 File Offset: 0x0025E545
			public void method_0(DamagePanel.Class3391 dmg, DamageIcon view)
			{
				view.Show(dmg.ResultType, dmg);
			}

			// Token: 0x04012158 RID: 74072
			public static readonly DamagePanel.Class3392 class3392_0 = new DamagePanel.Class3392();

			// Token: 0x04012159 RID: 74073
			public static Action<DamagePanel.Class3391, DamageIcon> action_0;
		}

		// Token: 0x020037AA RID: 14250
		[CompilerGenerated]
		public class Class3393
		{
			// Token: 0x06015591 RID: 87441 RVA: 0x0026035C File Offset: 0x0025E55C
			public void method_0()
			{
				this.healthController.HealthChangedEvent -= this.damagePanel_0.method_0;
			}

			// Token: 0x0401215A RID: 74074
			public IHealthController healthController;

			// Token: 0x0401215B RID: 74075
			public DamagePanel damagePanel_0;
		}
	}
}
