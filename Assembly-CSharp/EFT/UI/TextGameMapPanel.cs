using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D65 RID: 7525
	public class TextGameMapPanel : UIInputNode
	{
		// Token: 0x0600E66C RID: 58988 RVA: 0x005AC518 File Offset: 0x005AA718
		public void Show(GInterface461 saveStateStorage)
		{
			this.ShowGameObject(false);
			this._locationTemplate.gameObject.SetActive(false);
			this.gclass835_0 = new GClass835<TextGameLocationMarker>(5, new Func<TextGameLocationMarker>(this.method_1), new Action<TextGameLocationMarker>(TextGameMapPanel.Class2748.class2748_0.method_0), null);
			this.mappedStatVariable_0 = GClass3743.MockLocationData;
			this.dictionary_0 = GClass3743.Locations;
			this.ginterface461_0 = saveStateStorage;
			this.method_0();
			this.UI.SubscribeEvent(this._closeButton.onClick, new UnityAction(this.Close));
		}

		// Token: 0x0600E66D RID: 58989 RVA: 0x005AC5BC File Offset: 0x005AA7BC
		public void method_0()
		{
			int variableValue = this.ginterface461_0.GetVariableValue(this.mappedStatVariable_0.Id);
			if (variableValue == 0)
			{
				Debug.LogError("Current location is not set");
				this.Close();
				return;
			}
			EMapType mapType = this.dictionary_0[variableValue].MapType;
			Sprite sprite = this._mapTemplates[this.dictionary_0[variableValue].MapType];
			this._mapImage.sprite = sprite;
			foreach (KeyValuePair<int, GClass3742> keyValuePair in this.dictionary_0)
			{
				if (mapType == keyValuePair.Value.MapType)
				{
					TextGameLocationMarker textGameLocationMarker = this.gclass835_0.Withdraw();
					textGameLocationMarker.transform.localPosition = new Vector3(keyValuePair.Value.LabelPosition.X, keyValuePair.Value.LabelPosition.Y, 0f);
					textGameLocationMarker.transform.localScale = new Vector3(keyValuePair.Value.Scale, keyValuePair.Value.Scale, 1f);
					textGameLocationMarker.Show(keyValuePair.Value.Name);
					this.list_1.Add(textGameLocationMarker);
					if (keyValuePair.Key == variableValue)
					{
						this._playerPawn.transform.localPosition = new Vector3(keyValuePair.Value.PlayerPosition.X, keyValuePair.Value.PlayerPosition.Y, 0f);
					}
				}
			}
		}

		// Token: 0x0600E66E RID: 58990 RVA: 0x00211638 File Offset: 0x0020F838
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				this.Close();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600E66F RID: 58991 RVA: 0x00211652 File Offset: 0x0020F852
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600E670 RID: 58992 RVA: 0x00211654 File Offset: 0x0020F854
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600E671 RID: 58993 RVA: 0x005AC770 File Offset: 0x005AA970
		public override void Close()
		{
			foreach (TextGameLocationMarker textGameLocationMarker in this.list_1)
			{
				if (!(textGameLocationMarker == null))
				{
					textGameLocationMarker.Close();
					this.gclass835_0.Return(textGameLocationMarker);
				}
			}
			this.list_1.Clear();
			base.Close();
		}

		// Token: 0x0600E673 RID: 58995 RVA: 0x00211675 File Offset: 0x0020F875
		[CompilerGenerated]
		public TextGameLocationMarker method_1()
		{
			return UnityEngine.Object.Instantiate<TextGameLocationMarker>(this._locationTemplate, this._locationsContainer);
		}

		// Token: 0x0400AE6D RID: 44653
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400AE6E RID: 44654
		[SerializeField]
		private Image _mapImage;

		// Token: 0x0400AE6F RID: 44655
		[SerializeField]
		private RectTransform _locationsContainer;

		// Token: 0x0400AE70 RID: 44656
		[SerializeField]
		private TextGameLocationMarker _locationTemplate;

		// Token: 0x0400AE71 RID: 44657
		[SerializeField]
		private GameObject _playerPawn;

		// Token: 0x0400AE72 RID: 44658
		[SerializeField]
		private Dictionary<EMapType, Sprite> _mapTemplates;

		// Token: 0x0400AE73 RID: 44659
		private GInterface461 ginterface461_0;

		// Token: 0x0400AE74 RID: 44660
		private MappedStatVariable mappedStatVariable_0;

		// Token: 0x0400AE75 RID: 44661
		private readonly List<TextGameLocationMarker> list_1 = new List<TextGameLocationMarker>();

		// Token: 0x0400AE76 RID: 44662
		private GClass835<TextGameLocationMarker> gclass835_0;

		// Token: 0x0400AE77 RID: 44663
		private Dictionary<int, GClass3742> dictionary_0 = new Dictionary<int, GClass3742>();

		// Token: 0x020033BB RID: 13243
		[CompilerGenerated]
		[Serializable]
		public class Class2748
		{
			// Token: 0x0601493D RID: 84285 RVA: 0x002576B8 File Offset: 0x002558B8
			public void method_0(TextGameLocationMarker marker)
			{
				marker.Close();
			}

			// Token: 0x040113E8 RID: 70632
			public static readonly TextGameMapPanel.Class2748 class2748_0 = new TextGameMapPanel.Class2748();

			// Token: 0x040113E9 RID: 70633
			public static Action<TextGameLocationMarker> action_0;
		}
	}
}
