using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E81 RID: 7809
	public class ScreenPositionAnchor : MonoBehaviour
	{
		// Token: 0x0600F0F4 RID: 61684 RVA: 0x00219B9C File Offset: 0x00217D9C
		public void OnEnable()
		{
			this.int_1 = 0;
			this.int_0 = 0;
		}

		// Token: 0x0600F0F5 RID: 61685 RVA: 0x00219BAC File Offset: 0x00217DAC
		public void SetCamera(Camera newCam)
		{
			this._camera = newCam;
		}

		// Token: 0x0600F0F6 RID: 61686 RVA: 0x005D4CA8 File Offset: 0x005D2EA8
		public void Update()
		{
			if (!(this._camera == null))
			{
				if (Screen.width != this.int_1 || Screen.height != this.int_0)
				{
					this.int_1 = Screen.width;
					this.int_0 = Screen.height;
					this._camera.gameObject.SetActive(true);
					this._camera.enabled = true;
					Vector2 vector = new Vector2((float)Screen.width, (float)Screen.height);
					Vector2 vector2;
					switch (this._type)
					{
					case ScreenPositionAnchor.EAnchorType.RelativeByHeight:
						vector2 = this._position * vector.y;
						break;
					case ScreenPositionAnchor.EAnchorType.RelativeByWidth:
						vector2 = this._position * vector.x;
						break;
					case ScreenPositionAnchor.EAnchorType.Absolute:
						vector2 = this._position;
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
					switch (this._alignment)
					{
					case TextAnchor.UpperCenter:
					case TextAnchor.MiddleCenter:
					case TextAnchor.LowerCenter:
						vector2.x += vector.x / 2f;
						break;
					case TextAnchor.UpperRight:
					case TextAnchor.MiddleRight:
					case TextAnchor.LowerRight:
						vector2.x += vector.x;
						break;
					}
					TextAnchor alignment = this._alignment;
					if (alignment > TextAnchor.UpperRight)
					{
						if (alignment - TextAnchor.MiddleLeft <= 2)
						{
							vector2.y += vector.y / 2f;
						}
					}
					else
					{
						vector2.y += vector.y;
					}
					Vector3 position = base.transform.position;
					float z = this._camera.transform.InverseTransformPoint(position).z;
					Vector3 position2 = this._camera.ScreenToWorldPoint(new Vector3(vector2.x, vector2.y, z));
					position2.z = position.z;
					base.transform.position = position2;
					this._camera.gameObject.SetActive(false);
					return;
				}
			}
		}

		// Token: 0x0400B7BD RID: 47037
		[SerializeField]
		private Camera _camera;

		// Token: 0x0400B7BE RID: 47038
		[SerializeField]
		private ScreenPositionAnchor.EAnchorType _type;

		// Token: 0x0400B7BF RID: 47039
		[SerializeField]
		private TextAnchor _alignment;

		// Token: 0x0400B7C0 RID: 47040
		[SerializeField]
		private Vector2 _position;

		// Token: 0x0400B7C1 RID: 47041
		private int int_0;

		// Token: 0x0400B7C2 RID: 47042
		private int int_1;

		// Token: 0x0200356E RID: 13678
		public enum EAnchorType
		{
			// Token: 0x040119F0 RID: 72176
			RelativeByHeight,
			// Token: 0x040119F1 RID: 72177
			RelativeByWidth,
			// Token: 0x040119F2 RID: 72178
			Absolute
		}
	}
}
