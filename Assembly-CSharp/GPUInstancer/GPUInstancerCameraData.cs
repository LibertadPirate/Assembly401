using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C48 RID: 3144
	[Serializable]
	public class GPUInstancerCameraData
	{
		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06006176 RID: 24950 RVA: 0x001B9121 File Offset: 0x001B7321
		public bool IsOptic { get; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06006177 RID: 24951 RVA: 0x001B9129 File Offset: 0x001B7329
		// (set) Token: 0x06006178 RID: 24952 RVA: 0x001B9131 File Offset: 0x001B7331
		public float LastAngularFrustumOffset { get; set; }

		// Token: 0x06006179 RID: 24953 RVA: 0x00406928 File Offset: 0x00404B28
		public GPUInstancerCameraData(Camera mainCamera = null, bool _isOptic = false)
		{
			this.mainCamera = mainCamera;
			this.mainCameraSSAA = ((mainCamera != null) ? mainCamera.GetComponent<SSAA>() : null);
			this.IsOptic = _isOptic;
			this.mvpMatrixFloats = new float[16];
			this.CalculateHalfAngle();
		}

		// Token: 0x0600617A RID: 24954 RVA: 0x001B913A File Offset: 0x001B733A
		public void SetCamera(Camera mainCamera)
		{
			this.mainCamera = mainCamera;
			if (mainCamera != null)
			{
				this.mainCameraSSAA = mainCamera.GetComponent<SSAA>();
			}
			else
			{
				this.mainCameraSSAA = null;
			}
			this.CalculateHalfAngle();
		}

		// Token: 0x0600617B RID: 24955 RVA: 0x00406984 File Offset: 0x00404B84
		public void CalculateCameraData()
		{
			if (this.mainCamera == null)
			{
				return;
			}
			this.hasOcclusionGenerator = (this.hiZOcclusionGenerator != null && this.hiZOcclusionGenerator.hiZDepthTexture != null);
			Matrix4x4 matrix4x = ((!this.hasOcclusionGenerator || !this.hiZOcclusionGenerator.isVREnabled) ? this.mainCamera.projectionMatrix : this.mainCamera.GetStereoProjectionMatrix(Camera.StereoscopicEye.Left)) * this.mainCamera.worldToCameraMatrix;
			if (this.mvpMatrixFloats == null || this.mvpMatrixFloats.Length != 16)
			{
				this.mvpMatrixFloats = new float[16];
			}
			matrix4x.Matrix4x4ToFloatArray(this.mvpMatrixFloats);
			if (this.hasOcclusionGenerator && this.hiZOcclusionGenerator.isVREnabled && GClass1262.gpuiSettings.testBothEyesForVROcclusion)
			{
				Matrix4x4 matrix4x2 = this.mainCamera.GetStereoProjectionMatrix(Camera.StereoscopicEye.Right) * this.mainCamera.worldToCameraMatrix;
				if (this.mvpMatrix2Floats == null || this.mvpMatrix2Floats.Length != 16)
				{
					this.mvpMatrix2Floats = new float[16];
				}
				matrix4x2.Matrix4x4ToFloatArray(this.mvpMatrix2Floats);
			}
			this.cameraPosition = this.mainCamera.transform.position;
		}

		// Token: 0x0600617C RID: 24956 RVA: 0x001B9167 File Offset: 0x001B7367
		public void CalculateHalfAngle()
		{
			if (this.mainCamera != null)
			{
				this.halfAngle = Mathf.Tan(0.017453292f * this.mainCamera.fieldOfView * 0.25f);
			}
		}

		// Token: 0x0600617D RID: 24957 RVA: 0x00406AB4 File Offset: 0x00404CB4
		public void CalculateAngularFrustumOffset(float frustumOffset)
		{
			Quaternion quaternion = this.mainCamera.transform.rotation * Quaternion.Inverse(this.PreviousRotation);
			this.PreviousRotation = this.mainCamera.transform.rotation;
			Vector3 zero = Vector3.zero;
			float num;
			quaternion.ToAngleAxis(out num, out zero);
			num *= 0.017453292f;
			float num2 = Mathf.Clamp((zero * num * (1f / Time.deltaTime)).y, -10f, 10f);
			this.LastAngularFrustumOffset = num2 * frustumOffset;
		}

		// Token: 0x0400562B RID: 22059
		public Camera mainCamera;

		// Token: 0x0400562C RID: 22060
		public SSAA mainCameraSSAA;

		// Token: 0x0400562D RID: 22061
		public GPUInstancerHiZOcclusionGenerator hiZOcclusionGenerator;

		// Token: 0x0400562E RID: 22062
		public float[] mvpMatrixFloats;

		// Token: 0x0400562F RID: 22063
		public float[] mvpMatrix2Floats;

		// Token: 0x04005630 RID: 22064
		public Vector3 cameraPosition = Vector3.zero;

		// Token: 0x04005631 RID: 22065
		public bool hasOcclusionGenerator;

		// Token: 0x04005632 RID: 22066
		public float halfAngle;

		// Token: 0x04005634 RID: 22068
		[NonSerialized]
		public Quaternion PreviousRotation = Quaternion.identity;
	}
}
