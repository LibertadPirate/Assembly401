using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E69 RID: 7785
	public class OperationQueueIndicator : UIElement
	{
		// Token: 0x0600F014 RID: 61460 RVA: 0x005D1FA0 File Offset: 0x005D01A0
		public void Show(ISession session)
		{
			OperationQueueIndicator.Class2980 @class = new OperationQueueIndicator.Class2980();
			@class.operationQueueIndicator_0 = this;
			@class.session = session;
			base.ShowGameObject();
			this.UI.BindEvent(@class.session.QueueStatusChanged, new Action(@class.method_0));
		}

		// Token: 0x0600F015 RID: 61461 RVA: 0x00219084 File Offset: 0x00217284
		public void OnDestroy()
		{
			this.Close();
		}

		// Token: 0x0400B6EA RID: 46826
		[SerializeField]
		private GameObject _loader;

		// Token: 0x02003546 RID: 13638
		[CompilerGenerated]
		public class Class2980
		{
			// Token: 0x06014E34 RID: 85556 RVA: 0x0025AD33 File Offset: 0x00258F33
			public void method_0()
			{
				this.operationQueueIndicator_0._loader.SetActive(this.session.IsFlushing || this.session.QueueStatus == EOperationQueueStatus.AwaitingResponse);
			}

			// Token: 0x0401195E RID: 72030
			public OperationQueueIndicator operationQueueIndicator_0;

			// Token: 0x0401195F RID: 72031
			public ISession session;
		}
	}
}
