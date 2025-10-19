using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F73 RID: 8051
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class ClickableUIText : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler, IPointerDownHandler
	{
		// Token: 0x0600F859 RID: 63577 RVA: 0x0021F8A0 File Offset: 0x0021DAA0
		public void SetText(string message, [CanBeNull] Action<PointerEventData> onMouseClicked = null, [CanBeNull] Action<string> onLinkClicked = null)
		{
			this.action_0 = onLinkClicked;
			this.action_1 = onMouseClicked;
			this._textMessage.text = message;
		}

		// Token: 0x0600F85A RID: 63578 RVA: 0x005EFF38 File Offset: 0x005EE138
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			string text = this.method_0(eventData);
			if (string.IsNullOrEmpty(text))
			{
				Action<PointerEventData> action = this.action_1;
				if (action == null)
				{
					return;
				}
				action(eventData);
				return;
			}
			else
			{
				GClass3746.SetCursor(this.ecursorType_0);
				Action<string> action2 = this.action_0;
				if (action2 == null)
				{
					return;
				}
				action2(text);
				return;
			}
		}

		// Token: 0x0600F85B RID: 63579 RVA: 0x0021F8BC File Offset: 0x0021DABC
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (string.IsNullOrEmpty(this.method_0(eventData)))
			{
				return;
			}
			this.ecursorType_0 = GClass3746.PreviousType;
			GClass3746.SetCursor(ECursorType.Hand);
		}

		// Token: 0x0600F85C RID: 63580 RVA: 0x0021F8DE File Offset: 0x0021DADE
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			GClass3746.SetCursor(this.ecursorType_0);
		}

		// Token: 0x0600F85D RID: 63581 RVA: 0x005EFF84 File Offset: 0x005EE184
		public string method_0(PointerEventData eventData)
		{
			int num = TMP_TextUtilities.FindIntersectingLink(this._textMessage, eventData.position, eventData.pressEventCamera);
			if (num == -1)
			{
				return string.Empty;
			}
			TMP_LinkInfo tmp_LinkInfo = this._textMessage.textInfo.linkInfo[num];
			return tmp_LinkInfo.GetLinkID();
		}

		// Token: 0x0600F85E RID: 63582 RVA: 0x0021F8EB File Offset: 0x0021DAEB
		public void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x0600F85F RID: 63583 RVA: 0x0021F8ED File Offset: 0x0021DAED
		public void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x0400BE4D RID: 48717
		[SerializeField]
		private TextMeshProUGUI _textMessage;

		// Token: 0x0400BE4E RID: 48718
		private ECursorType ecursorType_0;

		// Token: 0x0400BE4F RID: 48719
		private Action<string> action_0;

		// Token: 0x0400BE50 RID: 48720
		private Action<PointerEventData> action_1;
	}
}
