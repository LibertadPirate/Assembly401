using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F4D RID: 8013
	public class UIEventSystem : MonoBehaviour
	{
		// Token: 0x17002974 RID: 10612
		// (get) Token: 0x0600F734 RID: 63284 RVA: 0x0021EAF9 File Offset: 0x0021CCF9
		public static UIEventSystem Instance
		{
			get
			{
				if (UIEventSystem.uieventSystem_0 != null)
				{
					return UIEventSystem.uieventSystem_0;
				}
				GameObject gameObject = new GameObject("EventSystem");
				gameObject.AddComponent<EventSystem>();
				gameObject.AddComponent<StandaloneInputModule>();
				UIEventSystem.uieventSystem_0 = gameObject.AddComponent<UIEventSystem>();
				return UIEventSystem.uieventSystem_0;
			}
		}

		// Token: 0x17002975 RID: 10613
		// (get) Token: 0x0600F735 RID: 63285 RVA: 0x005ECA20 File Offset: 0x005EAC20
		public EventSystem EventSystem_0
		{
			get
			{
				if (!this.eventSystem_0)
				{
					return this.eventSystem_0 = UIEventSystem.Instance.GetComponent<EventSystem>();
				}
				return this.eventSystem_0;
			}
		}

		// Token: 0x17002976 RID: 10614
		// (get) Token: 0x0600F736 RID: 63286 RVA: 0x005ECA54 File Offset: 0x005EAC54
		public StandaloneInputModule StandaloneInputModule_0
		{
			get
			{
				if (!this.standaloneInputModule_0)
				{
					return this.standaloneInputModule_0 = UIEventSystem.Instance.GetComponent<StandaloneInputModule>();
				}
				return this.standaloneInputModule_0;
			}
		}

		// Token: 0x0600F737 RID: 63287 RVA: 0x0021EB35 File Offset: 0x0021CD35
		public void Awake()
		{
			UIEventSystem.uieventSystem_0 = this;
			UIEventSystem.uieventSystem_0.Enable();
		}

		// Token: 0x0600F738 RID: 63288 RVA: 0x0021EB47 File Offset: 0x0021CD47
		public void SetTemporaryStatus(bool isActive)
		{
			if (this.bool_0 == isActive)
			{
				return;
			}
			this.bool_0 = isActive;
			this.method_0();
		}

		// Token: 0x0600F739 RID: 63289 RVA: 0x0021EB60 File Offset: 0x0021CD60
		public void Enable()
		{
			if (this.bool_1)
			{
				return;
			}
			this.bool_1 = true;
			this.method_0();
		}

		// Token: 0x0600F73A RID: 63290 RVA: 0x0021EB78 File Offset: 0x0021CD78
		public void Disable()
		{
			if (!this.bool_1)
			{
				return;
			}
			this.bool_1 = false;
			this.method_0();
		}

		// Token: 0x0600F73B RID: 63291 RVA: 0x005ECA88 File Offset: 0x005EAC88
		public void method_0()
		{
			bool enabled = this.bool_1 || this.bool_0;
			this.EventSystem_0.enabled = enabled;
			this.StandaloneInputModule_0.enabled = enabled;
		}

		// Token: 0x0400BD59 RID: 48473
		private static UIEventSystem uieventSystem_0;

		// Token: 0x0400BD5A RID: 48474
		private EventSystem eventSystem_0;

		// Token: 0x0400BD5B RID: 48475
		private StandaloneInputModule standaloneInputModule_0;

		// Token: 0x0400BD5C RID: 48476
		private bool bool_0;

		// Token: 0x0400BD5D RID: 48477
		private bool bool_1;
	}
}
