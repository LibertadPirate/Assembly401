using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Vehicle.Vehicles
{
	// Token: 0x02001B6D RID: 7021
	public class VehicleSuspensionSpring : MonoBehaviour
	{
		// Token: 0x17002467 RID: 9319
		// (get) Token: 0x0600D581 RID: 54657 RVA: 0x0020547D File Offset: 0x0020367D
		// (set) Token: 0x0600D582 RID: 54658 RVA: 0x00205485 File Offset: 0x00203685
		public Vector3 SuspensionForce { get; set; }

		// Token: 0x0600D583 RID: 54659 RVA: 0x0020548E File Offset: 0x0020368E
		public void Start()
		{
			this.CalculateBaseParams();
		}

		// Token: 0x0600D584 RID: 54660 RVA: 0x00205496 File Offset: 0x00203696
		public void CalculateBaseParams()
		{
			this.float_0 = this.restLenght - this.springTravel;
			this.float_1 = this.restLenght + this.springTravel;
		}

		// Token: 0x0600D585 RID: 54661 RVA: 0x002054BE File Offset: 0x002036BE
		public void SetOffset(float offset)
		{
			this.float_7 = offset;
		}

		// Token: 0x0600D586 RID: 54662 RVA: 0x00575CE4 File Offset: 0x00573EE4
		public void FixedUpdate()
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(base.transform.position, -base.transform.up, out raycastHit, this.float_1 + this.wheelRadius, EFTHardSettings.Instance.MOVEMENT_MASK))
			{
				this.float_2 = this.float_3;
				this.float_3 = raycastHit.distance - this.wheelRadius;
				this.float_3 = Mathf.Clamp(this.float_3 + this.float_7, this.float_0, this.float_1);
				this.float_4 = (this.float_2 - this.float_3) / Time.fixedDeltaTime;
				this.float_5 = this.springStiffness * (this.restLenght - this.float_3);
				this.float_6 = this.damperStiffness * this.float_4;
				this.SuspensionForce = (this.float_5 + this.float_6) * base.transform.up;
				this.rb.AddForceAtPosition(this.SuspensionForce, raycastHit.point);
			}
		}

		// Token: 0x0400A4CD RID: 42189
		public Rigidbody rb;

		// Token: 0x0400A4CE RID: 42190
		public float restLenght;

		// Token: 0x0400A4CF RID: 42191
		public float springTravel;

		// Token: 0x0400A4D0 RID: 42192
		public float springStiffness;

		// Token: 0x0400A4D1 RID: 42193
		public float damperStiffness;

		// Token: 0x0400A4D2 RID: 42194
		private float float_0;

		// Token: 0x0400A4D3 RID: 42195
		private float float_1;

		// Token: 0x0400A4D4 RID: 42196
		private float float_2;

		// Token: 0x0400A4D5 RID: 42197
		private float float_3;

		// Token: 0x0400A4D6 RID: 42198
		private float float_4;

		// Token: 0x0400A4D7 RID: 42199
		private float float_5;

		// Token: 0x0400A4D8 RID: 42200
		private float float_6;

		// Token: 0x0400A4D9 RID: 42201
		private float float_7;

		// Token: 0x0400A4DA RID: 42202
		public float wheelRadius;

		// Token: 0x0400A4DB RID: 42203
		[CompilerGenerated]
		private Vector3 vector3_0;
	}
}
