using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DB4 RID: 7604
	[UsedImplicitly]
	public class LocalizedText : UIElement
	{
		// Token: 0x17002801 RID: 10241
		// (get) Token: 0x0600E8E7 RID: 59623 RVA: 0x00213811 File Offset: 0x00211A11
		// (set) Token: 0x0600E8E8 RID: 59624 RVA: 0x00213819 File Offset: 0x00211A19
		public string FormattedText { get; set; }

		// Token: 0x17002802 RID: 10242
		// (get) Token: 0x0600E8E9 RID: 59625 RVA: 0x00213822 File Offset: 0x00211A22
		// (set) Token: 0x0600E8EA RID: 59626 RVA: 0x0021382A File Offset: 0x00211A2A
		public string LocalizationKey
		{
			get
			{
				return this.localizationKey;
			}
			set
			{
				this.localizationKey = value;
				this.method_1();
			}
		}

		// Token: 0x0600E8EB RID: 59627 RVA: 0x00213839 File Offset: 0x00211A39
		public void OnEnable()
		{
			this.method_0();
			if (this.action_0 != null)
			{
				return;
			}
			this.method_1();
			this.action_0 = LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_1));
		}

		// Token: 0x0600E8EC RID: 59628 RVA: 0x0021386C File Offset: 0x00211A6C
		public void OnDisable()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x0600E8ED RID: 59629 RVA: 0x005B46CC File Offset: 0x005B28CC
		public void method_0()
		{
			if (this._labels.Count > 0)
			{
				return;
			}
			TextMeshProUGUI component = base.gameObject.GetComponent<TextMeshProUGUI>();
			if (component == null)
			{
				Debug.LogError("TextMeshProUGUI Component is not found.");
				return;
			}
			if (!this._labels.Contains(component))
			{
				this._labels.Add(component);
			}
			if (string.IsNullOrEmpty(this.localizationKey))
			{
				this.localizationKey = component.text;
			}
			this.method_1();
		}

		// Token: 0x0600E8EE RID: 59630 RVA: 0x005B4744 File Offset: 0x005B2944
		public void method_1()
		{
			this.string_0 = this.localizationKey.Localized(this._stringCase);
			if (string.IsNullOrEmpty(this.string_0))
			{
				return;
			}
			if (this.object_0 != null)
			{
				this.SetFormatValues(this.object_0);
				return;
			}
			this.method_2(this.string_0);
		}

		// Token: 0x0600E8EF RID: 59631 RVA: 0x005B4798 File Offset: 0x005B2998
		public void method_2(string text)
		{
			this.FormattedText = text;
			foreach (TextMeshProUGUI textMeshProUGUI in this._labels)
			{
				if (!(textMeshProUGUI == null))
				{
					textMeshProUGUI.text = text;
					textMeshProUGUI.SetAllDirty();
				}
			}
		}

		// Token: 0x0600E8F0 RID: 59632 RVA: 0x00213886 File Offset: 0x00211A86
		public void SetFormatValues(params object[] values)
		{
			this.object_0 = values;
			if (!string.IsNullOrEmpty(this.string_0))
			{
				this.method_2(string.Format(this.string_0, values));
				return;
			}
			Debug.LogWarning("Empty _formatTemplate in LocalizedText", this);
		}

		// Token: 0x0600E8F1 RID: 59633 RVA: 0x002138BA File Offset: 0x00211ABA
		public void OnDestroy()
		{
			base.Dispose();
		}

		// Token: 0x0400B081 RID: 45185
		[SerializeField]
		private string localizationKey;

		// Token: 0x0400B082 RID: 45186
		[SerializeField]
		private List<TextMeshProUGUI> _labels = new List<TextMeshProUGUI>();

		// Token: 0x0400B083 RID: 45187
		[SerializeField]
		private EStringCase _stringCase;

		// Token: 0x0400B084 RID: 45188
		private string string_0;

		// Token: 0x0400B085 RID: 45189
		private object[] object_0;

		// Token: 0x0400B086 RID: 45190
		private Action action_0;

		// Token: 0x0400B087 RID: 45191
		[CompilerGenerated]
		private string string_1;
	}
}
