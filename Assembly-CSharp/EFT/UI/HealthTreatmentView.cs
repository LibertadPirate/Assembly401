using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F0F RID: 7951
	public abstract class HealthTreatmentView : UIElement
	{
		// Token: 0x17002928 RID: 10536
		// (get) Token: 0x0600F4AE RID: 62638 RVA: 0x0021CADC File Offset: 0x0021ACDC
		// (set) Token: 0x0600F4AF RID: 62639 RVA: 0x0021CAE4 File Offset: 0x0021ACE4
		public bool Active
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
				base.gameObject.SetActive(value);
			}
		}

		// Token: 0x17002929 RID: 10537
		// (get) Token: 0x0600F4B0 RID: 62640 RVA: 0x0021CAF9 File Offset: 0x0021ACF9
		// (set) Token: 0x0600F4B1 RID: 62641 RVA: 0x0021CB01 File Offset: 0x0021AD01
		public float CostTotal { get; set; }

		// Token: 0x1700292A RID: 10538
		// (get) Token: 0x0600F4B2 RID: 62642 RVA: 0x0021CB0A File Offset: 0x0021AD0A
		public string String_0
		{
			get
			{
				return this.ginterface492_0.TreatmentName;
			}
		}

		// Token: 0x0600F4B3 RID: 62643 RVA: 0x005E526C File Offset: 0x005E346C
		public void Show(GInterface492 treatment)
		{
			this.SetSelected(false);
			this.ginterface492_0 = treatment;
			this._treatmentNameField.text = ("UI/HealthTreatmentName_" + this.String_0).Localized(null);
			this._treatmentActionNameField.text = ("UI/HealthTreatmentAction_" + this.String_0).Localized(null);
			this._checkbox.Bind(new Action<bool>(this.SetSelected));
			this.UpdateCost();
			base.ShowGameObject();
		}

		// Token: 0x0600F4B4 RID: 62644 RVA: 0x005E52EC File Offset: 0x005E34EC
		public void SetSelected(bool selected)
		{
			this._checkbox.UpdateValue(selected, false, null, null);
			this.OnSelect.Invoke(selected);
			this._highlight.gameObject.SetActive(selected);
		}

		// Token: 0x0600F4B5 RID: 62645 RVA: 0x0021CB17 File Offset: 0x0021AD17
		public void UpdateCost()
		{
			this._costField.SetMonospaceText(HealthTreatmentServiceView.FormatRublesString(this.CostTotal), true);
		}

		// Token: 0x0600F4B6 RID: 62646 RVA: 0x0021CB30 File Offset: 0x0021AD30
		public HealthTreatmentView()
		{
		}

		// Token: 0x0400BB7A RID: 47994
		private const string string_0 = "UI/HealthTreatmentName_";

		// Token: 0x0400BB7B RID: 47995
		private const string string_1 = "UI/HealthTreatmentAction_";

		// Token: 0x0400BB7C RID: 47996
		[SerializeField]
		private UpdatableToggle _checkbox;

		// Token: 0x0400BB7D RID: 47997
		[SerializeField]
		private TextMeshProUGUI _treatmentNameField;

		// Token: 0x0400BB7E RID: 47998
		[SerializeField]
		private TextMeshProUGUI _treatmentActionNameField;

		// Token: 0x0400BB7F RID: 47999
		[SerializeField]
		private TextMeshProUGUI _costField;

		// Token: 0x0400BB80 RID: 48000
		[SerializeField]
		private Image _highlight;

		// Token: 0x0400BB81 RID: 48001
		[NonSerialized]
		public OnEventClass<bool> OnSelect = new OnEventClass<bool>();

		// Token: 0x0400BB82 RID: 48002
		private GInterface492 ginterface492_0;

		// Token: 0x0400BB83 RID: 48003
		private bool bool_0 = true;

		// Token: 0x0400BB84 RID: 48004
		[CompilerGenerated]
		private float float_0;
	}
}
