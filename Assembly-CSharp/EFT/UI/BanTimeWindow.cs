using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001D7E RID: 7550
	public class BanTimeWindow : DialogWindow<GClass3834>
	{
		// Token: 0x0600E74B RID: 59211 RVA: 0x002120DC File Offset: 0x002102DC
		public override void Awake()
		{
			base.Awake();
			base.AcceptButton.OnClick.RemoveAllListeners();
			base.AcceptButton.OnClick.AddListener(new UnityAction(this.method_2));
		}

		// Token: 0x0600E74C RID: 59212 RVA: 0x005AFC18 File Offset: 0x005ADE18
		public GClass3834 Show(string[] notches, Action<int> acceptAction)
		{
			GClass3834 result = base.Show("Confirmation".Localized(null), true);
			this.action_0 = acceptAction;
			this._selectSlider.Show(notches);
			this._selectSlider.UpdateValue(0, true, null, null);
			this.UI.AddDisposable<SelectSlider>(this._selectSlider);
			return result;
		}

		// Token: 0x0600E74E RID: 59214 RVA: 0x00212118 File Offset: 0x00210318
		[CompilerGenerated]
		public void method_2()
		{
			this.action_0(this._selectSlider.CurrentValue());
			this.Close();
		}

		// Token: 0x0400AF1C RID: 44828
		[SerializeField]
		private SelectSlider _selectSlider;

		// Token: 0x0400AF1D RID: 44829
		private Action<int> action_0;
	}
}
