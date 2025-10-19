using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BE9 RID: 3049
	[RequireComponent(typeof(PerfectCullingLightGroupPreProcess))]
	public class LightVolumeSettings : MonoBehaviour
	{
		// Token: 0x06005ECA RID: 24266 RVA: 0x001B75D8 File Offset: 0x001B57D8
		public static LightVolumeSettings Get(CullingObject cullingObject)
		{
			return cullingObject.transform.root.GetComponent<LightVolumeSettings>();
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06005ECB RID: 24267 RVA: 0x001B75EA File Offset: 0x001B57EA
		public IReadOnlyCollection<LightVolumeSettings.LightSettings> LightBakeParameters
		{
			get
			{
				return this._lightParameters;
			}
		}

		// Token: 0x06005ECC RID: 24268 RVA: 0x003FB1D4 File Offset: 0x003F93D4
		public LightVolumeSettings.LightSettings GetLightSettings(CullingObject light)
		{
			LightVolumeSettings.Class840 @class = new LightVolumeSettings.Class840();
			@class.light = light;
			LightVolumeSettings.LightSettings lightSettings = this._lightParameters.Find(new Predicate<LightVolumeSettings.LightSettings>(@class.method_0));
			if (lightSettings == null)
			{
				lightSettings = new LightVolumeSettings.LightSettings();
				lightSettings.LightObject = @class.light;
				lightSettings.Rotation = Quaternion.identity;
				lightSettings.MeshQuality = LightMeshQuality.Medium;
				lightSettings.RangeModifier = 1f;
				lightSettings.SpotAngleModifier = 1f;
				lightSettings.RaycastMask = this._raycastMask;
				this._lightParameters.Add(lightSettings);
			}
			return lightSettings;
		}

		// Token: 0x040053CC RID: 21452
		public const int DEFAULT_VOLUME_MESH_RAYCAST_MASK = 264192;

		// Token: 0x040053CD RID: 21453
		[SerializeField]
		private LayerMask _raycastMask = 264192;

		// Token: 0x040053CE RID: 21454
		[SerializeField]
		private List<LightVolumeSettings.LightSettings> _lightParameters = new List<LightVolumeSettings.LightSettings>();

		// Token: 0x020026F7 RID: 9975
		[Serializable]
		public class LightSettings
		{
			// Token: 0x0400E2AE RID: 58030
			public CullingObject LightObject;

			// Token: 0x0400E2AF RID: 58031
			public Vector3 Offset;

			// Token: 0x0400E2B0 RID: 58032
			public Quaternion Rotation;

			// Token: 0x0400E2B1 RID: 58033
			public LightMeshQuality MeshQuality;

			// Token: 0x0400E2B2 RID: 58034
			public float RangeModifier;

			// Token: 0x0400E2B3 RID: 58035
			public float CollisionMargin;

			// Token: 0x0400E2B4 RID: 58036
			public float SpotAngleModifier;

			// Token: 0x0400E2B5 RID: 58037
			public LayerMask RaycastMask = 264192;

			// Token: 0x0400E2B6 RID: 58038
			public LightVolumeSettings.SerializedMesh SerializedLightVolumeMesh;
		}

		// Token: 0x020026F8 RID: 9976
		[Serializable]
		public class SerializedMesh
		{
			// Token: 0x06011B06 RID: 72454 RVA: 0x002381AA File Offset: 0x002363AA
			public Mesh CreateMesh()
			{
				Mesh mesh = new Mesh();
				mesh.vertices = this.Vertices;
				mesh.triangles = this.Triangles;
				mesh.RecalculateNormals();
				mesh.RecalculateBounds();
				return mesh;
			}

			// Token: 0x0400E2B7 RID: 58039
			public Vector3[] Vertices;

			// Token: 0x0400E2B8 RID: 58040
			public int[] Triangles;
		}

		// Token: 0x020026F9 RID: 9977
		[CompilerGenerated]
		public class Class840
		{
			// Token: 0x06011B09 RID: 72457 RVA: 0x002381E5 File Offset: 0x002363E5
			public bool method_0(LightVolumeSettings.LightSettings x)
			{
				return x.LightObject == this.light;
			}

			// Token: 0x0400E2B9 RID: 58041
			public CullingObject light;
		}
	}
}
