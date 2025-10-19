using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DB2 RID: 7602
	public class InteractionButton : UIElement
	{
		// Token: 0x0600E8DF RID: 59615 RVA: 0x005B44D4 File Offset: 0x005B26D4
		public void Show(ActionsReturnClass interaction, ActionsTypesClass action)
		{
			InteractionButton.Class2789 @class = new InteractionButton.Class2789();
			@class.interaction = interaction;
			@class.action = action;
			@class.interactionButton_0 = this;
			base.ShowGameObject();
			this._text.text = @class.action.Name.Localized(null).ToUpper();
			this.UI.BindEvent(@class.interaction.CurrentActionChanged, new Action(@class.method_0));
		}

		// Token: 0x0400B078 RID: 45176
		[SerializeField]
		private CustomTextMeshProUGUI _text;

		// Token: 0x0400B079 RID: 45177
		[SerializeField]
		private Image _image;

		// Token: 0x0400B07A RID: 45178
		private static readonly Color color_0 = new Color(0.514f, 0.514f, 0.514f, 1f);

		// Token: 0x0400B07B RID: 45179
		private static readonly Color color_1 = new Color(0.25f, 0.25f, 0.25f, 1f);

		// Token: 0x0400B07C RID: 45180
		private static readonly Color color_2 = new Color(0f, 0f, 0f, 1f);

		// Token: 0x020033FE RID: 13310
		[CompilerGenerated]
		public class Class2789
		{
			// Token: 0x06014A45 RID: 84549 RVA: 0x006F59A4 File Offset: 0x006F3BA4
			public void method_0()
			{
				bool flag = this.interaction.SelectedAction == this.action;
				this.interactionButton_0._image.color = (flag ? InteractionButton.color_0 : InteractionButton.color_2);
				this.interactionButton_0._text.color = (flag ? InteractionButton.color_2 : (this.action.Disabled ? InteractionButton.color_1 : InteractionButton.color_0));
			}

			// Token: 0x040114DA RID: 70874
			public ActionsReturnClass interaction;

			// Token: 0x040114DB RID: 70875
			public ActionsTypesClass action;

			// Token: 0x040114DC RID: 70876
			public InteractionButton interactionButton_0;
		}
	}
}
