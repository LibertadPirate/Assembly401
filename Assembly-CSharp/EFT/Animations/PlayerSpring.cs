using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016D9 RID: 5849
	public class PlayerSpring : MonoBehaviour
	{
		// Token: 0x0600B7D3 RID: 47059 RVA: 0x001F0E8B File Offset: 0x001EF08B
		public void Start()
		{
			this.SwaySpring.Cache();
		}

		// Token: 0x04009380 RID: 37760
		[HideInInspector]
		[NonSerialized]
		public WeaponPrefab.AimPlane DefaultAimPlane;

		// Token: 0x04009381 RID: 37761
		[HideInInspector]
		[NonSerialized]
		public WeaponPrefab.AimPlane[] CustomAimPlanes;

		// Token: 0x04009382 RID: 37762
		[HideInInspector]
		[NonSerialized]
		public WeaponPrefab.AimPlane FarPlane;

		// Token: 0x04009383 RID: 37763
		public Spring HandsPosition;

		// Token: 0x04009384 RID: 37764
		public Spring HandsRotation;

		// Token: 0x04009385 RID: 37765
		public Spring CameraRotation;

		// Token: 0x04009386 RID: 37766
		public Spring CameraPosition;

		// Token: 0x04009387 RID: 37767
		public BetterSpring SwaySpring;

		// Token: 0x04009388 RID: 37768
		public Transform TrackingTransform;

		// Token: 0x04009389 RID: 37769
		public Transform WeaponRootAnim;

		// Token: 0x0400938A RID: 37770
		public Transform CameraTransform;

		// Token: 0x0400938B RID: 37771
		public Transform WeaponRoot;

		// Token: 0x0400938C RID: 37772
		public Transform Weapon;

		// Token: 0x0400938D RID: 37773
		public Transform Fireport;

		// Token: 0x0400938E RID: 37774
		public Transform CameraAnimatedFP;

		// Token: 0x0400938F RID: 37775
		public Transform CameraAnimatedTP;

		// Token: 0x04009390 RID: 37776
		public Vector3 RotationCenter;

		// Token: 0x04009391 RID: 37777
		public Vector3 RotationCenterWoStock;

		// Token: 0x04009392 RID: 37778
		public Vector3 RecoilPivot;

		// Token: 0x04009393 RID: 37779
		public Vector3 MountingRotationCenter;

		// Token: 0x04009394 RID: 37780
		public Vector3 MountingRotationCenterBipods;

		// Token: 0x04009395 RID: 37781
		public Vector3 CameraOffset;

		// Token: 0x04009396 RID: 37782
		public Transform RootJoint;
	}
}
