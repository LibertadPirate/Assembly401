using System;
using EFT.InputSystem;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E2E RID: 7726
	public class EditTagWindow : Window<GClass3830>, IOnItemRemoved, GInterface179
	{
		// Token: 0x0600ED03 RID: 60675 RVA: 0x00216AE8 File Offset: 0x00214CE8
		public static Color GetColor(int colorIndex)
		{
			if (colorIndex >= EditTagWindow.color_0.Length)
			{
				colorIndex = 0;
			}
			return EditTagWindow.color_0[colorIndex];
		}

		// Token: 0x0600ED04 RID: 60676 RVA: 0x005C32E0 File Offset: 0x005C14E0
		public GClass3830 Show(TagComponent tagComponent)
		{
			base.Show();
			this.tagComponent_0 = tagComponent;
			this.iitemOwner_0 = this.tagComponent_0.Item.Parent.GetOwner();
			this.iitemOwner_0.RegisterView(this);
			this._tagInput.onValueChanged.AddListener(new UnityAction<string>(this.method_2));
			this._saveButtonSpawner.OnClick.AddListener(new UnityAction(this.method_4));
			this._tagInput.text = tagComponent.Name;
			this._containerTagLabel.text = "container tag".Localized(null);
			this.method_2(this._tagInput.text);
			this._colorsPanel.Show(EditTagWindow.color_0, tagComponent.Color, new Action<ColorView, int>(this.method_3));
			return base.WindowContext;
		}

		// Token: 0x0600ED05 RID: 60677 RVA: 0x00216B04 File Offset: 0x00214D04
		public void OnItemRemoved(GEventArgs3 obj)
		{
			this.Close();
		}

		// Token: 0x0600ED06 RID: 60678 RVA: 0x00216B0C File Offset: 0x00214D0C
		public void method_2(string newText)
		{
			this._simbolsCounter.text = string.Format("{0}/{1}", newText.Length, this._tagInput.characterLimit);
		}

		// Token: 0x0600ED07 RID: 60679 RVA: 0x00216B3E File Offset: 0x00214D3E
		public void method_3(ColorView cell, int colorIndex)
		{
			if (colorIndex == this.int_0)
			{
				return;
			}
			if (this.colorView_0 != null)
			{
				this.colorView_0.SelectionChanged(false);
			}
			this.colorView_0 = cell;
			this.colorView_0.SelectionChanged(true);
			this.int_0 = colorIndex;
		}

		// Token: 0x0600ED08 RID: 60680 RVA: 0x005C33BC File Offset: 0x005C15BC
		public void method_4()
		{
			if (string.IsNullOrEmpty(this._tagInput.text))
			{
				this.int_0 = 0;
			}
			if (!string.Equals(this._tagInput.text, this.tagComponent_0.Name) || !object.Equals(this.int_0, this.tagComponent_0.Color))
			{
				base.WindowContext.Save(this._tagInput.text, this.int_0);
			}
			this.Close();
		}

		// Token: 0x0600ED09 RID: 60681 RVA: 0x005C3444 File Offset: 0x005C1644
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if ((command.IsCommand(ECommand.TogglePinMode) || command.IsCommand(ECommand.ToggleLockMode) || command.IsCommand(ECommand.ExitPinLockMode)) && this._tagInput.isFocused)
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			return base.TranslateCommand(command);
		}

		// Token: 0x0600ED0A RID: 60682 RVA: 0x00216B7E File Offset: 0x00214D7E
		public override void Close()
		{
			this.iitemOwner_0.UnregisterView(this);
			this._saveButtonSpawner.OnClick.RemoveAllListeners();
			this._tagInput.onValueChanged.RemoveAllListeners();
			this.tagComponent_0 = null;
			base.Close();
		}

		// Token: 0x0400B3F3 RID: 46067
		private static readonly Color[] color_0 = new Color[]
		{
			new Color(0.4f, 0f, 0.019607844f),
			new Color(0.4f, 0.22745098f, 0.03529412f),
			new Color(0.28235295f, 0.4f, 0.05882353f),
			new Color(0.011764706f, 0.4f, 0.32941177f),
			new Color(0.16862746f, 0f, 0.39215687f),
			new Color(0.4f, 0f, 0.22745098f),
			new Color(0.4f, 0.4f, 0.4f)
		};

		// Token: 0x0400B3F4 RID: 46068
		private const string string_0 = "{0}/{1}";

		// Token: 0x0400B3F5 RID: 46069
		private const string string_1 = "container tag";

		// Token: 0x0400B3F6 RID: 46070
		[SerializeField]
		private ValidationInputField _tagInput;

		// Token: 0x0400B3F7 RID: 46071
		[SerializeField]
		private TextMeshProUGUI _simbolsCounter;

		// Token: 0x0400B3F8 RID: 46072
		[SerializeField]
		private DefaultUIButton _saveButtonSpawner;

		// Token: 0x0400B3F9 RID: 46073
		[SerializeField]
		private TextMeshProUGUI _containerTagLabel;

		// Token: 0x0400B3FA RID: 46074
		[SerializeField]
		private TagColorsPanel _colorsPanel;

		// Token: 0x0400B3FB RID: 46075
		private TagComponent tagComponent_0;

		// Token: 0x0400B3FC RID: 46076
		private IItemOwner iitemOwner_0;

		// Token: 0x0400B3FD RID: 46077
		private ColorView colorView_0;

		// Token: 0x0400B3FE RID: 46078
		private int int_0 = -1;
	}
}
