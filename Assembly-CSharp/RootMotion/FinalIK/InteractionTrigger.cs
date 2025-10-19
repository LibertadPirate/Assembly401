using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE6 RID: 3558
	[HelpURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Trigger")]
	public class InteractionTrigger : MonoBehaviour
	{
		// Token: 0x06006E54 RID: 28244 RVA: 0x001C1805 File Offset: 0x001BFA05
		[ContextMenu("TUTORIAL VIDEO")]
		public void method_0()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06006E55 RID: 28245 RVA: 0x001C1811 File Offset: 0x001BFA11
		[ContextMenu("Support Group")]
		public void method_1()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006E56 RID: 28246 RVA: 0x001C181D File Offset: 0x001BFA1D
		[ContextMenu("Asset Store Thread")]
		public void method_2()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006E57 RID: 28247 RVA: 0x001C1829 File Offset: 0x001BFA29
		public void Start()
		{
		}

		// Token: 0x06006E58 RID: 28248 RVA: 0x00442F7C File Offset: 0x0044117C
		public int GetBestRangeIndex(Transform character, Transform raycastFrom, RaycastHit raycastHit)
		{
			if (base.GetComponent<Collider>() == null)
			{
				GClass1465.Log("Using the InteractionTrigger requires a Collider component.", base.transform, false);
				return -1;
			}
			int result = -1;
			float num = 180f;
			float num2 = 0f;
			for (int i = 0; i < this.ranges.Length; i++)
			{
				if (this.ranges[i].IsInRange(character, raycastFrom, raycastHit, base.transform, out num2) && num2 <= num)
				{
					num = num2;
					result = i;
				}
			}
			return result;
		}

		// Token: 0x04006078 RID: 24696
		[Tooltip("The valid ranges of the character's and/or it's camera's position for triggering interaction when the character is in contact with the collider of this trigger.")]
		public InteractionTrigger.Range[] ranges = new InteractionTrigger.Range[0];

		// Token: 0x020027BD RID: 10173
		[Serializable]
		public class CharacterPosition
		{
			// Token: 0x17002E9B RID: 11931
			// (get) Token: 0x06011D8F RID: 73103 RVA: 0x00239F5D File Offset: 0x0023815D
			public Vector3 offset3D
			{
				get
				{
					return new Vector3(this.offset.x, 0f, this.offset.y);
				}
			}

			// Token: 0x17002E9C RID: 11932
			// (get) Token: 0x06011D90 RID: 73104 RVA: 0x00239F7F File Offset: 0x0023817F
			public Vector3 direction3D
			{
				get
				{
					return Quaternion.AngleAxis(this.angleOffset, Vector3.up) * Vector3.forward;
				}
			}

			// Token: 0x06011D91 RID: 73105 RVA: 0x0067527C File Offset: 0x0067347C
			public bool IsInRange(Transform character, Transform trigger, out float error)
			{
				error = 0f;
				if (!this.use)
				{
					return true;
				}
				error = 180f;
				if (this.radius <= 0f)
				{
					return false;
				}
				if (this.maxAngle <= 0f)
				{
					return false;
				}
				Vector3 forward = trigger.forward;
				if (this.fixYAxis)
				{
					forward.y = 0f;
				}
				if (forward == Vector3.zero)
				{
					return false;
				}
				Vector3 vector = this.fixYAxis ? Vector3.up : trigger.up;
				Quaternion rotation = Quaternion.LookRotation(forward, vector);
				Vector3 vector2 = trigger.position + rotation * this.offset3D;
				Vector3 b = this.orbit ? trigger.position : vector2;
				Vector3 vector3 = character.position - b;
				Vector3.OrthoNormalize(ref vector, ref vector3);
				vector3 *= Vector3.Project(character.position - b, vector3).magnitude;
				if (this.orbit)
				{
					float magnitude = this.offset.magnitude;
					float magnitude2 = vector3.magnitude;
					if (magnitude2 < magnitude - this.radius || magnitude2 > magnitude + this.radius)
					{
						return false;
					}
				}
				else if (vector3.magnitude > this.radius)
				{
					return false;
				}
				Vector3 vector4 = rotation * this.direction3D;
				Vector3.OrthoNormalize(ref vector, ref vector4);
				if (this.orbit)
				{
					Vector3 vector5 = vector2 - trigger.position;
					if (vector5 == Vector3.zero)
					{
						vector5 = Vector3.forward;
					}
					vector3 = Quaternion.Inverse(Quaternion.LookRotation(vector5, vector)) * vector3;
					vector4 = Quaternion.AngleAxis(Mathf.Atan2(vector3.x, vector3.z) * 57.29578f, vector) * vector4;
				}
				float num = Vector3.Angle(vector4, character.forward);
				if (num > this.maxAngle)
				{
					return false;
				}
				error = num / this.maxAngle * 180f;
				return true;
			}

			// Token: 0x0400E661 RID: 58977
			[Tooltip("If false, will not care where the character stands, as long as it is in contact with the trigger collider.")]
			public bool use;

			// Token: 0x0400E662 RID: 58978
			[Tooltip("The offset of the character's position relative to the trigger in XZ plane. Y position of the character is unlimited as long as it is contact with the collider.")]
			public Vector2 offset;

			// Token: 0x0400E663 RID: 58979
			[Tooltip("Angle offset from the default forward direction.")]
			[Range(-180f, 180f)]
			public float angleOffset;

			// Token: 0x0400E664 RID: 58980
			[Tooltip("Max angular offset of the character's forward from the direction of this trigger.")]
			[Range(0f, 180f)]
			public float maxAngle = 45f;

			// Token: 0x0400E665 RID: 58981
			[Tooltip("Max offset of the character's position from this range's center.")]
			public float radius = 0.5f;

			// Token: 0x0400E666 RID: 58982
			[Tooltip("If true, will rotate the trigger around it's Y axis relative to the position of the character, so the object can be interacted with from all sides.")]
			public bool orbit;

			// Token: 0x0400E667 RID: 58983
			[Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object. For example a gun will be able to be picked up from the same direction relative to the barrel no matter which side the gun is resting on.")]
			public bool fixYAxis;
		}

		// Token: 0x020027BE RID: 10174
		[Serializable]
		public class CameraPosition
		{
			// Token: 0x06011D93 RID: 73107 RVA: 0x00675468 File Offset: 0x00673668
			public Quaternion GetRotation()
			{
				Vector3 forward = this.lookAtTarget.transform.forward;
				if (this.fixYAxis)
				{
					forward.y = 0f;
				}
				if (forward == Vector3.zero)
				{
					return Quaternion.identity;
				}
				Vector3 upwards = this.fixYAxis ? Vector3.up : this.lookAtTarget.transform.up;
				return Quaternion.LookRotation(forward, upwards);
			}

			// Token: 0x06011D94 RID: 73108 RVA: 0x006754D4 File Offset: 0x006736D4
			public bool IsInRange(Transform raycastFrom, RaycastHit hit, Transform trigger, out float error)
			{
				error = 0f;
				if (this.lookAtTarget == null)
				{
					return true;
				}
				error = 180f;
				if (raycastFrom == null)
				{
					return false;
				}
				if (hit.collider != this.lookAtTarget)
				{
					return false;
				}
				if (hit.distance > this.maxDistance)
				{
					return false;
				}
				if (this.direction == Vector3.zero)
				{
					return false;
				}
				if (this.maxDistance <= 0f)
				{
					return false;
				}
				if (this.maxAngle <= 0f)
				{
					return false;
				}
				Vector3 to = this.GetRotation() * this.direction;
				float num = Vector3.Angle(raycastFrom.position - hit.point, to);
				if (num > this.maxAngle)
				{
					return false;
				}
				error = num / this.maxAngle * 180f;
				return true;
			}

			// Token: 0x0400E668 RID: 58984
			[Tooltip("What the camera should be looking at to trigger the interaction?")]
			public Collider lookAtTarget;

			// Token: 0x0400E669 RID: 58985
			[Tooltip("The direction from the lookAtTarget towards the camera (in lookAtTarget's space).")]
			public Vector3 direction = -Vector3.forward;

			// Token: 0x0400E66A RID: 58986
			[Tooltip("Max distance from the lookAtTarget to the camera.")]
			public float maxDistance = 0.5f;

			// Token: 0x0400E66B RID: 58987
			[Tooltip("Max angle between the direction and the direction towards the camera.")]
			[Range(0f, 180f)]
			public float maxAngle = 45f;

			// Token: 0x0400E66C RID: 58988
			[Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object.")]
			public bool fixYAxis;
		}

		// Token: 0x020027BF RID: 10175
		[Serializable]
		public class Range
		{
			// Token: 0x06011D96 RID: 73110 RVA: 0x006755B0 File Offset: 0x006737B0
			public bool IsInRange(Transform character, Transform raycastFrom, RaycastHit raycastHit, Transform trigger, out float maxError)
			{
				maxError = 0f;
				float a = 0f;
				float b = 0f;
				if (!this.characterPosition.IsInRange(character, trigger, out a))
				{
					return false;
				}
				if (!this.cameraPosition.IsInRange(raycastFrom, raycastHit, trigger, out b))
				{
					return false;
				}
				maxError = Mathf.Max(a, b);
				return true;
			}

			// Token: 0x0400E66D RID: 58989
			[HideInInspector]
			[SerializeField]
			public string name;

			// Token: 0x0400E66E RID: 58990
			[HideInInspector]
			[SerializeField]
			public bool show = true;

			// Token: 0x0400E66F RID: 58991
			[Tooltip("The range for the character's position and rotation.")]
			public InteractionTrigger.CharacterPosition characterPosition;

			// Token: 0x0400E670 RID: 58992
			[Tooltip("The range for the character camera's position and rotation.")]
			public InteractionTrigger.CameraPosition cameraPosition;

			// Token: 0x0400E671 RID: 58993
			[Tooltip("Definitions of the interactions associated with this range.")]
			public InteractionTrigger.Range.Interaction[] interactions;

			// Token: 0x02003979 RID: 14713
			[Serializable]
			public class Interaction
			{
				// Token: 0x040127AA RID: 75690
				[Tooltip("The InteractionObject to interact with.")]
				public InteractionObject interactionObject;

				// Token: 0x040127AB RID: 75691
				[Tooltip("The effectors to interact with.")]
				public FullBodyBipedEffector[] effectors;
			}
		}
	}
}
