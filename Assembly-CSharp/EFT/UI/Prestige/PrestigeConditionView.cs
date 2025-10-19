using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Prestige
{
	// Token: 0x02001FCB RID: 8139
	[UsedImplicitly]
	public class PrestigeConditionView : UIElement
	{
		// Token: 0x0600FAEC RID: 64236 RVA: 0x005F9B1C File Offset: 0x005F7D1C
		public void Show(GClass3994 prestige, IEnumerable<Condition> conditions)
		{
			this.UI.Dispose();
			Condition condition = null;
			foreach (Condition condition2 in conditions)
			{
				PrestigeConditionView.Class3255 @class = new PrestigeConditionView.Class3255();
				@class.prestigeConditionView_0 = this;
				if (condition == null)
				{
					condition = condition2;
				}
				if (!this.queue_0.TryDequeue(out @class.counterView))
				{
					@class.counterView = UnityEngine.Object.Instantiate<PrestigeConditionCounterView>(this._counterTemplate, this._counterContainer, false);
				}
				this.list_0.Add(@class.counterView);
				this.UI.AddDisposable(new Action(@class.method_0));
				@class.counterView.Show(prestige, prestige.ProgressCheckers[condition2], this._colorReady, this._colorNotReady);
				this.UI.SubscribeEvent(@class.counterView.OnCounterChanged, new Action(this.method_0));
			}
			string text;
			string text2;
			string text3;
			GClass3811.GetConditionLocalization(condition, out text, out text2, out text3);
			this._conditionName.text = text;
			this.method_0();
			base.ShowGameObject();
		}

		// Token: 0x0600FAED RID: 64237 RVA: 0x005F9C48 File Offset: 0x005F7E48
		public void method_0()
		{
			bool flag = true;
			using (List<PrestigeConditionCounterView>.Enumerator enumerator = this.list_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Complete)
					{
						flag = false;
						break;
					}
				}
			}
			Color color = flag ? this._colorReady : this._colorNotReady;
			this._conditionName.color = color;
			this._background.color = color;
		}

		// Token: 0x0400C0C6 RID: 49350
		[SerializeField]
		private PrestigeConditionCounterView _counterTemplate;

		// Token: 0x0400C0C7 RID: 49351
		[SerializeField]
		private Transform _counterContainer;

		// Token: 0x0400C0C8 RID: 49352
		[SerializeField]
		private TMP_Text _conditionName;

		// Token: 0x0400C0C9 RID: 49353
		[SerializeField]
		private Image _background;

		// Token: 0x0400C0CA RID: 49354
		[SerializeField]
		private Color _colorReady;

		// Token: 0x0400C0CB RID: 49355
		[SerializeField]
		private Color _colorNotReady;

		// Token: 0x0400C0CC RID: 49356
		private readonly List<PrestigeConditionCounterView> list_0 = new List<PrestigeConditionCounterView>();

		// Token: 0x0400C0CD RID: 49357
		private readonly Queue<PrestigeConditionCounterView> queue_0 = new Queue<PrestigeConditionCounterView>();

		// Token: 0x020036F1 RID: 14065
		[CompilerGenerated]
		public class Class3255
		{
			// Token: 0x06015352 RID: 86866 RVA: 0x0025E659 File Offset: 0x0025C859
			public void method_0()
			{
				this.counterView.Close();
				this.prestigeConditionView_0.list_0.Remove(this.counterView);
				this.prestigeConditionView_0.queue_0.Enqueue(this.counterView);
			}

			// Token: 0x04011EFD RID: 73469
			public PrestigeConditionCounterView counterView;

			// Token: 0x04011EFE RID: 73470
			public PrestigeConditionView prestigeConditionView_0;
		}
	}
}
