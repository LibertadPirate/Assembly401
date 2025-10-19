using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EBF RID: 7871
	public class PocketMapTile : MonoBehaviour
	{
		// Token: 0x0600F294 RID: 62100 RVA: 0x005DC364 File Offset: 0x005DA564
		public void Init(List<int> tileScaleVariants, Vector2 size, string objName, int x, int y, GInterface501 bundleLoader)
		{
			base.gameObject.SetActive(true);
			base.gameObject.name = objName;
			this.list_0 = tileScaleVariants;
			this.ginterface501_0 = bundleLoader;
			this.int_1 = x;
			this.int_2 = y;
			foreach (int num in this.list_0)
			{
				this.list_1.Add(1f / (float)num);
			}
			this.list_1.Add(0f);
			this.list_1.Sort();
			((RectTransform)base.transform).sizeDelta = size;
			this.rect_0 = new Rect(0f, 0f, (float)Screen.width, (float)Screen.height);
			this.ginterface501_0.BundleReceived += this.method_1;
		}

		// Token: 0x0600F295 RID: 62101 RVA: 0x0021AFE0 File Offset: 0x002191E0
		public void method_0()
		{
			if (this._image.texture != null)
			{
				return;
			}
			this._image.color = Color.clear;
			this.ginterface501_0.RequestBundle(this.int_0);
		}

		// Token: 0x0600F296 RID: 62102 RVA: 0x0021B017 File Offset: 0x00219217
		public void UnloadImage()
		{
			this._image.texture = null;
			this._image.color = Color.clear;
		}

		// Token: 0x0600F297 RID: 62103 RVA: 0x005DC460 File Offset: 0x005DA660
		public void method_1(PocketMapConfig config)
		{
			if (this._image.texture != null)
			{
				return;
			}
			Texture texture = config.GetTexture(this.int_1, this.int_2, this.int_0);
			this._image.texture = texture;
			if (texture == null)
			{
				return;
			}
			this._image.color = Color.white;
			((RectTransform)base.transform).sizeDelta = new Vector2((float)(texture.width * this.int_0), (float)(texture.height * this.int_0));
		}

		// Token: 0x0600F298 RID: 62104 RVA: 0x005DC4F4 File Offset: 0x005DA6F4
		public int method_2()
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				if (this.list_1[i] < base.transform.lossyScale.x && base.transform.lossyScale.x <= this.list_1[i + 1])
				{
					return this.list_0[i];
				}
			}
			return this.list_0[this.list_0.Count - 1];
		}

		// Token: 0x0600F299 RID: 62105 RVA: 0x005DC57C File Offset: 0x005DA77C
		public void CheckForUpdate()
		{
			int num = this.method_2();
			if (num != this.int_0)
			{
				this.int_0 = num;
				this.UnloadImage();
			}
			Vector3[] array = new Vector3[4];
			((RectTransform)base.transform).GetWorldCorners(array);
			Vector3 vector = RectTransformUtility.WorldToScreenPoint(null, array[0]);
			Vector3 vector2 = RectTransformUtility.WorldToScreenPoint(null, array[2]);
			Rect other = new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
			if (this.rect_0.Overlaps(other))
			{
				this.method_0();
				return;
			}
			this.UnloadImage();
		}

		// Token: 0x0600F29A RID: 62106 RVA: 0x0021B035 File Offset: 0x00219235
		public RawImage GetImage()
		{
			return this._image;
		}

		// Token: 0x0600F29B RID: 62107 RVA: 0x0021B03D File Offset: 0x0021923D
		public int GetCurrentTileScaleVariant()
		{
			return this.int_0;
		}

		// Token: 0x0600F29C RID: 62108 RVA: 0x0021B045 File Offset: 0x00219245
		public void OnDestroy()
		{
			this.ginterface501_0.BundleReceived -= this.method_1;
		}

		// Token: 0x0400B955 RID: 47445
		[SerializeField]
		private RawImage _image;

		// Token: 0x0400B956 RID: 47446
		private List<int> list_0;

		// Token: 0x0400B957 RID: 47447
		private List<float> list_1 = new List<float>();

		// Token: 0x0400B958 RID: 47448
		private int int_0 = -1;

		// Token: 0x0400B959 RID: 47449
		private int int_1;

		// Token: 0x0400B95A RID: 47450
		private int int_2;

		// Token: 0x0400B95B RID: 47451
		private Rect rect_0;

		// Token: 0x0400B95C RID: 47452
		private GInterface501 ginterface501_0;
	}
}
