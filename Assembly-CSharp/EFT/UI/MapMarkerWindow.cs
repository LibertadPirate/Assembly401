using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E4E RID: 7758
	public class MapMarkerWindow : MonoBehaviour
	{
		// Token: 0x0600EECB RID: 61131 RVA: 0x005CC30C File Offset: 0x005CA50C
		public void Awake()
		{
			this._captionPanel.AddComponent<UIDragComponent>().Init(this._mainWindow, false);
			this._closeButton.onClick.AddListener(delegate()
			{
				this._cancelAction();
			});
			this._acceptButton.OnClick.AddListener(delegate()
			{
				this._acceptAction(this._selectedType, this._note.text);
			});
			MapMarkerWindow.ToggleData[] toggles = this._toggles;
			for (int i = 0; i < toggles.Length; i++)
			{
				MapMarkerWindow.ToggleData toggleData = toggles[i];
				MapMarkerWindow.ToggleData toggleDataSave = toggleData;
				toggleData.Toggle.onValueChanged.AddListener(delegate(bool value)
				{
					this.MarkerTypeChangedHandler(toggleDataSave.Type, value);
				});
			}
		}

		// Token: 0x0600EECC RID: 61132 RVA: 0x00218096 File Offset: 0x00216296
		public void Start()
		{
			this._note.onValueChanged.AddListener(new UnityAction<string>(this.TextChangedHandler));
		}

		// Token: 0x0600EECD RID: 61133 RVA: 0x002180B4 File Offset: 0x002162B4
		public void OnDestroy()
		{
			this._note.onValueChanged.RemoveListener(new UnityAction<string>(this.TextChangedHandler));
		}

		// Token: 0x0600EECE RID: 61134 RVA: 0x005CC3B4 File Offset: 0x005CA5B4
		public void Show(Vector2 position, Action<MapMarkerType, string> acceptAction, Action cancelAction)
		{
			base.gameObject.SetActive(true);
			this._acceptAction = acceptAction;
			this._cancelAction = cancelAction;
			this._note.text = string.Empty;
			this._note.characterLimit = 75;
			this._mainWindow.position = position;
			this._mainWindow.CorrectPositionResolution(default(MarginsStruct));
			this._note.ActivateInputField();
			this._note.Select();
			this.UpdateLettersCounter();
		}

		// Token: 0x0600EECF RID: 61135 RVA: 0x002180D2 File Offset: 0x002162D2
		public void FillWithData(MapMarker marker)
		{
			this._note.text = marker.Note;
			this.SelectToggle(marker.Type);
		}

		// Token: 0x0600EED0 RID: 61136 RVA: 0x002180F1 File Offset: 0x002162F1
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600EED1 RID: 61137 RVA: 0x002180FF File Offset: 0x002162FF
		public void MarkerTypeChangedHandler(MapMarkerType type, bool value)
		{
			if (value)
			{
				this._selectedType = type;
			}
		}

		// Token: 0x0600EED2 RID: 61138 RVA: 0x0021810B File Offset: 0x0021630B
		public void TextChangedHandler(string value)
		{
			this.UpdateLettersCounter();
		}

		// Token: 0x0600EED3 RID: 61139 RVA: 0x00218113 File Offset: 0x00216313
		public void UpdateLettersCounter()
		{
			this._lettersCounter.text = string.Format("{0}/{1}", this._note.text.Length, 75);
		}

		// Token: 0x0600EED4 RID: 61140 RVA: 0x005CC43C File Offset: 0x005CA63C
		public void SelectToggle(MapMarkerType type)
		{
			IEnumerable<MapMarkerWindow.ToggleData> toggles = this._toggles;
			Func<MapMarkerWindow.ToggleData, bool> func_0;
			Func<MapMarkerWindow.ToggleData, bool> predicate;
			if ((predicate = func_0) == null)
			{
				predicate = (func_0 = ((MapMarkerWindow.ToggleData toggleData) => toggleData.Type == type));
			}
			using (IEnumerator<MapMarkerWindow.ToggleData> enumerator = toggles.Where(predicate).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					enumerator.Current.Toggle.isOn = true;
				}
			}
		}

		// Token: 0x0400B594 RID: 46484
		[SerializeField]
		private RectTransform _mainWindow;

		// Token: 0x0400B595 RID: 46485
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400B596 RID: 46486
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400B597 RID: 46487
		[SerializeField]
		private DefaultUIButton _acceptButton;

		// Token: 0x0400B598 RID: 46488
		[SerializeField]
		private ValidationInputField _note;

		// Token: 0x0400B599 RID: 46489
		[SerializeField]
		private CustomTextMeshProUGUI _lettersCounter;

		// Token: 0x0400B59A RID: 46490
		[SerializeField]
		private MapMarkerWindow.ToggleData[] _toggles;

		// Token: 0x0400B59B RID: 46491
		private Action<MapMarkerType, string> _acceptAction;

		// Token: 0x0400B59C RID: 46492
		private Action _cancelAction;

		// Token: 0x0400B59D RID: 46493
		private MapMarkerType _selectedType = MapMarkerType.Other;

		// Token: 0x02003515 RID: 13589
		[Serializable]
		public class ToggleData
		{
			// Token: 0x040118DA RID: 71898
			public MapMarkerType Type;

			// Token: 0x040118DB RID: 71899
			public Toggle Toggle;
		}

		// Token: 0x02003516 RID: 13590
		[CompilerGenerated]
		public class Class2944
		{
			// Token: 0x06014D8E RID: 85390 RVA: 0x0025A569 File Offset: 0x00258769
			public void <Awake>b__2(bool value)
			{
				this.mapMarkerWindow_0.MarkerTypeChangedHandler(this.toggleDataSave.Type, value);
			}

			// Token: 0x040118DC RID: 71900
			public MapMarkerWindow.ToggleData toggleDataSave;

			// Token: 0x040118DD RID: 71901
			public MapMarkerWindow mapMarkerWindow_0;
		}

		// Token: 0x02003517 RID: 13591
		[CompilerGenerated]
		public class Class2945
		{
			// Token: 0x06014D90 RID: 85392 RVA: 0x0025A58A File Offset: 0x0025878A
			public bool <SelectToggle>b__0(MapMarkerWindow.ToggleData toggleData)
			{
				return toggleData.Type == this.type;
			}

			// Token: 0x040118DE RID: 71902
			public MapMarkerType type;

			// Token: 0x040118DF RID: 71903
			public Func<MapMarkerWindow.ToggleData, bool> func_0;
		}
	}
}
