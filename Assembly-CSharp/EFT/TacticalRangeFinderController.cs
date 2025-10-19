using System;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

namespace EFT
{
	// Token: 0x0200111B RID: 4379
	public class TacticalRangeFinderController : MonoBehaviour
	{
		// Token: 0x06008891 RID: 34961 RVA: 0x004953B4 File Offset: 0x004935B4
		public void OnEnable()
		{
			this.float_0 = 0f;
			if (this._canvas != null)
			{
				this._canvas.worldCamera = CameraClass.Instance.OpticCameraManager.Camera;
				this._canvas.planeDistance = 2f;
			}
			this.method_0();
		}

		// Token: 0x06008892 RID: 34962 RVA: 0x001D2EE3 File Offset: 0x001D10E3
		public void OnDisable()
		{
			if (this._canvas != null)
			{
				this._canvas.worldCamera = null;
			}
		}

		// Token: 0x06008893 RID: 34963 RVA: 0x0049540C File Offset: 0x0049360C
		public void Update()
		{
			this.float_0 += Time.deltaTime;
			if (this.float_0 < this._delayInSecsBetweenCasts)
			{
				return;
			}
			this.float_0 = 0f;
			bool flag = CameraClass.Instance.Distance(base.transform.parent.position) < this._cullDistance;
			if (this._canvas != null)
			{
				this._canvas.enabled = flag;
			}
			if (flag)
			{
				this.method_0();
			}
		}

		// Token: 0x06008894 RID: 34964 RVA: 0x0049548C File Offset: 0x0049368C
		public void method_0()
		{
			Vector3 position = this._boneToCastRay.position;
			Vector3 forward = this._boneToCastRay.forward;
			RaycastHit raycastHit;
			if (!Physics.Raycast(position + forward * this._rayStartOffset, forward, out raycastHit, this._maxCastDistance, this._mask))
			{
				this._textOnDisplay.SetMonospaceText(this._noDistanceText, true);
				return;
			}
			TacticalRangeFinderController.DistanceOutputFormat distanceOutputFormat = this._distanceOutputFormat;
			if (distanceOutputFormat == TacticalRangeFinderController.DistanceOutputFormat.FourDigits)
			{
				int num = Mathf.RoundToInt(raycastHit.distance);
				this._textOnDisplay.SetMonospaceText(num.ToString("D4"), true);
				return;
			}
			if (distanceOutputFormat != TacticalRangeFinderController.DistanceOutputFormat.ThreeDigitsAndDot)
			{
				throw new ArgumentOutOfRangeException();
			}
			float num2 = Mathf.Clamp(raycastHit.distance, 0f, 999f);
			this._textOnDisplay.SetMonospaceText(num2.ToString("000.0"), true);
		}

		// Token: 0x040071AD RID: 29101
		[SerializeField]
		private TacticalRangeFinderController.DistanceOutputFormat _distanceOutputFormat;

		// Token: 0x040071AE RID: 29102
		[SerializeField]
		private string _noDistanceText = "----";

		// Token: 0x040071AF RID: 29103
		[SerializeField]
		private float _delayInSecsBetweenCasts = 0.5f;

		// Token: 0x040071B0 RID: 29104
		[SerializeField]
		private Canvas _canvas;

		// Token: 0x040071B1 RID: 29105
		[SerializeField]
		private TMP_Text _textOnDisplay;

		// Token: 0x040071B2 RID: 29106
		[SerializeField]
		private Transform _boneToCastRay;

		// Token: 0x040071B3 RID: 29107
		[SerializeField]
		private float _rayStartOffset = 0.1f;

		// Token: 0x040071B4 RID: 29108
		[SerializeField]
		private float _maxCastDistance = 2500f;

		// Token: 0x040071B5 RID: 29109
		[SerializeField]
		private float _cullDistance = 1f;

		// Token: 0x040071B6 RID: 29110
		[SerializeField]
		private LayerMask _mask;

		// Token: 0x040071B7 RID: 29111
		private float float_0;

		// Token: 0x040071B8 RID: 29112
		private readonly CustomSampler customSampler_0 = CustomSampler.Create("TacticalRangeFinderController.MeasureDistance", false);

		// Token: 0x02002A13 RID: 10771
		public enum DistanceOutputFormat
		{
			// Token: 0x0400EF88 RID: 61320
			FourDigits,
			// Token: 0x0400EF89 RID: 61321
			ThreeDigitsAndDot
		}
	}
}
