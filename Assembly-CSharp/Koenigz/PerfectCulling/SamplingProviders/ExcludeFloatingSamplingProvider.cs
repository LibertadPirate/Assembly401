using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.SamplingProviders
{
	// Token: 0x02000BD3 RID: 3027
	[RequireComponent(typeof(PerfectCullingBakingBehaviour))]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	public class ExcludeFloatingSamplingProvider : SamplingProviderBase
	{
		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06005E5D RID: 24157 RVA: 0x001B711C File Offset: 0x001B531C
		public LayerMask CollisionMask
		{
			get
			{
				return this.layerMask;
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06005E5E RID: 24158 RVA: 0x001B7124 File Offset: 0x001B5324
		// (set) Token: 0x06005E5F RID: 24159 RVA: 0x001B712C File Offset: 0x001B532C
		public bool UseTerrainVerticalCheck
		{
			get
			{
				return this.terrainVerticalCheck;
			}
			set
			{
				this.terrainVerticalCheck = value;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06005E60 RID: 24160 RVA: 0x003F9334 File Offset: 0x003F7534
		public override string Name
		{
			get
			{
				return "ExcludeFloatingSamplingProvider" + string.Format(": Mask: {0}, Distance: {1}", this.layerMask.value.ToString(), this.boxSize);
			}
		}

		// Token: 0x06005E61 RID: 24161 RVA: 0x001B7135 File Offset: 0x001B5335
		public override void InitializeSamplingProvider()
		{
			this.terrainCollider_0 = UnityEngine.Object.FindObjectsOfType<TerrainCollider>();
		}

		// Token: 0x06005E62 RID: 24162 RVA: 0x001B7142 File Offset: 0x001B5342
		public void OnValidate()
		{
			this.boxSize = new Vector3(this.areaSize, this.playerHeight, this.areaSize);
		}

		// Token: 0x06005E63 RID: 24163 RVA: 0x003F9374 File Offset: 0x003F7574
		public override bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
		{
			if (this.terrainVerticalCheck)
			{
				foreach (TerrainCollider collider in this.terrainCollider_0)
				{
					Vector3 vector = pos + Vector3.up * 400f;
					RaycastHit raycastHit;
					if (collider.Raycast(new Ray(vector, -Vector3.up), out raycastHit, 400f) && raycastHit.distance < (pos - vector).magnitude)
					{
						return false;
					}
				}
			}
			RaycastHit raycastHit2;
			return (this.nearSurfaceCheckRadius <= 0f || !Physics.CheckSphere(pos, this.nearSurfaceCheckRadius, this.layerMask.value, QueryTriggerInteraction.Ignore)) && (this._verticalVoidCheckDistance <= 0f || !Physics.Raycast(pos, -Vector3.up, out raycastHit2, this._verticalVoidCheckDistance, this.layerMask.value, QueryTriggerInteraction.Ignore) || !(raycastHit2.collider.gameObject.name == "TEMP_GROUND_COLIDER")) && Physics.CheckBox(pos, this.boxSize, Quaternion.identity, this.layerMask.value, QueryTriggerInteraction.Ignore);
		}

		// Token: 0x04005371 RID: 21361
		[Tooltip("Which layers will be used as colliders")]
		[SerializeField]
		private LayerMask layerMask = -1;

		// Token: 0x04005372 RID: 21362
		[Tooltip("Box XZ half size\nShould equal to max jump distance in horizontal plane from infinite height")]
		[SerializeField]
		private float areaSize = 6f;

		// Token: 0x04005373 RID: 21363
		[Tooltip("Player height")]
		[SerializeField]
		private float playerHeight = 3f;

		// Token: 0x04005374 RID: 21364
		[SerializeField]
		private bool terrainVerticalCheck;

		// Token: 0x04005375 RID: 21365
		[SerializeField]
		private float nearSurfaceCheckRadius;

		// Token: 0x04005376 RID: 21366
		[HideInInspector]
		[SerializeField]
		private Vector3 boxSize;

		// Token: 0x04005377 RID: 21367
		[SerializeField]
		private float _verticalVoidCheckDistance;

		// Token: 0x04005378 RID: 21368
		private TerrainCollider[] terrainCollider_0;

		// Token: 0x04005379 RID: 21369
		private const float float_0 = 400f;
	}
}
