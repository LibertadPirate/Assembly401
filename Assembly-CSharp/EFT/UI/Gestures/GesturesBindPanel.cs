using System;
using System.Collections.Generic;
using EFT.InputSystem;
using UnityEngine;

namespace EFT.UI.Gestures
{
	// Token: 0x0200206B RID: 8299
	public class GesturesBindPanel : UIElement
	{
		// Token: 0x17002AAA RID: 10922
		// (get) Token: 0x06010236 RID: 66102 RVA: 0x0022776E File Offset: 0x0022596E
		public IReadOnlyList<GesturesBindItem> Items
		{
			get
			{
				return this.list_0;
			}
		}

		// Token: 0x06010237 RID: 66103 RVA: 0x00227776 File Offset: 0x00225976
		public void Awake()
		{
			this._leftTemplate.gameObject.SetActive(false);
			this._rightTemplate.gameObject.SetActive(false);
		}

		// Token: 0x06010238 RID: 66104 RVA: 0x00615BE4 File Offset: 0x00613DE4
		public void Show(GClass3937 binds, ColorMap colorMap, HashSet<EPhraseTrigger> availablePhrases)
		{
			base.ShowGameObject();
			if (this.list_0.Count > 0)
			{
				foreach (GesturesBindItem gesturesBindItem in this.list_0)
				{
					int index;
					binds.TryGetValue(gesturesBindItem.Command, out index);
					gesturesBindItem.Show(index, GClass3937.GetCommandName(index));
				}
				return;
			}
			for (ECommand ecommand = ECommand.F1; ecommand <= ECommand.F12; ecommand++)
			{
				bool flag = ecommand % ECommand.EndShooting == ECommand.None;
				GesturesBindItem original = flag ? this._rightTemplate : this._leftTemplate;
				RectTransform parent = flag ? this._rightContainer : this._leftContainer;
				GesturesBindItem gesturesBindItem2 = UnityEngine.Object.Instantiate<GesturesBindItem>(original, parent);
				int index2;
				binds.TryGetValue(ecommand, out index2);
				gesturesBindItem2.Init(colorMap, ecommand, availablePhrases, this._gesturesQuickPanel);
				gesturesBindItem2.Show(index2, GClass3937.GetCommandName(index2));
				gesturesBindItem2.OnPointerClicked.Subscribe(new Action<GestureBaseItem.GStruct449>(this.method_0));
				this.list_0.Add(gesturesBindItem2);
			}
		}

		// Token: 0x06010239 RID: 66105 RVA: 0x0022779A File Offset: 0x0022599A
		public override void Close()
		{
			this.method_1();
			base.Close();
		}

		// Token: 0x0601023A RID: 66106 RVA: 0x002277A8 File Offset: 0x002259A8
		public void method_0(GestureBaseItem.GStruct449 click)
		{
			this.OnItemSelected.Invoke(click.ItemIndex);
		}

		// Token: 0x0601023B RID: 66107 RVA: 0x00615CFC File Offset: 0x00613EFC
		public void method_1()
		{
			foreach (GesturesBindItem gesturesBindItem in this.list_0)
			{
				gesturesBindItem.Close();
			}
		}

		// Token: 0x0400C65F RID: 50783
		[SerializeField]
		private GesturesQuickPanel _gesturesQuickPanel;

		// Token: 0x0400C660 RID: 50784
		[SerializeField]
		private GesturesBindItem _leftTemplate;

		// Token: 0x0400C661 RID: 50785
		[SerializeField]
		private GesturesBindItem _rightTemplate;

		// Token: 0x0400C662 RID: 50786
		[SerializeField]
		private RectTransform _leftContainer;

		// Token: 0x0400C663 RID: 50787
		[SerializeField]
		private RectTransform _rightContainer;

		// Token: 0x0400C664 RID: 50788
		[NonSerialized]
		public readonly OnEventClass<int> OnItemSelected = new OnEventClass<int>();

		// Token: 0x0400C665 RID: 50789
		private readonly List<GesturesBindItem> list_0 = new List<GesturesBindItem>();
	}
}
