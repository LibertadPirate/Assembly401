using System;
using System.Collections;
using System.Collections.Generic;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Map
{
	// Token: 0x020020D3 RID: 8403
	public class PocketMap : SimplePocketMap
	{
		// Token: 0x17002B6F RID: 11119
		// (get) Token: 0x060106E1 RID: 67297 RVA: 0x0022AE7F File Offset: 0x0022907F
		public float MinScale
		{
			get
			{
				MapComponent map = this.Map;
				if (map == null)
				{
					return 0.1f;
				}
				return map.ScaleMin;
			}
		}

		// Token: 0x17002B70 RID: 11120
		// (get) Token: 0x060106E2 RID: 67298 RVA: 0x0022AE96 File Offset: 0x00229096
		public float MaxScale
		{
			get
			{
				MapComponent map = this.Map;
				if (map == null)
				{
					return 1f;
				}
				return map.ScaleMax;
			}
		}

		// Token: 0x060106E3 RID: 67299 RVA: 0x0062C228 File Offset: 0x0062A428
		public override void Awake()
		{
			base.Awake();
			this._scrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetScaleFromBar));
			this._increaseScaleButton.onClick.AddListener(new UnityAction(this.IncreaseScale));
			this._decreaseScaleButton.onClick.AddListener(new UnityAction(this.DecreaseScale));
		}

		// Token: 0x060106E4 RID: 67300 RVA: 0x0022AEAD File Offset: 0x002290AD
		public override void Show(MapComponent map)
		{
			base.Show(map);
			this.SetScale(this.MinScale);
		}

		// Token: 0x060106E5 RID: 67301 RVA: 0x0062C290 File Offset: 0x0062A490
		public void Update()
		{
			float num = Input.GetAxis("Mouse ScrollWheel") * this._inputScaleSensitivity;
			if (num != 0f)
			{
				float to = base.transform.localScale.x + num;
				this.AnimateScaleStart(base.transform.localScale.x, to, this._animationSpeed);
			}
		}

		// Token: 0x060106E6 RID: 67302 RVA: 0x0062C2E8 File Offset: 0x0062A4E8
		public void SetScale(float scale)
		{
			float x = base.transform.localScale.x;
			scale = Mathf.Clamp(scale, this.MinScale, this.MaxScale);
			base.transform.localScale = scale * Vector3.one;
			((RectTransform)base.transform).anchoredPosition *= scale / x;
			this.UpdateScrollbar();
			base.CheckTilesForUpdate();
		}

		// Token: 0x060106E7 RID: 67303 RVA: 0x0022AEC2 File Offset: 0x002290C2
		public IEnumerator AnimateScale(float from, float to, float time)
		{
			PocketMap.<AnimateScale>d__15 <AnimateScale>d__ = new PocketMap.<AnimateScale>d__15(0);
			<AnimateScale>d__.pocketMap_0 = this;
			<AnimateScale>d__.from = from;
			<AnimateScale>d__.to = to;
			<AnimateScale>d__.time = time;
			return <AnimateScale>d__;
		}

		// Token: 0x060106E8 RID: 67304 RVA: 0x0022AEE6 File Offset: 0x002290E6
		public void AnimateScaleStart(float from, float to, float time)
		{
			this.AnimateScaleStop();
			this._scaleAnimation = this.AnimateScale(from, to, time);
			base.StartCoroutine(this._scaleAnimation);
		}

		// Token: 0x060106E9 RID: 67305 RVA: 0x0022AF0A File Offset: 0x0022910A
		public void AnimateScaleStop()
		{
			if (this._scaleAnimation == null)
			{
				return;
			}
			base.StopCoroutine(this._scaleAnimation);
			this._scaleAnimation = null;
		}

		// Token: 0x060106EA RID: 67306 RVA: 0x0022AF28 File Offset: 0x00229128
		public void UpdateScrollbar()
		{
			this._scrollbar.value = 1f - Mathf.InverseLerp(this.MinScale, this.MaxScale, base.transform.localScale.x);
		}

		// Token: 0x060106EB RID: 67307 RVA: 0x0022AF5C File Offset: 0x0022915C
		public void SetScaleFromBar(float value)
		{
			if (this._scaleAnimation != null)
			{
				return;
			}
			this.AnimateScaleStop();
			this.SetScale(Mathf.Lerp(this.MinScale, this.MaxScale, 1f - value));
		}

		// Token: 0x060106EC RID: 67308 RVA: 0x0062C35C File Offset: 0x0062A55C
		public void IncreaseScale()
		{
			float to = base.transform.localScale.x + this._scaleStep;
			this.AnimateScaleStart(base.transform.localScale.x, to, this._animationSpeed);
		}

		// Token: 0x060106ED RID: 67309 RVA: 0x0062C3A0 File Offset: 0x0062A5A0
		public void DecreaseScale()
		{
			float to = base.transform.localScale.x - this._scaleStep;
			this.AnimateScaleStart(base.transform.localScale.x, to, this._animationSpeed);
		}

		// Token: 0x060106EE RID: 67310 RVA: 0x0022AF8B File Offset: 0x0022918B
		public List<PocketMapTile> GetTiles()
		{
			return this.Tiles;
		}

		// Token: 0x060106EF RID: 67311 RVA: 0x0022AF93 File Offset: 0x00229193
		public Vector2 GetSize()
		{
			return this.MapSize;
		}

		// Token: 0x0400CA98 RID: 51864
		[SerializeField]
		private Scrollbar _scrollbar;

		// Token: 0x0400CA99 RID: 51865
		[SerializeField]
		private Button _increaseScaleButton;

		// Token: 0x0400CA9A RID: 51866
		[SerializeField]
		private Button _decreaseScaleButton;

		// Token: 0x0400CA9B RID: 51867
		[Range(0f, 1f)]
		[SerializeField]
		private float _scaleStep = 0.1f;

		// Token: 0x0400CA9C RID: 51868
		[SerializeField]
		private float _inputScaleSensitivity = 2f;

		// Token: 0x0400CA9D RID: 51869
		[SerializeField]
		private float _animationSpeed = 0.2f;

		// Token: 0x0400CA9E RID: 51870
		private IEnumerator _scaleAnimation;
	}
}
