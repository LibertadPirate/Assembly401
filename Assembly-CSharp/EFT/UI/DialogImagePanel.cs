using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D60 RID: 7520
	public class DialogImagePanel : UIElement
	{
		// Token: 0x0600E658 RID: 58968 RVA: 0x005AC17C File Offset: 0x005AA37C
		public void Show(GInterface221 loader, GClass3669 controller)
		{
			DialogImagePanel.Class2747 @class = new DialogImagePanel.Class2747();
			@class.controller = controller;
			@class.dialogImagePanel_0 = this;
			this.ginterface221_0 = loader;
			@class.controller.OnSpriteChanged += this.method_0;
			this.UI.AddDisposable(new Action(@class.method_0));
			base.ShowGameObject();
		}

		// Token: 0x0600E659 RID: 58969 RVA: 0x002114A0 File Offset: 0x0020F6A0
		public void method_0(string imagePath)
		{
			if (imagePath.IsNullOrEmpty())
			{
				Debug.LogError("Image path is null or empty");
				return;
			}
			this.ginterface221_0.LoadAndAssignSprite(imagePath, this._image, false, this.UI.CancellationToken).HandleExceptions();
		}

		// Token: 0x0400AE55 RID: 44629
		[SerializeField]
		private Image _image;

		// Token: 0x0400AE56 RID: 44630
		private GInterface221 ginterface221_0;

		// Token: 0x020033B9 RID: 13241
		[CompilerGenerated]
		public class Class2747
		{
			// Token: 0x06014935 RID: 84277 RVA: 0x0025764C File Offset: 0x0025584C
			public void method_0()
			{
				this.controller.OnSpriteChanged -= this.dialogImagePanel_0.method_0;
			}

			// Token: 0x040113E2 RID: 70626
			public GClass3669 controller;

			// Token: 0x040113E3 RID: 70627
			public DialogImagePanel dialogImagePanel_0;
		}
	}
}
