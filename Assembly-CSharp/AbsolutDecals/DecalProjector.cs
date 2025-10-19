using System;
using System.Collections;
using EFT.Ballistics;
using UnityEngine;

namespace AbsolutDecals
{
	// Token: 0x020009BF RID: 2495
	[ExecuteInEditMode]
	public class DecalProjector : MonoBehaviour
	{
		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x0600519F RID: 20895 RVA: 0x001AE886 File Offset: 0x001ACA86
		// (set) Token: 0x060051A0 RID: 20896 RVA: 0x001AE88E File Offset: 0x001ACA8E
		public bool DontBakeInEditor { get; set; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060051A1 RID: 20897 RVA: 0x001AE897 File Offset: 0x001ACA97
		// (set) Token: 0x060051A2 RID: 20898 RVA: 0x001AE89F File Offset: 0x001ACA9F
		public Transform Transform { get; set; }

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060051A4 RID: 20900 RVA: 0x001AE8B1 File Offset: 0x001ACAB1
		// (set) Token: 0x060051A3 RID: 20899 RVA: 0x001AE8A8 File Offset: 0x001ACAA8
		public DecalProjector.ProjectionDirections ProjectionDirection
		{
			get
			{
				return this._projectionDirection;
			}
			set
			{
				this._projectionDirection = value;
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060051A6 RID: 20902 RVA: 0x001AE8C2 File Offset: 0x001ACAC2
		// (set) Token: 0x060051A5 RID: 20901 RVA: 0x001AE8B9 File Offset: 0x001ACAB9
		public bool BakedInReusableMesh
		{
			get
			{
				return this._bakeToReusableMesh;
			}
			set
			{
				this._bakeToReusableMesh = value;
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060051A7 RID: 20903 RVA: 0x001AE8CA File Offset: 0x001ACACA
		public Vector3 ProjectionDirectionVector
		{
			get
			{
				return -this.Transform.up;
			}
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060051A8 RID: 20904 RVA: 0x001AE8DC File Offset: 0x001ACADC
		public Vector3 ProjectionDirectionVectorLocal
		{
			get
			{
				return -Vector3.up;
			}
		}

		// Token: 0x060051A9 RID: 20905 RVA: 0x003CC878 File Offset: 0x003CAA78
		public void Update()
		{
			if (Application.isPlaying)
			{
				return;
			}
			if (this.CurrentState != DecalProjector.ProjectorState.Unbaked)
			{
				if (this.CurrentState != DecalProjector.ProjectorState.BakedInProjectorSpace)
				{
					this.Transform.position = this._bakedPosition;
				}
				return;
			}
			if (this._updateOnlyWhenChange)
			{
				if ((this._prevPosition - this.Transform.position).sqrMagnitude < Mathf.Epsilon && (this._prevRotation - this.Transform.eulerAngles).sqrMagnitude < Mathf.Epsilon)
				{
					return;
				}
				this._prevPosition = this.Transform.position;
				this._prevRotation = this.Transform.eulerAngles;
			}
			DecalMeshClass decalMesh = MonoBehaviourSingleton<DecalSystem>.Instance.GetDecalMesh(this, this.ShowSelf);
			if (this.ShowSelf && this._meshFilter != null && decalMesh != null)
			{
				this._meshFilter.sharedMesh = decalMesh.ToMesh();
				this._meshRenderer.enabled = true;
				return;
			}
			if (this.ShowSelf && this._meshFilter != null && decalMesh == null)
			{
				this._meshRenderer.enabled = false;
			}
		}

		// Token: 0x060051AA RID: 20906 RVA: 0x003CC994 File Offset: 0x003CAB94
		public void DrawGizmo(bool selected)
		{
			Color color = new Color(0f, 0.5f, 1f, 1f);
			if (this.CurrentState == DecalProjector.ProjectorState.BakedToCommonMesh)
			{
				if (this._bakeToReusableMesh)
				{
					color = new Color(0f, 1f, 0.8f, 1f);
				}
				else
				{
					color = new Color(0f, 1f, 0f, 1f);
				}
			}
			if (this.CurrentState == DecalProjector.ProjectorState.BakedToUniqueMesh)
			{
				color = new Color(1f, 1f, 0f, 1f);
			}
			if (this.CurrentState == DecalProjector.ProjectorState.BakedInProjectorSpace)
			{
				color = new Color(0.3f, 0f, 0.7f, 1f);
			}
			if (!Application.isPlaying && this.DontBakeInEditor)
			{
				color = new Color(0.7f, 0f, 0f);
			}
			color.a = (selected ? 0.3f : 0.1f);
			Gizmos.color = color;
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
			color.a = (selected ? 0.5f : 0.2f);
			Gizmos.color = color;
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		}

		// Token: 0x060051AB RID: 20907 RVA: 0x003CCAD8 File Offset: 0x003CACD8
		public void Start()
		{
			this.Transform = base.transform;
			MonoBehaviourSingleton<DecalSystem>.Instance.RegisterProjector(this);
			DecalSystem.CallProjectors = (Action)Delegate.Combine(DecalSystem.CallProjectors, new Action(delegate()
			{
				MonoBehaviourSingleton<DecalSystem>.Instance.RegisterProjector(this);
			}));
			if (this.CurrentState != DecalProjector.ProjectorState.Unbaked)
			{
				MonoBehaviourSingleton<DecalSystem>.Instance.UnbakeDecal(this);
				this.ResetState();
			}
			if (this.ShowSelf)
			{
				this.InitializeMesh();
			}
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x003CCB44 File Offset: 0x003CAD44
		public void InitializeMesh()
		{
			if (base.gameObject.GetComponent<MeshRenderer>() != null)
			{
				this._meshRenderer = base.gameObject.GetComponent<MeshRenderer>();
				this._meshFilter = base.gameObject.GetComponent<MeshFilter>();
			}
			else
			{
				this._meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
				this._meshFilter = base.gameObject.AddComponent<MeshFilter>();
			}
			this._meshRenderer.sharedMaterial = this.Decal.DecalMaterial;
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x001AE8E8 File Offset: 0x001ACAE8
		public void OnDrawGizmos()
		{
			this.DrawGizmo(false);
		}

		// Token: 0x060051AE RID: 20910 RVA: 0x001AE8F1 File Offset: 0x001ACAF1
		public void OnDrawGizmosSelected()
		{
			this.DrawGizmo(true);
		}

		// Token: 0x060051AF RID: 20911 RVA: 0x001AE8FA File Offset: 0x001ACAFA
		public void OnDestroy()
		{
			if (MonoBehaviourSingleton<DecalSystem>.Instance != null)
			{
				this.UnbakeFromMesh();
				MonoBehaviourSingleton<DecalSystem>.Instance.UnregisterProjector(this, true);
			}
			this.ResetState();
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x003CCBC0 File Offset: 0x003CADC0
		public void BakeToMesh()
		{
			if (this.CurrentState != DecalProjector.ProjectorState.Unbaked)
			{
				return;
			}
			DecalSystem.BakeResult bakeResult = MonoBehaviourSingleton<DecalSystem>.Instance.BakeDecal(this, this._bakeToReusableMesh);
			if (bakeResult != DecalSystem.BakeResult.Unsuccess)
			{
				if (bakeResult != DecalSystem.BakeResult.BakedToSkinnedMesh)
				{
					this.CurrentState = DecalProjector.ProjectorState.BakedToCommonMesh;
					this._bakedPosition = this.Transform.position;
					if (this._meshRenderer != null)
					{
						this._meshRenderer.enabled = false;
					}
					return;
				}
			}
			if (Application.isPlaying)
			{
				base.gameObject.SetActive(false);
			}
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x003CCC38 File Offset: 0x003CAE38
		public void BakeToUniqueMesh(bool inProjectorSpace = false)
		{
			if (this.CurrentState != DecalProjector.ProjectorState.Unbaked)
			{
				return;
			}
			if (!inProjectorSpace)
			{
				if (!MonoBehaviourSingleton<DecalSystem>.Instance.BakeUniqueDecal(this))
				{
					return;
				}
				this._bakedPosition = this.Transform.position;
				this.CurrentState = DecalProjector.ProjectorState.BakedToUniqueMesh;
				if (this._meshRenderer != null)
				{
					this._meshRenderer.enabled = false;
				}
				return;
			}
			else
			{
				DecalMeshClass decalMesh = MonoBehaviourSingleton<DecalSystem>.Instance.GetDecalMesh(this, true);
				if (decalMesh != null && decalMesh.IsSkinned)
				{
					MonoBehaviourSingleton<DecalSystem>.Instance.BakeToSkinnedMesh(decalMesh, this);
					this.CurrentState = DecalProjector.ProjectorState.BakedInProjectorSpace;
					return;
				}
				if (this._meshFilter == null || this._meshRenderer == null)
				{
					this.InitializeMesh();
				}
				if (this._meshFilter == null)
				{
					return;
				}
				if (decalMesh == null)
				{
					return;
				}
				this._meshFilter.mesh = decalMesh.ToMesh();
				this.CurrentState = DecalProjector.ProjectorState.BakedInProjectorSpace;
				this._bakedPosition = this.Transform.position;
				return;
			}
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x001AE921 File Offset: 0x001ACB21
		public void ResetState()
		{
			this.CurrentState = DecalProjector.ProjectorState.Unbaked;
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x001AE92A File Offset: 0x001ACB2A
		public void UnbakeFromMesh()
		{
			if (this.CurrentState == DecalProjector.ProjectorState.Unbaked)
			{
				return;
			}
			MonoBehaviourSingleton<DecalSystem>.Instance.UnbakeDecal(this);
			this.CurrentState = DecalProjector.ProjectorState.Unbaked;
			if (this._meshRenderer != null)
			{
				this._meshRenderer.enabled = true;
			}
		}

		// Token: 0x060051B4 RID: 20916 RVA: 0x003CCD20 File Offset: 0x003CAF20
		public static void CreateAndBakeProjector(EftBulletClass hit)
		{
			if (DecalProjector._locked)
			{
				return;
			}
			if (MonoBehaviourSingleton<DecalSystem>.Instance == null)
			{
				return;
			}
			DecalSystem.SingleDecal decal = MonoBehaviourSingleton<DecalSystem>.Instance.GetDecal(hit.HittedBallisticCollider.TypeOfMaterial);
			DecalProjector.BakeDecal(hit, decal);
			if (hit.HittedBallisticCollider.TypeOfMaterial == MaterialType.Body)
			{
				LayerMask mask = 1 << LayerMask.NameToLayer("HighPolyCollider");
				RaycastHit hit2;
				if (Physics.Raycast(hit.HitPoint, hit.Direction, out hit2, 3f, mask))
				{
					DecalProjector.DrawBloodOnWall(hit2);
				}
			}
			DecalProjector._locked = true;
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x003CCDB0 File Offset: 0x003CAFB0
		public static void DrawBloodOnWall(RaycastHit hit)
		{
			DecalSystem.SingleDecal bloodOnWallsMaterial = MonoBehaviourSingleton<DecalSystem>.Instance.BloodOnWallsMaterial;
			DecalProjector.BakeDecal(hit.point, hit.normal, hit.collider, bloodOnWallsMaterial);
		}

		// Token: 0x060051B6 RID: 20918 RVA: 0x003CCDE4 File Offset: 0x003CAFE4
		public static void BakeDecal(Vector3 hitPoint, Vector3 hitNormal, Collider hitCollider, DecalSystem.SingleDecal decal)
		{
			bool flag = true;
			if (hitCollider != null)
			{
				flag = hitCollider.gameObject.isStatic;
			}
			Material decalMaterial = decal.DecalMaterial;
			GameObject gameObject = new GameObject("Projector" + decalMaterial.name + DecalProjector._index.ToString());
			DecalProjector._index++;
			gameObject.transform.position = hitPoint;
			gameObject.transform.up = hitNormal;
			gameObject.transform.localScale = decal.GetScale();
			if (decal.CanRotate)
			{
				gameObject.transform.Rotate(Vector3.up * UnityEngine.Random.Range(0f, 360f), Space.Self);
			}
			if (flag)
			{
				gameObject.transform.parent = MonoBehaviourSingleton<DecalSystem>.Instance.ProjectorsParent.transform;
			}
			else
			{
				gameObject.transform.parent = hitCollider.transform;
			}
			DecalProjector decalProjector = gameObject.AddComponent<DecalProjector>();
			decalProjector.ShowSelf = false;
			decalProjector.BakedInReusableMesh = true;
			decalProjector.ProjectionDirection = DecalProjector.ProjectionDirections.NegativeY;
			decalProjector.Decal = decal;
			decalProjector.Start();
			decalProjector.BakeDelayed(flag);
		}

		// Token: 0x060051B7 RID: 20919 RVA: 0x001AE961 File Offset: 0x001ACB61
		public static void BakeDecal(EftBulletClass hit, DecalSystem.SingleDecal decal)
		{
			DecalProjector.BakeDecal(hit.HitPoint, hit.HitNormal, hit.HitCollider, decal);
		}

		// Token: 0x060051B8 RID: 20920 RVA: 0x001AE97B File Offset: 0x001ACB7B
		public void BakeDelayed(bool isStatic)
		{
			base.StartCoroutine(this.WaitAndBake(isStatic));
			base.Invoke("Unlock", 0.1f);
		}

		// Token: 0x060051B9 RID: 20921 RVA: 0x001AE99B File Offset: 0x001ACB9B
		public void Unlock()
		{
			DecalProjector._locked = false;
		}

		// Token: 0x060051BA RID: 20922 RVA: 0x001AE9A3 File Offset: 0x001ACBA3
		public IEnumerator WaitAndBake(bool isStaic)
		{
			DecalProjector.<WaitAndBake>d__48 <WaitAndBake>d__ = new DecalProjector.<WaitAndBake>d__48(0);
			<WaitAndBake>d__.decalProjector_0 = this;
			<WaitAndBake>d__.isStaic = isStaic;
			return <WaitAndBake>d__;
		}

		// Token: 0x0400481D RID: 18461
		[SerializeField]
		public DecalSystem.SingleDecal Decal;

		// Token: 0x0400481E RID: 18462
		private DecalProjector.ProjectionDirections _projectionDirection = DecalProjector.ProjectionDirections.NegativeY;

		// Token: 0x0400481F RID: 18463
		[SerializeField]
		public bool ShowSelf = true;

		// Token: 0x04004820 RID: 18464
		[SerializeField]
		private bool _updateOnlyWhenChange = true;

		// Token: 0x04004821 RID: 18465
		[SerializeField]
		private bool _bakeToReusableMesh;

		// Token: 0x04004823 RID: 18467
		private Vector3 _bakedPosition;

		// Token: 0x04004824 RID: 18468
		private MeshRenderer _meshRenderer;

		// Token: 0x04004825 RID: 18469
		private MeshFilter _meshFilter;

		// Token: 0x04004826 RID: 18470
		private Vector3 _prevPosition;

		// Token: 0x04004827 RID: 18471
		private Vector3 _prevRotation;

		// Token: 0x04004829 RID: 18473
		[HideInInspector]
		public DecalProjector.ProjectorState CurrentState;

		// Token: 0x0400482A RID: 18474
		private static int _index;

		// Token: 0x0400482B RID: 18475
		private static bool _locked;

		// Token: 0x02002614 RID: 9748
		[Serializable]
		public enum ProjectionDirections
		{
			// Token: 0x0400DF4B RID: 57163
			PositiveX,
			// Token: 0x0400DF4C RID: 57164
			NegativeX,
			// Token: 0x0400DF4D RID: 57165
			PositiveY,
			// Token: 0x0400DF4E RID: 57166
			NegativeY,
			// Token: 0x0400DF4F RID: 57167
			PositiveZ,
			// Token: 0x0400DF50 RID: 57168
			NegativeZ
		}

		// Token: 0x02002615 RID: 9749
		public enum ProjectorState
		{
			// Token: 0x0400DF52 RID: 57170
			Unbaked,
			// Token: 0x0400DF53 RID: 57171
			BakedToUniqueMesh,
			// Token: 0x0400DF54 RID: 57172
			BakedToCommonMesh,
			// Token: 0x0400DF55 RID: 57173
			BakedInProjectorSpace,
			// Token: 0x0400DF56 RID: 57174
			WaitingForSaveOnDisc
		}
	}
}
