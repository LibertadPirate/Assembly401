using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020AD RID: 8365
	public class RequirementView : UIElement
	{
		// Token: 0x14000452 RID: 1106
		// (add) Token: 0x06010551 RID: 66897 RVA: 0x00625958 File Offset: 0x00623B58
		// (remove) Token: 0x06010552 RID: 66898 RVA: 0x00625990 File Offset: 0x00623B90
		public event Action OnQuantityChange
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002B38 RID: 11064
		// (get) Token: 0x06010553 RID: 66899 RVA: 0x00229AD0 File Offset: 0x00227CD0
		public ECurrencyType CurrencyType
		{
			get
			{
				return this._currency;
			}
		}

		// Token: 0x17002B39 RID: 11065
		// (get) Token: 0x06010554 RID: 66900 RVA: 0x00229AD8 File Offset: 0x00227CD8
		public HandoverRequirement Requirement
		{
			get
			{
				return new HandoverRequirement(this.String_0, (double)this.int_0, false, false);
			}
		}

		// Token: 0x17002B3A RID: 11066
		// (get) Token: 0x06010555 RID: 66901 RVA: 0x00229AEE File Offset: 0x00227CEE
		// (set) Token: 0x06010556 RID: 66902 RVA: 0x00229AF6 File Offset: 0x00227CF6
		public EntityNodeClass Node { get; set; }

		// Token: 0x17002B3B RID: 11067
		// (get) Token: 0x06010557 RID: 66903 RVA: 0x00229AFF File Offset: 0x00227CFF
		public string String_0
		{
			get
			{
				return GClass3130.GetCurrencyId(this._currency);
			}
		}

		// Token: 0x06010558 RID: 66904 RVA: 0x00229B11 File Offset: 0x00227D11
		public void Awake()
		{
			this._inputField.onValueChanged.AddListener(new UnityAction<string>(this.method_0));
			this._clearButton.onClick.AddListener(new UnityAction(this.ResetRequirementInformation));
		}

		// Token: 0x06010559 RID: 66905 RVA: 0x00229B4B File Offset: 0x00227D4B
		public void Show(HandbookClass handbook)
		{
			this.Node = handbook.StructuredItems[this.String_0];
			base.ShowGameObject();
			this.ResetRequirementInformation();
		}

		// Token: 0x0601055A RID: 66906 RVA: 0x00229B70 File Offset: 0x00227D70
		public void ResetRequirementInformation()
		{
			bool flag = this.int_0 != 0;
			this._inputField.text = "";
			this.int_0 = 0;
			if (flag)
			{
				Action action = this.action_0;
				if (action == null)
				{
					return;
				}
				action();
			}
		}

		// Token: 0x0601055B RID: 66907 RVA: 0x00229BA4 File Offset: 0x00227DA4
		public void SetValue(string value)
		{
			this.method_0(value);
		}

		// Token: 0x0601055C RID: 66908 RVA: 0x006259C8 File Offset: 0x00623BC8
		public void method_0(string input)
		{
			string text = input;
			input = input.Replace(" ", "");
			if (string.IsNullOrEmpty(input))
			{
				this.ResetRequirementInformation();
				return;
			}
			int num;
			if (!int.TryParse(input, out num))
			{
				return;
			}
			if (num <= 0)
			{
				this.ResetRequirementInformation();
				return;
			}
			if (num == this.int_0)
			{
				return;
			}
			this.int_0 = Mathf.Clamp(num, 0, 100000000);
			string text2 = this.int_0.ToString("N0", RequirementView.numberFormatInfo_0);
			this._inputField.text = text2;
			if (text2.Length - text.Length > 0)
			{
				this._inputField.stringPosition++;
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400C94E RID: 51534
		public const int MAX_QUANTITY = 100000000;

		// Token: 0x0400C94F RID: 51535
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400C950 RID: 51536
		private static readonly NumberFormatInfo numberFormatInfo_0 = new NumberFormatInfo
		{
			NumberGroupSeparator = " "
		};

		// Token: 0x0400C951 RID: 51537
		[SerializeField]
		private Button _clearButton;

		// Token: 0x0400C952 RID: 51538
		[SerializeField]
		private ValidationInputField _inputField;

		// Token: 0x0400C953 RID: 51539
		[SerializeField]
		private ECurrencyType _currency;

		// Token: 0x0400C954 RID: 51540
		[CompilerGenerated]
		private EntityNodeClass entityNodeClass;

		// Token: 0x0400C955 RID: 51541
		private int int_0;
	}
}
