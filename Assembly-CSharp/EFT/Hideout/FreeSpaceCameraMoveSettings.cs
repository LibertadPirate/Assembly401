using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001467 RID: 5223
	[Serializable]
	public class FreeSpaceCameraMoveSettings
	{
		// Token: 0x17001924 RID: 6436
		// (get) Token: 0x0600A74B RID: 42827 RVA: 0x001E71AA File Offset: 0x001E53AA
		public float MoveSpeed
		{
			get
			{
				return this._moveSpeed;
			}
		}

		// Token: 0x17001925 RID: 6437
		// (get) Token: 0x0600A74C RID: 42828 RVA: 0x001E71B2 File Offset: 0x001E53B2
		public float MouseRotationSpeed
		{
			get
			{
				return this._mouseRotationSpeed;
			}
		}

		// Token: 0x17001926 RID: 6438
		// (get) Token: 0x0600A74D RID: 42829 RVA: 0x001E71BA File Offset: 0x001E53BA
		public float AutoRotationSpeed
		{
			get
			{
				return this._autoRotationSpeed;
			}
		}

		// Token: 0x17001927 RID: 6439
		// (get) Token: 0x0600A74E RID: 42830 RVA: 0x001E71C2 File Offset: 0x001E53C2
		public float ScreenEdgeDelta
		{
			get
			{
				return this._screenEdgeDelta;
			}
		}

		// Token: 0x17001928 RID: 6440
		// (get) Token: 0x0600A74F RID: 42831 RVA: 0x001E71CA File Offset: 0x001E53CA
		public Vector3 DefaultVirtualCameraLocalPosition
		{
			get
			{
				return this._defaultVirtualCameraLocalPosition;
			}
		}

		// Token: 0x17001929 RID: 6441
		// (get) Token: 0x0600A750 RID: 42832 RVA: 0x001E71D2 File Offset: 0x001E53D2
		public Vector3 DefaultVirtualCameraLocalRotation
		{
			get
			{
				return this._defaultVirtualCameraLocalRotation;
			}
		}

		// Token: 0x0600A751 RID: 42833 RVA: 0x001E71DA File Offset: 0x001E53DA
		public void method_0()
		{
			this.CachedBounds = null;
			this.XCameraBorder = null;
			this.ZCameraBorder = null;
		}

		// Token: 0x0600A752 RID: 42834 RVA: 0x001E71FB File Offset: 0x001E53FB
		public ValueTuple<float, float> GetXCameraBorder()
		{
			return this.method_1(ref this.XCameraBorder, this._bounds.localPosition.x, this._bounds.localScale.x);
		}

		// Token: 0x0600A753 RID: 42835 RVA: 0x001E7229 File Offset: 0x001E5429
		public ValueTuple<float, float> GetZCameraBorder()
		{
			return this.method_1(ref this.ZCameraBorder, this._bounds.localPosition.z, this._bounds.localScale.z);
		}

		// Token: 0x0600A754 RID: 42836 RVA: 0x004F61CC File Offset: 0x004F43CC
		public ValueTuple<float, float> method_1(ref ValueTuple<float, float>? boundValue, float localPosition, float localScale)
		{
			if (boundValue != null && this.CachedBounds == this._bounds)
			{
				return boundValue.Value;
			}
			this.CachedBounds = this._bounds;
			float item = localPosition - localScale / 2f;
			float item2 = localPosition + localScale / 2f;
			boundValue = new ValueTuple<float, float>?(new ValueTuple<float, float>(item, item2));
			return boundValue.Value;
		}

		// Token: 0x0400873C RID: 34620
		[SerializeField]
		public float _moveSpeed = 30f;

		// Token: 0x0400873D RID: 34621
		[SerializeField]
		public float _mouseRotationSpeed = 400f;

		// Token: 0x0400873E RID: 34622
		[SerializeField]
		public float _autoRotationSpeed = 200f;

		// Token: 0x0400873F RID: 34623
		[SerializeField]
		public float _screenEdgeDelta = 30f;

		// Token: 0x04008740 RID: 34624
		[SerializeField]
		public Transform _bounds;

		// Token: 0x04008741 RID: 34625
		[SerializeField]
		public Vector3 _defaultVirtualCameraLocalPosition;

		// Token: 0x04008742 RID: 34626
		[SerializeField]
		public Vector3 _defaultVirtualCameraLocalRotation;

		// Token: 0x04008743 RID: 34627
		[NonSerialized]
		public Transform CachedBounds;

		// Token: 0x04008744 RID: 34628
		[NonSerialized]
		public ValueTuple<float, float>? XCameraBorder;

		// Token: 0x04008745 RID: 34629
		[NonSerialized]
		public ValueTuple<float, float>? ZCameraBorder;
	}
}
