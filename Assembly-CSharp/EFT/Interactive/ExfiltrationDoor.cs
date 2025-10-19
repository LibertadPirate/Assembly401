using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC1 RID: 7361
	[ExecuteInEditMode]
	public class ExfiltrationDoor : ExfiltrationSubscriber
	{
		// Token: 0x170026C3 RID: 9923
		// (get) Token: 0x0600E0F8 RID: 57592 RVA: 0x0020DA6D File Offset: 0x0020BC6D
		public List<Collider> List_0
		{
			get
			{
				if (this._collisionColliders == null || this._collisionColliders.Count < 1)
				{
					this.method_0();
				}
				return this._collisionColliders;
			}
		}

		// Token: 0x0600E0F9 RID: 57593 RVA: 0x00598DC4 File Offset: 0x00596FC4
		[ContextMenu("Cache collision colliders")]
		public void method_0()
		{
			this._collisionColliders = new List<Collider>();
			Collider[] array;
			if (this._doorTransforms.Length != 0)
			{
				array = new Collider[0];
				foreach (ExfiltrationDoor.DoorTransform doorTransform in this._doorTransforms)
				{
					array = array.Concat(doorTransform.Transform.GetComponentsInChildren<Collider>()).ToArray<Collider>();
				}
			}
			else
			{
				array = base.gameObject.GetComponentsInChildren<Collider>();
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (ExfiltrationDoor.smethod_0(array[j]))
				{
					this._collisionColliders.Add(array[j]);
				}
			}
		}

		// Token: 0x170026C4 RID: 9924
		// (get) Token: 0x0600E0FA RID: 57594 RVA: 0x0020DA91 File Offset: 0x0020BC91
		public ExfiltrationDoor.DoorTransform[] DoorTransforms
		{
			get
			{
				return this._doorTransforms;
			}
		}

		// Token: 0x0600E0FB RID: 57595 RVA: 0x00598E58 File Offset: 0x00597058
		public void Awake()
		{
			if (this.OpenPosition.sqrMagnitude <= 0f && this.ClosePosition.sqrMagnitude <= 0f)
			{
				this.OpenPosition = (this.ClosePosition = base.transform.localPosition);
			}
			if (this.DoorTransforms == null || this.DoorTransforms.Length < 1)
			{
				this._doorTransforms = new ExfiltrationDoor.DoorTransform[]
				{
					new ExfiltrationDoor.DoorTransform
					{
						OpenPosition = this.OpenPosition,
						OpenRotation = this.OpenRotation,
						OpenScale = this.OpenScale,
						ClosePosition = this.ClosePosition,
						CloseRotation = this.CloseRotation,
						CloseScale = this.ClosedScale,
						Transform = base.transform
					}
				};
			}
		}

		// Token: 0x0600E0FC RID: 57596 RVA: 0x0020DA99 File Offset: 0x0020BC99
		public void method_1(bool value)
		{
		}

		// Token: 0x0600E0FD RID: 57597 RVA: 0x0020DA9B File Offset: 0x0020BC9B
		public override void Start()
		{
			base.Start();
			if (this.ForceStateOnStart && this.Subscribee)
			{
				this.OnStatusChangedHandler(this.Subscribee, this.Subscribee.Status, true);
			}
		}

		// Token: 0x0600E0FE RID: 57598 RVA: 0x0020DAD0 File Offset: 0x0020BCD0
		public override void OnStatusChangedHandler(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
		{
			this.OnStatusChangedHandler(point, prevStatus, false);
		}

		// Token: 0x0600E0FF RID: 57599 RVA: 0x00598F20 File Offset: 0x00597120
		public void OnStatusChangedHandler(ExfiltrationPoint point, EExfiltrationStatus prevStatus, bool force)
		{
			bool flag;
			if ((flag = this.OpenStatus.Contains(point.Status)) == this.bool_0 && !force)
			{
				return;
			}
			this.bool_0 = flag;
			bool flag2 = this.Curve != null && this.Curve.keys.Length > 1;
			AudioClip clip = flag ? this.OpenClip : this.CloseClip;
			if (this.coroutine_0 != null)
			{
				StaticManager.KillCoroutine(this.coroutine_0);
				this.method_1(true);
			}
			if (flag2)
			{
				this.coroutine_0 = StaticManager.BeginCoroutine(flag ? this.method_2(true, clip, this.Delay) : this.method_2(false, clip, this.Delay));
				return;
			}
			this.coroutine_0 = StaticManager.BeginCoroutine(flag ? this.method_3(this.OpenRotation, this.OpenPosition, clip, this.Delay) : this.method_3(this.CloseRotation, this.ClosePosition, clip, this.Delay));
		}

		// Token: 0x0600E100 RID: 57600 RVA: 0x0020DADB File Offset: 0x0020BCDB
		public IEnumerator method_2(bool isOpen, AudioClip clip, float delay)
		{
			ExfiltrationDoor.Class2664 @class = new ExfiltrationDoor.Class2664(0);
			@class.exfiltrationDoor_0 = this;
			@class.isOpen = isOpen;
			@class.clip = clip;
			@class.delay = delay;
			return @class;
		}

		// Token: 0x0600E101 RID: 57601 RVA: 0x0020DAFF File Offset: 0x0020BCFF
		public IEnumerator method_3(Quaternion q, Vector3 pos, AudioClip clip, float delay)
		{
			yield return new WaitForSeconds(delay);
			if (clip != null && Singleton<BetterAudio>.Instantiated)
			{
				Singleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, clip, CameraClass.Instance.Distance(base.transform.position), BetterAudio.AudioSourceGroupType.Environment, this.Rolloff, this.Volume, EOcclusionTest.None, null, false);
			}
			do
			{
				base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, q, Time.deltaTime * this.LerpSpeed);
				base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, pos, Time.deltaTime * this.LerpSpeed);
				yield return null;
			}
			while (base.transform != null && ((double)Quaternion.Angle(base.transform.localRotation, q) > 0.05 || Vector3.Distance(base.transform.localPosition, pos) > 0.0025f));
			base.transform.localRotation = q;
			base.transform.localPosition = pos;
			this.coroutine_0 = null;
			yield break;
		}

		// Token: 0x0600E102 RID: 57602 RVA: 0x00599010 File Offset: 0x00597210
		[ContextMenu("try open")]
		public void TryOpen()
		{
			foreach (ExfiltrationDoor.DoorTransform doorTransform in this.DoorTransforms)
			{
				doorTransform.Transform.localPosition = doorTransform.OpenPosition;
				doorTransform.Transform.localRotation = doorTransform.OpenRotation;
				doorTransform.Transform.localScale = doorTransform.OpenScale;
			}
		}

		// Token: 0x0600E103 RID: 57603 RVA: 0x0059906C File Offset: 0x0059726C
		[ContextMenu("try close")]
		public void TryClose()
		{
			foreach (ExfiltrationDoor.DoorTransform doorTransform in this.DoorTransforms)
			{
				doorTransform.Transform.localPosition = doorTransform.ClosePosition;
				doorTransform.Transform.localRotation = doorTransform.CloseRotation;
				doorTransform.Transform.localScale = doorTransform.CloseScale;
			}
		}

		// Token: 0x0600E104 RID: 57604 RVA: 0x005990C8 File Offset: 0x005972C8
		[ContextMenu("Set open")]
		public void SetOpenRotation()
		{
			foreach (ExfiltrationDoor.DoorTransform doorTransform in this.DoorTransforms)
			{
				doorTransform.OpenRotation = doorTransform.Transform.localRotation;
				doorTransform.OpenPosition = doorTransform.Transform.localPosition;
				doorTransform.OpenScale = doorTransform.Transform.localScale;
			}
		}

		// Token: 0x0600E105 RID: 57605 RVA: 0x00599120 File Offset: 0x00597320
		[ContextMenu("Set close")]
		public void SetCloseRotation()
		{
			foreach (ExfiltrationDoor.DoorTransform doorTransform in this.DoorTransforms)
			{
				doorTransform.CloseRotation = doorTransform.Transform.localRotation;
				doorTransform.ClosePosition = doorTransform.Transform.localPosition;
				doorTransform.CloseScale = doorTransform.Transform.localScale;
			}
		}

		// Token: 0x0600E106 RID: 57606 RVA: 0x0020DB2B File Offset: 0x0020BD2B
		public void OnDestroy()
		{
			if (StaticManager.Instance != null)
			{
				StaticManager.KillCoroutine(this.coroutine_0);
			}
		}

		// Token: 0x0600E108 RID: 57608 RVA: 0x0020DB45 File Offset: 0x0020BD45
		[CompilerGenerated]
		public static bool smethod_0(Collider currentCollider)
		{
			return (LayerMaskClass.PlayerStaticCollisionsMask & 1 << currentCollider.gameObject.layer) != 0;
		}

		// Token: 0x0400A9E8 RID: 43496
		[SerializeField]
		private ExfiltrationDoor.DoorTransform[] _doorTransforms;

		// Token: 0x0400A9E9 RID: 43497
		[HideInInspector]
		[Obsolete]
		public Quaternion OpenRotation;

		// Token: 0x0400A9EA RID: 43498
		[HideInInspector]
		[Obsolete]
		public Quaternion CloseRotation;

		// Token: 0x0400A9EB RID: 43499
		[HideInInspector]
		[Obsolete]
		public Vector3 OpenPosition;

		// Token: 0x0400A9EC RID: 43500
		[HideInInspector]
		[Obsolete]
		public Vector3 ClosePosition;

		// Token: 0x0400A9ED RID: 43501
		[HideInInspector]
		[Obsolete]
		public Vector3 OpenScale = Vector3.one;

		// Token: 0x0400A9EE RID: 43502
		[HideInInspector]
		[Obsolete]
		public Vector3 ClosedScale = Vector3.one;

		// Token: 0x0400A9EF RID: 43503
		public bool DisableWhenClosed;

		// Token: 0x0400A9F0 RID: 43504
		private Coroutine coroutine_0;

		// Token: 0x0400A9F1 RID: 43505
		public AudioClip OpenClip;

		// Token: 0x0400A9F2 RID: 43506
		public AudioClip CloseClip;

		// Token: 0x0400A9F3 RID: 43507
		public float Volume = 1f;

		// Token: 0x0400A9F4 RID: 43508
		public int Rolloff = 50;

		// Token: 0x0400A9F5 RID: 43509
		public float LerpSpeed = 2f;

		// Token: 0x0400A9F6 RID: 43510
		public bool ForceStateOnStart;

		// Token: 0x0400A9F7 RID: 43511
		public AnimationCurve Curve;

		// Token: 0x0400A9F8 RID: 43512
		public EExfiltrationStatus[] OpenStatus = new EExfiltrationStatus[0];

		// Token: 0x0400A9F9 RID: 43513
		private bool bool_0;

		// Token: 0x0400A9FA RID: 43514
		[SerializeField]
		private List<Collider> _collisionColliders;

		// Token: 0x02003340 RID: 13120
		[Serializable]
		public class DoorTransform
		{
			// Token: 0x06014774 RID: 83828 RVA: 0x0025656E File Offset: 0x0025476E
			public void StoreValues()
			{
				this.StartRotation = this.Transform.localRotation;
				this.StartPosition = this.Transform.localPosition;
				this.StartScale = this.Transform.localScale;
			}

			// Token: 0x040111FD RID: 70141
			[HideInInspector]
			public Quaternion OpenRotation;

			// Token: 0x040111FE RID: 70142
			[HideInInspector]
			public Quaternion CloseRotation;

			// Token: 0x040111FF RID: 70143
			[HideInInspector]
			public Vector3 OpenPosition;

			// Token: 0x04011200 RID: 70144
			[HideInInspector]
			public Vector3 ClosePosition;

			// Token: 0x04011201 RID: 70145
			[HideInInspector]
			public Vector3 OpenScale = Vector3.one;

			// Token: 0x04011202 RID: 70146
			[HideInInspector]
			public Vector3 CloseScale = Vector3.one;

			// Token: 0x04011203 RID: 70147
			public Transform Transform;

			// Token: 0x04011204 RID: 70148
			public bool PlaySoundAt;

			// Token: 0x04011205 RID: 70149
			[HideInInspector]
			public Vector3 StartPosition;

			// Token: 0x04011206 RID: 70150
			[HideInInspector]
			public Vector3 StartScale;

			// Token: 0x04011207 RID: 70151
			[HideInInspector]
			public Quaternion StartRotation;
		}
	}
}
