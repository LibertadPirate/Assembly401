using System;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EBC RID: 7868
	public class PocketMapMarker : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x0600F273 RID: 62067 RVA: 0x0021AEF1 File Offset: 0x002190F1
		public void Start()
		{
			this._shadow.gameObject.SetActive(false);
			this.ShowNote(false);
		}

		// Token: 0x0600F274 RID: 62068 RVA: 0x005DB914 File Offset: 0x005D9B14
		public void Init(MapMarker marker, PocketMapMarkerManager manager)
		{
			this.Marker = marker;
			this.pocketMapMarkerManager_0 = manager;
			this._image.sprite = this._spriteMap[this.Marker.Type];
			this._image.SetNativeSize();
			this._note.text = this.Marker.Note;
		}

		// Token: 0x0600F275 RID: 62069 RVA: 0x0021AF0B File Offset: 0x0021910B
		public void ShowNote(bool value)
		{
			this._noteBack.gameObject.SetActive(value);
			if (value)
			{
				base.transform.SetAsLastSibling();
			}
		}

		// Token: 0x0600F276 RID: 62070 RVA: 0x005DB978 File Offset: 0x005D9B78
		public void OnPointerClick(PointerEventData eventData)
		{
			PointerEventData.InputButton button = eventData.button;
			if (button != PointerEventData.InputButton.Left && button == PointerEventData.InputButton.Right)
			{
				this.ShowNote(false);
				this.pocketMapMarkerManager_0.ShowEditContextMenu(eventData.position, this.Marker);
			}
		}

		// Token: 0x0600F277 RID: 62071 RVA: 0x0021AF2C File Offset: 0x0021912C
		public void OnPointerEnter(PointerEventData eventData)
		{
			this._shadow.gameObject.SetActive(true);
			this.ShowNote(true);
		}

		// Token: 0x0600F278 RID: 62072 RVA: 0x0021AF46 File Offset: 0x00219146
		public void OnPointerExit(PointerEventData eventData)
		{
			this._shadow.gameObject.SetActive(false);
			this.ShowNote(false);
		}

		// Token: 0x0400B93D RID: 47421
		[SerializeField]
		private Image _image;

		// Token: 0x0400B93E RID: 47422
		[SerializeField]
		private CustomTextMeshProUGUI _note;

		// Token: 0x0400B93F RID: 47423
		[SerializeField]
		private RectTransform _noteBack;

		// Token: 0x0400B940 RID: 47424
		[SerializeField]
		private Image _shadow;

		// Token: 0x0400B941 RID: 47425
		[SerializeField]
		private SpriteMap _spriteMap;

		// Token: 0x0400B942 RID: 47426
		[NonSerialized]
		public MapMarker Marker;

		// Token: 0x0400B943 RID: 47427
		private PocketMapMarkerManager pocketMapMarkerManager_0;
	}
}
