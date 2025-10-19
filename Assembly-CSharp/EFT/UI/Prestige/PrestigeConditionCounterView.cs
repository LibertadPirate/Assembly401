using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Quests;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Prestige
{
	// Token: 0x02001FCA RID: 8138
	[UsedImplicitly]
	public class PrestigeConditionCounterView : UIElement
	{
		// Token: 0x170029E0 RID: 10720
		// (get) Token: 0x0600FAE6 RID: 64230 RVA: 0x002217A9 File Offset: 0x0021F9A9
		public IBindableEvent OnCounterChanged
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x170029E1 RID: 10721
		// (get) Token: 0x0600FAE7 RID: 64231 RVA: 0x002217B1 File Offset: 0x0021F9B1
		// (set) Token: 0x0600FAE8 RID: 64232 RVA: 0x002217B9 File Offset: 0x0021F9B9
		public bool Complete { get; set; }

		// Token: 0x0600FAE9 RID: 64233 RVA: 0x005F992C File Offset: 0x005F7B2C
		public void Show(GClass3994 prestige, ConditionProgressChecker progress, Color colorReady, Color colorNotReady)
		{
			PrestigeConditionCounterView.Class3254 @class = new PrestigeConditionCounterView.Class3254();
			@class.progress = progress;
			@class.prestigeConditionCounterView_0 = this;
			this.UI.Dispose();
			this.gclass3994_0 = prestige;
			this.color_0 = colorReady;
			this.color_1 = colorNotReady;
			string text;
			string text2;
			string text3;
			GClass3811.GetConditionLocalization(@class.progress.Condition, out text, out text2, out text3);
			this._counterName.text = text2;
			bool active = !string.IsNullOrEmpty(text3);
			foreach (Graphic graphic in this._valueObjects)
			{
				graphic.gameObject.SetActive(active);
			}
			this._targetValue.text = text3;
			@class.progress.OnConditionChanged += this.method_0;
			this.UI.AddDisposable(new Action(@class.method_0));
			this.method_0(@class.progress);
			base.ShowGameObject();
		}

		// Token: 0x0600FAEA RID: 64234 RVA: 0x005F9A34 File Offset: 0x005F7C34
		public void method_0(ConditionProgressChecker progress)
		{
			this.Complete = (this.gclass3994_0.QuestStatus == EQuestStatus.Success || this.gclass3994_0.IsConditionDone(progress.Condition));
			this._currentValue.text = (this.Complete ? progress.Condition.value.ToString("0.##") : progress.CurrentValue.ToString("0.##"));
			Color color = this.Complete ? this.color_0 : this.color_1;
			this._counterName.color = color;
			foreach (Graphic graphic in this._valueObjects)
			{
				graphic.color = color;
			}
			this.bindableEvent_0.Invoke();
		}

		// Token: 0x0400C0BD RID: 49341
		[SerializeField]
		private TMP_Text _counterName;

		// Token: 0x0400C0BE RID: 49342
		[SerializeField]
		private TMP_Text _targetValue;

		// Token: 0x0400C0BF RID: 49343
		[SerializeField]
		private TMP_Text _currentValue;

		// Token: 0x0400C0C0 RID: 49344
		[SerializeField]
		private List<Graphic> _valueObjects = new List<Graphic>();

		// Token: 0x0400C0C1 RID: 49345
		private GClass3994 gclass3994_0;

		// Token: 0x0400C0C2 RID: 49346
		private Color color_0;

		// Token: 0x0400C0C3 RID: 49347
		private Color color_1;

		// Token: 0x0400C0C4 RID: 49348
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x0400C0C5 RID: 49349
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x020036F0 RID: 14064
		[CompilerGenerated]
		public class Class3254
		{
			// Token: 0x06015350 RID: 86864 RVA: 0x0025E633 File Offset: 0x0025C833
			public void method_0()
			{
				this.progress.OnConditionChanged -= this.prestigeConditionCounterView_0.method_0;
			}

			// Token: 0x04011EFB RID: 73467
			public ConditionProgressChecker progress;

			// Token: 0x04011EFC RID: 73468
			public PrestigeConditionCounterView prestigeConditionCounterView_0;
		}
	}
}
