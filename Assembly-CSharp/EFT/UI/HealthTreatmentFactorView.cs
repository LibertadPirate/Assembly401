using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F0D RID: 7949
	public class HealthTreatmentFactorView : HealthTreatmentView
	{
		// Token: 0x0600F490 RID: 62608 RVA: 0x005E45D0 File Offset: 0x005E27D0
		public void Show(GInterface493 observer)
		{
			this.ginterface493_0 = observer;
			HealthTreatmentFactorView.HealthFactorSettings healthFactorSettings = this._healthFactorsSettings[observer.FactorType];
			this._valueToHealField.color = healthFactorSettings.Color;
			this._icon.sprite = healthFactorSettings.Icon;
			base.Show(observer);
			this.UI.AddDisposable(this.ginterface493_0.Subscribe(new Action(this.method_0)));
			this.method_0();
		}

		// Token: 0x0600F491 RID: 62609 RVA: 0x005E4648 File Offset: 0x005E2848
		public void method_0()
		{
			base.CostTotal = this.ginterface493_0.TreatmentCost;
			float valueToHeal = this.ginterface493_0.ValueToHeal;
			this._valueToHealField.text = ((int)Math.Round((double)valueToHeal)).ToString();
			base.Active = this.ginterface493_0.Active;
			if (base.Active)
			{
				base.UpdateCost();
			}
		}

		// Token: 0x0400BB53 RID: 47955
		[SerializeField]
		private TextMeshProUGUI _valueToHealField;

		// Token: 0x0400BB54 RID: 47956
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BB55 RID: 47957
		[SerializeField]
		private Dictionary<EHealthFactorType, HealthTreatmentFactorView.HealthFactorSettings> _healthFactorsSettings;

		// Token: 0x0400BB56 RID: 47958
		private GInterface493 ginterface493_0;

		// Token: 0x0200360A RID: 13834
		[Serializable]
		public struct HealthFactorSettings
		{
			// Token: 0x04011C00 RID: 72704
			[SerializeField]
			public Color Color;

			// Token: 0x04011C01 RID: 72705
			[SerializeField]
			public Sprite Icon;
		}
	}
}
