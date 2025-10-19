using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AAD RID: 2733
	[Serializable]
	public abstract class BaseSpatialAudioPortal : MonoBehaviour, ISpatialPortal
	{
		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06005841 RID: 22593 RVA: 0x001B3072 File Offset: 0x001B1272
		public short ID
		{
			get
			{
				return this._iD;
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06005842 RID: 22594 RVA: 0x001B307A File Offset: 0x001B127A
		// (set) Token: 0x06005843 RID: 22595 RVA: 0x001B3082 File Offset: 0x001B1282
		public float PortalClosureLevel { get; set; }

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06005844 RID: 22596 RVA: 0x001B308B File Offset: 0x001B128B
		// (set) Token: 0x06005845 RID: 22597 RVA: 0x001B3093 File Offset: 0x001B1293
		public BaseSpatialAudioPortal.PortalState State
		{
			get
			{
				return this.state;
			}
			set
			{
				if (Application.isPlaying)
				{
					this.method_1(value);
				}
				this.state = value;
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06005846 RID: 22598 RVA: 0x001B30AA File Offset: 0x001B12AA
		public SpatialAudioRoom FrontRoom
		{
			get
			{
				List<SpatialAudioRoom> connectedRooms = this._connectedRooms;
				if (connectedRooms == null || connectedRooms.Count <= 0)
				{
					return null;
				}
				return this._connectedRooms[0];
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06005847 RID: 22599 RVA: 0x001B30D1 File Offset: 0x001B12D1
		public SpatialAudioRoom BackRoom
		{
			get
			{
				List<SpatialAudioRoom> connectedRooms = this._connectedRooms;
				if (connectedRooms == null || connectedRooms.Count <= 1)
				{
					return null;
				}
				return this._connectedRooms[1];
			}
		}

		// Token: 0x06005848 RID: 22600 RVA: 0x003E6A40 File Offset: 0x003E4C40
		public void Awake()
		{
			this._prevFinalState = this.state;
			if ((this.portalType == BaseSpatialAudioPortal.PortalType.Opening || this.portalType == BaseSpatialAudioPortal.PortalType.Window) && this.state == BaseSpatialAudioPortal.PortalState.Closed)
			{
				this.method_3(false);
			}
			else
			{
				this.SetPortalOpen(false);
			}
			this.method_0();
			this.method_2();
			this.OnAwake();
			this.Init().HandleExceptions();
		}

		// Token: 0x06005849 RID: 22601 RVA: 0x001B30F8 File Offset: 0x001B12F8
		public virtual void Subscribe()
		{
		}

		// Token: 0x0600584A RID: 22602 RVA: 0x001B30FA File Offset: 0x001B12FA
		public virtual void OnAwake()
		{
			this.Subscribe();
		}

		// Token: 0x0600584B RID: 22603 RVA: 0x001B3102 File Offset: 0x001B1302
		public virtual Task Init()
		{
			this.SyncState();
			return Task.CompletedTask;
		}

		// Token: 0x0600584C RID: 22604 RVA: 0x001B310F File Offset: 0x001B130F
		public virtual void SyncState()
		{
		}

		// Token: 0x0600584D RID: 22605 RVA: 0x001B3111 File Offset: 0x001B1311
		public bool IsPositionIdentical(Vector3 interactiveObjectPosition)
		{
			return Vector3.Distance(interactiveObjectPosition, base.transform.position) < 15f;
		}

		// Token: 0x0600584E RID: 22606 RVA: 0x001B312B File Offset: 0x001B132B
		public void method_0()
		{
			this.portalName = (string.IsNullOrEmpty(this.portalName) ? base.gameObject.name : this.portalName);
		}

		// Token: 0x0600584F RID: 22607 RVA: 0x001B3153 File Offset: 0x001B1353
		public void method_1(BaseSpatialAudioPortal.PortalState newState)
		{
			if (this._prevFinalState != newState && (newState == BaseSpatialAudioPortal.PortalState.Closed || newState == BaseSpatialAudioPortal.PortalState.Open))
			{
				GlobalEventHandlerClass.CreateEvent<GClass3568>().Invoke(this.ID, newState, this.PortalClosureLevel, this.Depth, this.traversalMaxCost);
				this._prevFinalState = newState;
			}
		}

		// Token: 0x06005850 RID: 22608 RVA: 0x003E6AA0 File Offset: 0x003E4CA0
		public void method_2()
		{
			MeshRenderer component = base.GetComponent<MeshRenderer>();
			if (component)
			{
				component.enabled = false;
			}
		}

		// Token: 0x06005851 RID: 22609 RVA: 0x001B318F File Offset: 0x001B138F
		public void SetPortalStatus(BaseSpatialAudioPortal.PortalState requiredState, bool allowFade)
		{
			if (requiredState == BaseSpatialAudioPortal.PortalState.Open)
			{
				this.SetPortalOpen(allowFade);
				return;
			}
			this.method_3(allowFade);
		}

		// Token: 0x06005852 RID: 22610 RVA: 0x003E6AC4 File Offset: 0x003E4CC4
		public void method_3(bool allowFade)
		{
			this.State = BaseSpatialAudioPortal.PortalState.InProgressClose;
			float duration = allowFade ? this.closeFadeTime : 0f;
			this.method_6();
			this._interactionCoroutine = base.StartCoroutine(this.method_5(this.PortalClosureLevel, duration));
		}

		// Token: 0x06005853 RID: 22611 RVA: 0x003E6B08 File Offset: 0x003E4D08
		public void SetPortalOpen(bool allowFade)
		{
			this.State = BaseSpatialAudioPortal.PortalState.InProgressOpen;
			float duration = allowFade ? this.openFadeTime : 0f;
			this.method_6();
			this._interactionCoroutine = base.StartCoroutine(this.method_4(this.PortalClosureLevel, duration));
		}

		// Token: 0x06005854 RID: 22612 RVA: 0x001B31A3 File Offset: 0x001B13A3
		public void SetConnectedRoom(SpatialAudioRoom room)
		{
			if (room == null)
			{
				return;
			}
			if (this._connectedRooms.Contains(room))
			{
				return;
			}
			if (this._connectedRooms.Count >= 2)
			{
				return;
			}
			this._connectedRooms.Add(room);
		}

		// Token: 0x06005855 RID: 22613 RVA: 0x001B31D3 File Offset: 0x001B13D3
		public List<SpatialAudioRoom> GetConnectedRooms()
		{
			return this._connectedRooms;
		}

		// Token: 0x06005856 RID: 22614 RVA: 0x001B31DB File Offset: 0x001B13DB
		public IEnumerator method_4(float start, float duration)
		{
			duration = this.PortalClosureLevel * duration;
			float num = 0f;
			this._inProgressOpen = true;
			this._inProgressClose = false;
			while (num < duration && !this._inProgressClose)
			{
				num += Time.deltaTime;
				float time = Mathf.Clamp01(num / duration);
				float num2 = this.openEnvelope.Evaluate(time);
				num2 = Mathf.Clamp01(num2);
				this.PortalClosureLevel = start - start * num2;
				yield return null;
			}
			if (!this._inProgressClose)
			{
				this.PortalClosureLevel = 0f;
			}
			this._inProgressOpen = false;
			this.State = BaseSpatialAudioPortal.PortalState.Open;
			yield break;
		}

		// Token: 0x06005857 RID: 22615 RVA: 0x001B31F8 File Offset: 0x001B13F8
		public IEnumerator method_5(float start, float duration)
		{
			duration = (1f - this.PortalClosureLevel) * duration;
			float num = 0f;
			this._inProgressClose = true;
			this._inProgressOpen = false;
			while (num < duration && !this._inProgressOpen)
			{
				num += Time.deltaTime;
				float time = Mathf.Clamp01(num / duration);
				float num2 = this.closeEnvelope.Evaluate(time);
				num2 = Mathf.Clamp01(num2);
				float num3 = 1f - start;
				this.PortalClosureLevel = start + num3 * num2;
				yield return null;
			}
			if (!this._inProgressOpen)
			{
				this.PortalClosureLevel = Mathf.Lerp(1f, 0.1f, this._transmission);
			}
			this._inProgressClose = false;
			this.State = BaseSpatialAudioPortal.PortalState.Closed;
			yield break;
		}

		// Token: 0x06005858 RID: 22616 RVA: 0x001B3215 File Offset: 0x001B1415
		public void OnDestroy()
		{
			this.Unsubscribe();
			this.method_6();
		}

		// Token: 0x06005859 RID: 22617 RVA: 0x001B3223 File Offset: 0x001B1423
		public virtual void Unsubscribe()
		{
		}

		// Token: 0x0600585A RID: 22618 RVA: 0x001B3225 File Offset: 0x001B1425
		public void method_6()
		{
			if (this._interactionCoroutine == null)
			{
				return;
			}
			base.StopCoroutine(this._interactionCoroutine);
			this._interactionCoroutine = null;
		}

		// Token: 0x0600585B RID: 22619 RVA: 0x001B3243 File Offset: 0x001B1443
		public Vector3 Center()
		{
			return base.transform.position;
		}

		// Token: 0x0600585C RID: 22620 RVA: 0x001B3250 File Offset: 0x001B1450
		public bool IsOpen()
		{
			return this.state == BaseSpatialAudioPortal.PortalState.Open;
		}

		// Token: 0x0600585D RID: 22621 RVA: 0x003E6B4C File Offset: 0x003E4D4C
		public float GetPortalArea()
		{
			Vector2 portalSize = this.GetPortalSize();
			return portalSize.x * portalSize.y;
		}

		// Token: 0x0600585E RID: 22622 RVA: 0x003E6B70 File Offset: 0x003E4D70
		public Vector2 GetPortalSize()
		{
			Vector3 vector = Vector3.Scale(this.portalCollider.size, base.transform.localScale);
			return new Vector2(vector.x, vector.y);
		}

		// Token: 0x0600585F RID: 22623 RVA: 0x003E6BAC File Offset: 0x003E4DAC
		public float2 GetPortalHalfSize()
		{
			Vector2 portalSize = this.GetPortalSize();
			return new float2(portalSize.x, portalSize.y) * 0.5f;
		}

		// Token: 0x06005860 RID: 22624 RVA: 0x003E6BDC File Offset: 0x003E4DDC
		public BaseSpatialAudioPortal()
		{
		}

		// Token: 0x04004D4B RID: 19787
		private const byte CONNECTED_ROOMS_COUNT = 2;

		// Token: 0x04004D4C RID: 19788
		private const float MAX_ALLOWED_POSITION_OFFSET = 15f;

		// Token: 0x04004D4D RID: 19789
		[Tooltip("The level of portal transmission, 1 - full transmission like open portal, 0 - min transmission, like wall")]
		[Range(0f, 1f)]
		[SerializeField]
		private float _transmission;

		// Token: 0x04004D4E RID: 19790
		[Tooltip("Represent portal depth, it's affected for outdoor ambient audible")]
		public float Depth = 3f;

		// Token: 0x04004D4F RID: 19791
		[Tooltip("Optionally give the portal a unique name for more informative debug messages.")]
		public string portalName;

		// Token: 0x04004D50 RID: 19792
		[Tooltip("this function is used to try to adjust the size of the portal to the surrounding geometry")]
		public bool FitToGeometry;

		// Token: 0x04004D51 RID: 19793
		[Tooltip("experimental function to try to automatically set rotations for the portal")]
		public bool AutoRotate;

		// Token: 0x04004D52 RID: 19794
		public BaseSpatialAudioPortal.PortalType portalType;

		// Token: 0x04004D53 RID: 19795
		public BaseSpatialAudioPortal.PortalState state;

		// Token: 0x04004D54 RID: 19796
		public BoxCollider portalCollider;

		// Token: 0x04004D55 RID: 19797
		[Range(0f, 1f)]
		public float traversalMaxCost;

		// Token: 0x04004D56 RID: 19798
		public bool ToOutdoor;

		// Token: 0x04004D57 RID: 19799
		public AnimationCurve openEnvelope = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x04004D58 RID: 19800
		public AnimationCurve closeEnvelope = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x04004D59 RID: 19801
		[Range(0f, 10f)]
		public float openFadeTime = 0.1f;

		// Token: 0x04004D5A RID: 19802
		[Range(0f, 10f)]
		public float closeFadeTime = 0.1f;

		// Token: 0x04004D5B RID: 19803
		[SerializeField]
		private short _iD;

		// Token: 0x04004D5C RID: 19804
		[SerializeField]
		private List<SpatialAudioRoom> _connectedRooms = new List<SpatialAudioRoom>(2);

		// Token: 0x04004D5D RID: 19805
		private bool _inProgressOpen;

		// Token: 0x04004D5E RID: 19806
		private bool _inProgressClose;

		// Token: 0x04004D5F RID: 19807
		private Coroutine _interactionCoroutine;

		// Token: 0x04004D60 RID: 19808
		private BaseSpatialAudioPortal.PortalState _prevFinalState;

		// Token: 0x020026A7 RID: 9895
		[Serializable]
		public enum PortalType
		{
			// Token: 0x0400E1A4 RID: 57764
			Opening,
			// Token: 0x0400E1A5 RID: 57765
			Static,
			// Token: 0x0400E1A6 RID: 57766
			Window
		}

		// Token: 0x020026A8 RID: 9896
		[Serializable]
		public enum PortalState : byte
		{
			// Token: 0x0400E1A8 RID: 57768
			Open,
			// Token: 0x0400E1A9 RID: 57769
			Closed,
			// Token: 0x0400E1AA RID: 57770
			InProgressOpen,
			// Token: 0x0400E1AB RID: 57771
			InProgressClose
		}
	}
}
