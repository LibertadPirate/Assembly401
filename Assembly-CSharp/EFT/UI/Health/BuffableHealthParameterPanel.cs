using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Health
{
	// Token: 0x0200205D RID: 8285
	public class BuffableHealthParameterPanel : HealthParameterPanel
	{
		// Token: 0x060101C7 RID: 65991 RVA: 0x00614420 File Offset: 0x00612620
		public void SetBuffValue(float value, bool active, bool positiveIncrease = true)
		{
			if (!this.bool_0)
			{
				this.method_1();
			}
			if (Mathf.Approximately(value, this.float_4))
			{
				bool? flag = this.nullable_0;
				if (flag.GetValueOrDefault() == active & flag != null)
				{
					return;
				}
			}
			this.float_4 = value;
			this.nullable_0 = new bool?(active);
			this._downBuffArrow.gameObject.SetActive(value < 0f);
			this._upBuffArrow.gameObject.SetActive(value > 0f);
			this._buffValue.gameObject.SetActive(value > 0f || value < 0f);
			bool flag2 = positiveIncrease ? value.Positive() : value.Negative();
			this._buffValue.SetMonospaceText(value.ToString("0.00"), true);
			this._buffValue.color = (flag2 ? BuffableHealthParameterPanel.color_1 : BuffableHealthParameterPanel.color_2);
			this._downBuffArrow.color = (positiveIncrease ? BuffableHealthParameterPanel.color_2 : BuffableHealthParameterPanel.color_1);
			this._upBuffArrow.color = (positiveIncrease ? BuffableHealthParameterPanel.color_1 : BuffableHealthParameterPanel.color_2);
			this.animator_0.SetBool("Active", active);
			this.animator_1.SetBool("Active", active);
		}

		// Token: 0x060101C8 RID: 65992 RVA: 0x0022710C File Offset: 0x0022530C
		public void DisableBuff()
		{
			this._upBuffArrow.gameObject.SetActive(false);
			this._downBuffArrow.gameObject.SetActive(false);
			this._buffValue.gameObject.SetActive(false);
		}

		// Token: 0x060101C9 RID: 65993 RVA: 0x00227141 File Offset: 0x00225341
		public virtual void OnEnable()
		{
			this.nullable_0 = new bool?(this.animator_0.GetBool("Active"));
		}

		// Token: 0x060101CA RID: 65994 RVA: 0x0022715E File Offset: 0x0022535E
		public override void Awake()
		{
			if (!this.bool_0)
			{
				this.method_1();
			}
			base.Awake();
		}

		// Token: 0x060101CB RID: 65995 RVA: 0x00227174 File Offset: 0x00225374
		public void method_1()
		{
			this.bool_0 = true;
			this.animator_0 = this._upBuffArrow.gameObject.GetComponent<Animator>();
			this.animator_1 = this._downBuffArrow.gameObject.GetComponent<Animator>();
		}

		// Token: 0x0400C5F6 RID: 50678
		private const string string_0 = "Active";

		// Token: 0x0400C5F7 RID: 50679
		[SerializeField]
		private Image _upBuffArrow;

		// Token: 0x0400C5F8 RID: 50680
		[SerializeField]
		private Image _downBuffArrow;

		// Token: 0x0400C5F9 RID: 50681
		[SerializeField]
		private TMP_Text _buffValue;

		// Token: 0x0400C5FA RID: 50682
		private static readonly Color color_1 = new Color(0.349f, 0.667f, 0.835f);

		// Token: 0x0400C5FB RID: 50683
		private static readonly Color color_2 = new Color(0.729f, 0f, 0f);

		// Token: 0x0400C5FC RID: 50684
		private Animator animator_0;

		// Token: 0x0400C5FD RID: 50685
		private Animator animator_1;

		// Token: 0x0400C5FE RID: 50686
		private float float_4 = float.MinValue;

		// Token: 0x0400C5FF RID: 50687
		private bool? nullable_0;

		// Token: 0x0400C600 RID: 50688
		private bool bool_0;
	}
}
