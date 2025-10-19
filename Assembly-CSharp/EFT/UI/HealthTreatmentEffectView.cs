using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F0C RID: 7948
	public class HealthTreatmentEffectView : HealthTreatmentView
	{
		// Token: 0x0600F48D RID: 62605 RVA: 0x005E4480 File Offset: 0x005E2680
		public void Show(GClass3850 effectObserver)
		{
			HealthTreatmentEffectView.Class3107 @class = new HealthTreatmentEffectView.Class3107();
			this.gclass3850_0 = effectObserver;
			this.gclass1628_0.Clear();
			@class.tooltip = ItemUiContext.Instance.Tooltip;
			while (this._effectViewsContainer.childCount > 0)
			{
				UnityEngine.Object.DestroyImmediate(this._effectViewsContainer.GetChild(0).gameObject);
			}
			base.Show(effectObserver);
			this.UI.AddDisposable<GClass3823<GClass3056, EffectIcon>>(new GClass3823<GClass3056, EffectIcon>(this.gclass1628_0, this._effectIconTemplate, this._effectViewsContainer, new Action<GClass3056, EffectIcon>(@class.method_0)));
			this.UI.AddDisposable(effectObserver.Subscribe(new Action(this.method_0)));
			this.method_0();
		}

		// Token: 0x0600F48E RID: 62606 RVA: 0x005E4534 File Offset: 0x005E2734
		public void method_0()
		{
			this.gclass1628_0.Clear();
			base.CostTotal = this.gclass3850_0.TreatmentCost;
			List<GInterface327> effects = this.gclass3850_0.Effects;
			base.Active = effects.Any<GInterface327>();
			if (!base.Active)
			{
				return;
			}
			foreach (GInterface327 ginterface in effects)
			{
				GClass3056[] displayableVariations = ginterface.DisplayableVariations;
				this.gclass1628_0.AddRange(displayableVariations);
			}
			base.UpdateCost();
		}

		// Token: 0x0400BB4F RID: 47951
		[SerializeField]
		private RectTransform _effectViewsContainer;

		// Token: 0x0400BB50 RID: 47952
		[SerializeField]
		private EffectIcon _effectIconTemplate;

		// Token: 0x0400BB51 RID: 47953
		private GClass3850 gclass3850_0;

		// Token: 0x0400BB52 RID: 47954
		private GClass1628<GClass3056> gclass1628_0 = new GClass1628<GClass3056>();

		// Token: 0x02003609 RID: 13833
		[CompilerGenerated]
		public class Class3107
		{
			// Token: 0x0601503B RID: 86075 RVA: 0x0025C5A8 File Offset: 0x0025A7A8
			public void method_0(GClass3056 effect, EffectIcon view)
			{
				view.Show(effect, this.tooltip, false);
			}

			// Token: 0x04011BFF RID: 72703
			public SimpleTooltip tooltip;
		}
	}
}
