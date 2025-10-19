using System;
using Diz.Binding;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Prestige
{
	// Token: 0x02001FCC RID: 8140
	[UsedImplicitly]
	public class PrestigeLevelView : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x170029E2 RID: 10722
		// (get) Token: 0x0600FAEF RID: 64239 RVA: 0x002217FE File Offset: 0x0021F9FE
		public IBindableEvent OnClick
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x0600FAF0 RID: 64240 RVA: 0x005F9CCC File Offset: 0x005F7ECC
		public void Show(GClass2661 prestigeLevel, GInterface221 session)
		{
			this.UI.Dispose();
			this.gclass2661_0 = prestigeLevel;
			this.gclass2661_0.GetAndAssignIcon(session, this._icon, true, base.CancellationToken).HandleExceptions();
			this.UI.BindState<bool>(this.gclass1643_0, new Action<bool>(this.method_0));
			this.gclass1643_0.Value = false;
			base.ShowGameObject();
		}

		// Token: 0x0600FAF1 RID: 64241 RVA: 0x00221806 File Offset: 0x0021FA06
		public void SetCurrentLevel(GClass2661 prestigeLevel)
		{
			this.gclass1643_0.Value = (this.gclass2661_0 == prestigeLevel);
		}

		// Token: 0x0600FAF2 RID: 64242 RVA: 0x0022181C File Offset: 0x0021FA1C
		public void method_0(bool selected)
		{
		}

		// Token: 0x0600FAF3 RID: 64243 RVA: 0x0022181E File Offset: 0x0021FA1E
		public void OnPointerClick(PointerEventData eventData)
		{
			this.bindableEvent_0.Invoke();
		}

		// Token: 0x0400C0CE RID: 49358
		[SerializeField]
		private Image _icon;

		// Token: 0x0400C0CF RID: 49359
		private GClass2661 gclass2661_0;

		// Token: 0x0400C0D0 RID: 49360
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x0400C0D1 RID: 49361
		private readonly BindableStateClass<bool> gclass1643_0 = new BindableStateClass<bool>();
	}
}
