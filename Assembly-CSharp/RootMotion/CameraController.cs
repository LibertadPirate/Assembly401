using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000D93 RID: 3475
	public class CameraController : MonoBehaviour
	{
		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06006AC1 RID: 27329 RVA: 0x001BF2A3 File Offset: 0x001BD4A3
		// (set) Token: 0x06006AC2 RID: 27330 RVA: 0x001BF2AB File Offset: 0x001BD4AB
		public float x { get; set; }

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06006AC3 RID: 27331 RVA: 0x001BF2B4 File Offset: 0x001BD4B4
		// (set) Token: 0x06006AC4 RID: 27332 RVA: 0x001BF2BC File Offset: 0x001BD4BC
		public float y { get; set; }

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06006AC5 RID: 27333 RVA: 0x001BF2C5 File Offset: 0x001BD4C5
		// (set) Token: 0x06006AC6 RID: 27334 RVA: 0x001BF2CD File Offset: 0x001BD4CD
		public float distanceTarget { get; set; }

		// Token: 0x06006AC7 RID: 27335 RVA: 0x0042EB78 File Offset: 0x0042CD78
		public virtual void Awake()
		{
			Vector3 eulerAngles = base.transform.eulerAngles;
			this.x = eulerAngles.y;
			this.y = eulerAngles.x;
			this.distanceTarget = this.distance;
			this.vector3_2 = base.transform.position;
			this.camera_0 = base.GetComponent<Camera>();
		}

		// Token: 0x06006AC8 RID: 27336 RVA: 0x001BF2D6 File Offset: 0x001BD4D6
		public virtual void Update()
		{
			if (this.updateMode == CameraController.UpdateMode.Update)
			{
				this.UpdateTransform();
			}
		}

		// Token: 0x06006AC9 RID: 27337 RVA: 0x001BF2E6 File Offset: 0x001BD4E6
		public virtual void FixedUpdate()
		{
			if (this.updateMode == CameraController.UpdateMode.FixedUpdate)
			{
				this.UpdateTransform();
			}
		}

		// Token: 0x06006ACA RID: 27338 RVA: 0x001BF2F7 File Offset: 0x001BD4F7
		public virtual void LateUpdate()
		{
			this.UpdateInput();
			if (this.updateMode == CameraController.UpdateMode.LateUpdate)
			{
				this.UpdateTransform();
			}
		}

		// Token: 0x06006ACB RID: 27339 RVA: 0x0042EBD4 File Offset: 0x0042CDD4
		public void UpdateInput()
		{
			if (!(this.target == null) && this.camera_0.enabled)
			{
				if (this.lockCursor)
				{
					Cursor.lockState = CursorLockMode.Locked;
				}
				if (this.rotateAlways || (this.rotateOnLeftButton && Input.GetMouseButton(0)) || (this.rotateOnRightButton && Input.GetMouseButton(1)) || (this.rotateOnMiddleButton && Input.GetMouseButton(2)))
				{
					this.x += Input.GetAxis("Mouse X") * this.rotationSensitivity;
					this.y = this.method_0(this.y - Input.GetAxis("Mouse Y") * this.rotationSensitivity, this.yMinLimit, this.yMaxLimit);
				}
				this.distanceTarget = Mathf.Clamp(this.distanceTarget + this.Single_0, this.minDistance, this.maxDistance);
				return;
			}
		}

		// Token: 0x06006ACC RID: 27340 RVA: 0x001BF30E File Offset: 0x001BD50E
		public void UpdateTransform()
		{
			this.UpdateTransform(Time.deltaTime);
		}

		// Token: 0x06006ACD RID: 27341 RVA: 0x0042ECC4 File Offset: 0x0042CEC4
		public void UpdateTransform(float deltaTime)
		{
			if (!(this.target == null) && this.camera_0.enabled)
			{
				this.distance += (this.distanceTarget - this.distance) * this.zoomSpeed * deltaTime;
				this.quaternion_0 = Quaternion.AngleAxis(this.x, Vector3.up) * Quaternion.AngleAxis(this.y, Vector3.right);
				if (!this.smoothFollow)
				{
					this.vector3_2 = this.target.position;
				}
				else
				{
					this.vector3_2 = Vector3.Lerp(this.vector3_2, this.target.position, deltaTime * this.followSpeed);
				}
				this.vector3_1 = this.vector3_2 + this.quaternion_0 * (this.offset - Vector3.forward * this.distance);
				base.transform.position = this.vector3_1;
				base.transform.rotation = this.quaternion_0;
				return;
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06006ACE RID: 27342 RVA: 0x0042EDDC File Offset: 0x0042CFDC
		public float Single_0
		{
			get
			{
				float axis = Input.GetAxis("Mouse ScrollWheel");
				if (axis > 0f)
				{
					return -this.zoomSensitivity;
				}
				if (axis < 0f)
				{
					return this.zoomSensitivity;
				}
				return 0f;
			}
		}

		// Token: 0x06006ACF RID: 27343 RVA: 0x001BF31B File Offset: 0x001BD51B
		public float method_0(float angle, float min, float max)
		{
			if (angle < -360f)
			{
				angle += 360f;
			}
			if (angle > 360f)
			{
				angle -= 360f;
			}
			return Mathf.Clamp(angle, min, max);
		}

		// Token: 0x04005DA1 RID: 23969
		public Transform target;

		// Token: 0x04005DA2 RID: 23970
		public CameraController.UpdateMode updateMode = CameraController.UpdateMode.LateUpdate;

		// Token: 0x04005DA3 RID: 23971
		public bool lockCursor = true;

		// Token: 0x04005DA4 RID: 23972
		public bool smoothFollow;

		// Token: 0x04005DA5 RID: 23973
		public float followSpeed = 10f;

		// Token: 0x04005DA6 RID: 23974
		public float distance = 10f;

		// Token: 0x04005DA7 RID: 23975
		public float minDistance = 4f;

		// Token: 0x04005DA8 RID: 23976
		public float maxDistance = 10f;

		// Token: 0x04005DA9 RID: 23977
		public float zoomSpeed = 10f;

		// Token: 0x04005DAA RID: 23978
		public float zoomSensitivity = 1f;

		// Token: 0x04005DAB RID: 23979
		public float rotationSensitivity = 3.5f;

		// Token: 0x04005DAC RID: 23980
		public float yMinLimit = -20f;

		// Token: 0x04005DAD RID: 23981
		public float yMaxLimit = 80f;

		// Token: 0x04005DAE RID: 23982
		public Vector3 offset = new Vector3(0f, 1.5f, 0.5f);

		// Token: 0x04005DAF RID: 23983
		public bool rotateAlways = true;

		// Token: 0x04005DB0 RID: 23984
		public bool rotateOnLeftButton;

		// Token: 0x04005DB1 RID: 23985
		public bool rotateOnRightButton;

		// Token: 0x04005DB2 RID: 23986
		public bool rotateOnMiddleButton;

		// Token: 0x04005DB3 RID: 23987
		[CompilerGenerated]
		private float float_0;

		// Token: 0x04005DB4 RID: 23988
		[CompilerGenerated]
		private float float_1;

		// Token: 0x04005DB5 RID: 23989
		[CompilerGenerated]
		private float float_2;

		// Token: 0x04005DB6 RID: 23990
		private Vector3 vector3_0;

		// Token: 0x04005DB7 RID: 23991
		private Vector3 vector3_1;

		// Token: 0x04005DB8 RID: 23992
		private Quaternion quaternion_0 = Quaternion.identity;

		// Token: 0x04005DB9 RID: 23993
		private Vector3 vector3_2;

		// Token: 0x04005DBA RID: 23994
		private Camera camera_0;

		// Token: 0x02002797 RID: 10135
		[Serializable]
		public enum UpdateMode
		{
			// Token: 0x0400E5BE RID: 58814
			Update,
			// Token: 0x0400E5BF RID: 58815
			FixedUpdate,
			// Token: 0x0400E5C0 RID: 58816
			LateUpdate
		}
	}
}
