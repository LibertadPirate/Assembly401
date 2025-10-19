using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F84 RID: 8068
	[UsedImplicitly]
	public class TraderDialogHistoryView : UIElement
	{
		// Token: 0x0600F8B2 RID: 63666 RVA: 0x005F126C File Offset: 0x005EF46C
		public void Show(GClass3667 history)
		{
			this.UI.Dispose();
			this.gclass3667_0 = history;
			this.gclass3667_0.OnLineAdded += this.method_1;
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			this.UI.AddDisposable(new Action(this.method_2));
			this.method_0();
			base.ShowGameObject();
		}

		// Token: 0x0600F8B3 RID: 63667 RVA: 0x005F12D8 File Offset: 0x005EF4D8
		public void method_0()
		{
			this.compositeDisposableClass.Dispose();
			this._scrollBar.value = 0f;
			foreach (GClass3667.GStruct430 line in this.gclass3667_0)
			{
				this.method_1(line);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(base.RectTransform);
		}

		// Token: 0x0600F8B4 RID: 63668 RVA: 0x005F134C File Offset: 0x005EF54C
		public void method_1(GClass3667.GStruct430 line)
		{
			TraderDialogHistoryView.Class3175 @class = new TraderDialogHistoryView.Class3175();
			@class.bubble = null;
			@class.pool = ((line.DialogSide == EDialogSide.Npc) ? this.queue_0 : this.queue_1);
			try
			{
				if (@class.pool.Count > 0)
				{
					@class.bubble = @class.pool.Dequeue();
					@class.bubble.transform.SetAsLastSibling();
				}
				else
				{
					TraderDialogBubble original = (line.DialogSide == EDialogSide.Npc) ? this._traderBubbleTemplate : this._playerBubbleTemplate;
					@class.bubble = UnityEngine.Object.Instantiate<TraderDialogBubble>(original, this._container, false);
				}
			}
			finally
			{
				if (@class.bubble == null)
				{
					throw new Exception("Unable to instantiate a Bubble.");
				}
				@class.bubble.Show(line);
				this.compositeDisposableClass.AddDisposable(new Action(@class.method_0));
			}
		}

		// Token: 0x0600F8B6 RID: 63670 RVA: 0x0021FDD7 File Offset: 0x0021DFD7
		[CompilerGenerated]
		public void method_2()
		{
			this.gclass3667_0.OnLineAdded -= this.method_1;
		}

		// Token: 0x0400BE8A RID: 48778
		[SerializeField]
		private TraderDialogBubble _traderBubbleTemplate;

		// Token: 0x0400BE8B RID: 48779
		[SerializeField]
		private TraderDialogBubble _playerBubbleTemplate;

		// Token: 0x0400BE8C RID: 48780
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400BE8D RID: 48781
		[SerializeField]
		private Scrollbar _scrollBar;

		// Token: 0x0400BE8E RID: 48782
		private GClass3667 gclass3667_0;

		// Token: 0x0400BE8F RID: 48783
		private readonly Queue<TraderDialogBubble> queue_0 = new Queue<TraderDialogBubble>();

		// Token: 0x0400BE90 RID: 48784
		private readonly Queue<TraderDialogBubble> queue_1 = new Queue<TraderDialogBubble>();

		// Token: 0x0400BE91 RID: 48785
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x02003684 RID: 13956
		[CompilerGenerated]
		public class Class3175
		{
			// Token: 0x06015190 RID: 86416 RVA: 0x0025D3A9 File Offset: 0x0025B5A9
			public void method_0()
			{
				this.bubble.Close();
				this.pool.Enqueue(this.bubble);
			}

			// Token: 0x04011DAA RID: 73130
			public TraderDialogBubble bubble;

			// Token: 0x04011DAB RID: 73131
			public Queue<TraderDialogBubble> pool;
		}
	}
}
