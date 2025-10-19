using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DD8 RID: 7640
	public class DelayTypeWindow : BaseMessageWindow
	{
		// Token: 0x17002821 RID: 10273
		// (get) Token: 0x0600EA32 RID: 59954 RVA: 0x00214761 File Offset: 0x00212961
		public override bool CloseOnAccept
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600EA33 RID: 59955 RVA: 0x005B8DBC File Offset: 0x005B6FBC
		public GClass3834 Show(string title, string message, GInterface221 imageLoader, string imageUrl = null, float time = 0f)
		{
			base.Show(title, message, false, time);
			if (!string.IsNullOrEmpty(imageUrl) && imageLoader != null)
			{
				this._traderImage.sprite = this._fallbackSprite;
				this._traderImage.gameObject.SetActive(true);
				this.method_3(imageLoader, imageUrl).HandleExceptions();
			}
			else
			{
				this._traderImage.gameObject.SetActive(false);
			}
			this._typeWriterComponent.StartTypingText(message);
			return base.WindowContext;
		}

		// Token: 0x0600EA34 RID: 59956 RVA: 0x005B8E3C File Offset: 0x005B703C
		public Task method_3(GInterface221 imageLoader, string imageUrl)
		{
			DelayTypeWindow.Struct1034 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.delayTypeWindow_0 = this;
			@struct.imageLoader = imageLoader;
			@struct.imageUrl = imageUrl;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<DelayTypeWindow.Struct1034>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EA35 RID: 59957 RVA: 0x00214764 File Offset: 0x00212964
		public override void Accept()
		{
			if (this._typeWriterComponent.IsTyping)
			{
				this._typeWriterComponent.CompleteTyping();
				return;
			}
			base.Accept();
		}

		// Token: 0x0600EA36 RID: 59958 RVA: 0x00214785 File Offset: 0x00212985
		public override void Close()
		{
			this._typeWriterComponent.CompleteTyping();
			base.Close();
		}

		// Token: 0x0400B1B5 RID: 45493
		[SerializeField]
		private Image _traderImage;

		// Token: 0x0400B1B6 RID: 45494
		[SerializeField]
		private Sprite _fallbackSprite;

		// Token: 0x0400B1B7 RID: 45495
		[SerializeField]
		private TypeWriterComponent _typeWriterComponent;
	}
}
