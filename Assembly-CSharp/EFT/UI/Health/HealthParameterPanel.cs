using System;
using System.Globalization;
using EFT.HealthSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Health
{
	// Token: 0x02002061 RID: 8289
	public class HealthParameterPanel : MonoBehaviour
	{
		// Token: 0x060101E2 RID: 66018 RVA: 0x002272E5 File Offset: 0x002254E5
		public virtual void Awake()
		{
			this.color_0 = this._currentValue.color;
		}

		// Token: 0x060101E3 RID: 66019 RVA: 0x00614964 File Offset: 0x00612B64
		public void SetParameterValue(ValueStruct value, float warningThreshold, int roundValue, bool countFromTop = false, bool forceUpdate = false)
		{
			if (!this.method_0(value, warningThreshold, roundValue) && !forceUpdate)
			{
				return;
			}
			this.float_3 = value.Maximum;
			this.float_2 = value.Current;
			this.float_0 = warningThreshold;
			this.float_1 = (float)roundValue;
			string text;
			if (roundValue > 0)
			{
				text = Math.Round((double)value.Current, roundValue).ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				text = ((value.Normalized > 0.5f) ? Math.Floor((double)value.Current) : Math.Ceiling((double)value.Current)).ToString("F0", CultureInfo.InvariantCulture);
			}
			int num = this._minimalStringLength - text.Length;
			if (num > 0)
			{
				string text2 = ColorUtility.ToHtmlStringRGBA(this._additionalZerosColor);
				string value2 = string.Concat(new string[]
				{
					"<color=#",
					text2,
					">",
					new string('0', num),
					"</color>"
				});
				text = text.Insert(0, value2);
			}
			this._currentValue.SetMonospaceText(text, true);
			if (this._maxValue != null)
			{
				this._maxValue.SetMonospaceText(string.Format("/{0:0}", value.Maximum), true);
			}
			if (warningThreshold >= 0f)
			{
				bool flag;
				Color color = (flag = (countFromTop ? ((float)((int)value.Current) >= warningThreshold) : ((float)((int)value.Current) <= warningThreshold))) ? this._warningColor : this.color_0;
				this._currentValue.color = color;
				if (this._icon != null)
				{
					this._icon.color = color;
				}
				if (this._glow != null && this._glow.gameObject.activeSelf != flag)
				{
					this._glow.gameObject.SetActive(flag);
					if (this._statusOkGlow != null)
					{
						this._statusOkGlow.gameObject.SetActive(!flag);
						return;
					}
				}
				else if (this._statusOkGlow != null && this._statusOkGlow.gameObject.activeSelf != !flag)
				{
					this._statusOkGlow.gameObject.SetActive(!flag);
					return;
				}
			}
			else if (this._statusOkGlow != null)
			{
				this._statusOkGlow.gameObject.SetActive(true);
			}
		}

		// Token: 0x060101E4 RID: 66020 RVA: 0x00614BBC File Offset: 0x00612DBC
		public void SetWarningColor(bool display, bool useAlternative)
		{
			Color color = display ? (useAlternative ? this._alternativeWarningColor : this._warningColor) : this.color_0;
			this._currentValue.color = color;
			if (this._icon != null)
			{
				this._icon.color = color;
			}
		}

		// Token: 0x060101E5 RID: 66021 RVA: 0x00614C0C File Offset: 0x00612E0C
		public bool method_0(ValueStruct value, float warningThreshold, int roundValue)
		{
			return Math.Abs(value.Maximum - this.float_3) >= float.Epsilon || Math.Abs(value.Current - this.float_2) >= float.Epsilon || Math.Abs(warningThreshold - this.float_0) >= float.Epsilon || Math.Abs((float)roundValue - this.float_1) >= float.Epsilon;
		}

		// Token: 0x0400C60F RID: 50703
		[SerializeField]
		private TMP_Text _currentValue;

		// Token: 0x0400C610 RID: 50704
		[SerializeField]
		private TMP_Text _maxValue;

		// Token: 0x0400C611 RID: 50705
		[SerializeField]
		private Image _statusOkGlow;

		// Token: 0x0400C612 RID: 50706
		[SerializeField]
		private Image _glow;

		// Token: 0x0400C613 RID: 50707
		[SerializeField]
		private Image _icon;

		// Token: 0x0400C614 RID: 50708
		[SerializeField]
		private Color _warningColor;

		// Token: 0x0400C615 RID: 50709
		[SerializeField]
		private Color _alternativeWarningColor;

		// Token: 0x0400C616 RID: 50710
		[SerializeField]
		private int _minimalStringLength = -1;

		// Token: 0x0400C617 RID: 50711
		[SerializeField]
		private Color _additionalZerosColor = new Color(0.6f, 0.6f, 0.6f, 0.2f);

		// Token: 0x0400C618 RID: 50712
		private float float_0 = float.MinValue;

		// Token: 0x0400C619 RID: 50713
		private float float_1 = float.MinValue;

		// Token: 0x0400C61A RID: 50714
		private float float_2 = float.MinValue;

		// Token: 0x0400C61B RID: 50715
		private float float_3 = float.MinValue;

		// Token: 0x0400C61C RID: 50716
		private Color color_0;
	}
}
