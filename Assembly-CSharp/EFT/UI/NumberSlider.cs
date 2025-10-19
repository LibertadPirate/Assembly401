using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using EFT.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F3C RID: 7996
	public class NumberSlider : UIInputNode, GInterface490<float>
	{
		// Token: 0x0600F674 RID: 63092 RVA: 0x005EAD7C File Offset: 0x005E8F7C
		public void Awake()
		{
			this._slider.onValueChanged.AddListener(new UnityAction<float>(this.method_2));
			this._valueInput.onSelect.AddListener(new UnityAction<string>(this.method_4));
			this._valueInput.onEndEdit.AddListener(new UnityAction<string>(this.method_5));
		}

		// Token: 0x0600F675 RID: 63093 RVA: 0x0021E10A File Offset: 0x0021C30A
		public void Update()
		{
			if (this.bool_0)
			{
				this.method_3();
				this.bool_0 = false;
			}
			if (this.efocusState_0 == NumberSlider.EFocusState.AfterFocusFrame)
			{
				this.efocusState_0 = NumberSlider.EFocusState.NotInFocus;
			}
		}

		// Token: 0x0600F676 RID: 63094 RVA: 0x005EADE0 File Offset: 0x005E8FE0
		public void method_0(string value)
		{
			float num;
			if (!float.TryParse(value, out num))
			{
				float num2;
				num = (float.TryParse(this.string_2, out num2) ? num2 : this.float_1);
			}
			if (num < this.float_1)
			{
				num = this.float_1;
			}
			else if (num > this.float_0)
			{
				num = this.float_0;
			}
			this.method_2(num);
		}

		// Token: 0x0600F677 RID: 63095 RVA: 0x005EAE3C File Offset: 0x005E903C
		public void Show(float minValue, float maxValue, string format)
		{
			this.string_1 = format;
			this.float_1 = minValue;
			this.float_0 = maxValue;
			int length = new Regex("(?<=\\.)(\\d+)").Match(this.method_1(0f)).Length;
			if (this._valueInput != null)
			{
				this._valueInput.readOnly = false;
				this._valueInput.characterValidation = ((length == 0) ? TMP_InputField.CharacterValidation.Integer : TMP_InputField.CharacterValidation.Decimal);
				string text = this.method_1(minValue);
				string text2 = this.method_1(maxValue);
				this._valueInput.characterLimit = Math.Max(text.Length, text2.Length);
			}
			this._slider.minValue = minValue;
			this._slider.maxValue = maxValue;
		}

		// Token: 0x0600F678 RID: 63096 RVA: 0x0021E131 File Offset: 0x0021C331
		public string method_1(float value)
		{
			if (!string.IsNullOrEmpty(this.string_1))
			{
				return value.ToString(this.string_1);
			}
			return value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600F679 RID: 63097 RVA: 0x005EAEF0 File Offset: 0x005E90F0
		public void method_2(float value)
		{
			int length = new Regex("(?<=\\.)(\\d+)").Match(this.method_1(value)).Length;
			value = GClass842.RoundFloatValue(value, length);
			string text = this.method_1(value);
			if (this._valueInput != null && this._valueInput.text != text)
			{
				this._valueInput.text = text;
			}
			if (this._slider.value.ToString(CultureInfo.InvariantCulture) != text)
			{
				this._slider.value = value;
			}
			Action<float> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(value);
		}

		// Token: 0x0600F67A RID: 63098 RVA: 0x005EAF98 File Offset: 0x005E9198
		public void UpdateValue(float value, bool sendCallback = true, float? min = null, float? max = null)
		{
			if (Math.Abs(this._slider.maxValue) < Mathf.Epsilon)
			{
				return;
			}
			value = ((min == null || max == null) ? Mathf.Clamp(value, 0f, this._slider.maxValue) : Mathf.Clamp(value, min.Value, max.Value));
			this.method_2(value);
		}

		// Token: 0x0600F67B RID: 63099 RVA: 0x0021E15A File Offset: 0x0021C35A
		public void Bind(Action<float> valueChanged)
		{
			this.action_0 = valueChanged;
		}

		// Token: 0x0600F67C RID: 63100 RVA: 0x0021E163 File Offset: 0x0021C363
		public float CurrentValue()
		{
			return this._slider.value;
		}

		// Token: 0x0600F67D RID: 63101 RVA: 0x0021E170 File Offset: 0x0021C370
		public void method_3()
		{
			this.method_0(this.string_2);
		}

		// Token: 0x0600F67E RID: 63102 RVA: 0x0021E17E File Offset: 0x0021C37E
		public void DeSelect()
		{
			if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
			this.efocusState_0 = NumberSlider.EFocusState.AfterFocusFrame;
		}

		// Token: 0x0600F67F RID: 63103 RVA: 0x0021E1AB File Offset: 0x0021C3AB
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (this.efocusState_0 != NumberSlider.EFocusState.NotInFocus && command.IsCommand(ECommand.Escape))
			{
				this.bool_0 = true;
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600F680 RID: 63104 RVA: 0x0021E1C9 File Offset: 0x0021C3C9
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600F681 RID: 63105 RVA: 0x0021E1CB File Offset: 0x0021C3CB
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600F683 RID: 63107 RVA: 0x0021E1D6 File Offset: 0x0021C3D6
		[CompilerGenerated]
		public void method_4(string value)
		{
			this.bool_0 = false;
			this.efocusState_0 = NumberSlider.EFocusState.InFocus;
			this.string_2 = this._valueInput.text;
		}

		// Token: 0x0600F684 RID: 63108 RVA: 0x0021E1F7 File Offset: 0x0021C3F7
		[CompilerGenerated]
		public void method_5(string value)
		{
			this.method_0(value);
			this.DeSelect();
		}

		// Token: 0x0400BCF7 RID: 48375
		private const string string_0 = "(?<=\\.)(\\d+)";

		// Token: 0x0400BCF8 RID: 48376
		[SerializeField]
		private Slider _slider;

		// Token: 0x0400BCF9 RID: 48377
		[SerializeField]
		private TMP_InputField _valueInput;

		// Token: 0x0400BCFA RID: 48378
		private string string_1;

		// Token: 0x0400BCFB RID: 48379
		private float float_0;

		// Token: 0x0400BCFC RID: 48380
		private float float_1;

		// Token: 0x0400BCFD RID: 48381
		private string string_2;

		// Token: 0x0400BCFE RID: 48382
		private Action<float> action_0;

		// Token: 0x0400BCFF RID: 48383
		private bool bool_0;

		// Token: 0x0400BD00 RID: 48384
		private NumberSlider.EFocusState efocusState_0;

		// Token: 0x0200364D RID: 13901
		public enum EFocusState
		{
			// Token: 0x04011CE3 RID: 72931
			NotInFocus,
			// Token: 0x04011CE4 RID: 72932
			InFocus,
			// Token: 0x04011CE5 RID: 72933
			AfterFocusFrame
		}
	}
}
