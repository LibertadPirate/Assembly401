using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.CameraControl;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200079A RID: 1946
public class ScopePrefabCache : MonoBehaviour
{
	// Token: 0x17000A1C RID: 2588
	// (get) Token: 0x060040D2 RID: 16594 RVA: 0x001A2C19 File Offset: 0x001A0E19
	// (set) Token: 0x060040D3 RID: 16595 RVA: 0x001A2C21 File Offset: 0x001A0E21
	public bool HasOptics { get; set; }

	// Token: 0x17000A1D RID: 2589
	// (get) Token: 0x060040D4 RID: 16596 RVA: 0x001A2C2A File Offset: 0x001A0E2A
	public bool CurrentModHasOptics
	{
		get
		{
			return this._scopeModeInfos[this.CurrentModeId].OpticSight != null;
		}
	}

	// Token: 0x17000A1E RID: 2590
	// (get) Token: 0x060040D5 RID: 16597 RVA: 0x001A2C44 File Offset: 0x001A0E44
	public bool CurrentModIgnoreOpticsForCameraPlane
	{
		get
		{
			return this._scopeModeInfos[this.CurrentModeId].IgnoreOpticsForCameraPlane;
		}
	}

	// Token: 0x17000A1F RID: 2591
	// (get) Token: 0x060040D6 RID: 16598 RVA: 0x001A2C58 File Offset: 0x001A0E58
	public OpticSight CurrentModOpticSight
	{
		get
		{
			return this._scopeModeInfos[this.CurrentModeId].OpticSight;
		}
	}

	// Token: 0x060040D7 RID: 16599 RVA: 0x001A2C6C File Offset: 0x001A0E6C
	[CanBeNull]
	public OpticSight GetOpticSight(int index)
	{
		return this.GetScopeModeInfo(index).OpticSight;
	}

	// Token: 0x060040D8 RID: 16600 RVA: 0x001A2C7A File Offset: 0x001A0E7A
	public ScopePrefabCache.ScopeModeInfo GetScopeModeInfo(int index)
	{
		return this._scopeModeInfos[index];
	}

	// Token: 0x17000A20 RID: 2592
	// (get) Token: 0x060040D9 RID: 16601 RVA: 0x001A2C84 File Offset: 0x001A0E84
	// (set) Token: 0x060040DA RID: 16602 RVA: 0x001A2C8C File Offset: 0x001A0E8C
	public bool HasCollimators { get; set; }

	// Token: 0x17000A21 RID: 2593
	// (get) Token: 0x060040DB RID: 16603 RVA: 0x001A2C95 File Offset: 0x001A0E95
	public int ModesCount
	{
		get
		{
			return this._scopeModeInfos.Length;
		}
	}

	// Token: 0x17000A22 RID: 2594
	// (get) Token: 0x060040DC RID: 16604 RVA: 0x0036E164 File Offset: 0x0036C364
	public OpticSight FirstOptic
	{
		get
		{
			foreach (ScopePrefabCache.ScopeModeInfo scopeModeInfo in this._scopeModeInfos)
			{
				if (scopeModeInfo.OpticSight != null)
				{
					return scopeModeInfo.OpticSight;
				}
			}
			throw new Exception("ScopePrefabCache doesn't contain optic");
		}
	}

	// Token: 0x17000A23 RID: 2595
	// (get) Token: 0x060040DD RID: 16605 RVA: 0x0036E1AC File Offset: 0x0036C3AC
	public CollimatorSight FirstCollimator
	{
		get
		{
			foreach (ScopePrefabCache.ScopeModeInfo scopeModeInfo in this._scopeModeInfos)
			{
				if (scopeModeInfo.CollimatorSight != null)
				{
					return scopeModeInfo.CollimatorSight;
				}
			}
			throw new Exception("ScopePrefabCache doesn't contain collimator");
		}
	}

	// Token: 0x17000A24 RID: 2596
	// (get) Token: 0x060040DE RID: 16606 RVA: 0x001A2C9F File Offset: 0x001A0E9F
	public int CurrentModeId
	{
		get
		{
			return this.int_0;
		}
	}

	// Token: 0x060040DF RID: 16607 RVA: 0x0036E1F4 File Offset: 0x0036C3F4
	public void Awake()
	{
		this.HasOptics = this._scopeModeInfos.Any(new Func<ScopePrefabCache.ScopeModeInfo, bool>(ScopePrefabCache.Class564.class564_0.method_0));
		this.HasCollimators = this._scopeModeInfos.Any(new Func<ScopePrefabCache.ScopeModeInfo, bool>(ScopePrefabCache.Class564.class564_0.method_1));
	}

	// Token: 0x060040E0 RID: 16608 RVA: 0x0036E264 File Offset: 0x0036C464
	public void RotateToAngleByDistance(float distance)
	{
		float x;
		if (this.CanChangeAngleByDistance && this.WeaponScopeAxis != null && this.method_0(distance, out x))
		{
			Quaternion localRotation = this.WeaponScopeAxis.localRotation;
			this.WeaponScopeAxis.transform.localRotation = Quaternion.Euler(x, localRotation.y, localRotation.z);
		}
	}

	// Token: 0x060040E1 RID: 16609 RVA: 0x0036E2C0 File Offset: 0x0036C4C0
	public bool method_0(float distance, out float angle)
	{
		angle = 0f;
		if (this.AngleByRange == null)
		{
			return false;
		}
		foreach (ScopePrefabCache.DistaneAngle distaneAngle in this.AngleByRange)
		{
			if (distaneAngle.Distance == distance)
			{
				angle = distaneAngle.Angle;
				return true;
			}
		}
		return false;
	}

	// Token: 0x060040E2 RID: 16610 RVA: 0x0036E314 File Offset: 0x0036C514
	public bool IsOpticBone(Transform bone)
	{
		foreach (ScopePrefabCache.ScopeModeInfo scopeModeInfo in this._scopeModeInfos)
		{
			if (scopeModeInfo.OpticSight != null && scopeModeInfo.OpticSight.ScopeTransform == bone)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060040E3 RID: 16611 RVA: 0x0036E360 File Offset: 0x0036C560
	public void SetMode(int modeId)
	{
		if (this._scopeModeInfos.Length < 2)
		{
			return;
		}
		if (modeId < 0 || modeId >= this._scopeModeInfos.Length)
		{
			Debug.LogErrorFormat(this, "Attempting to enable mode '{0}', '{1}'", new object[]
			{
				modeId,
				this
			});
			return;
		}
		if (this.CurrentModeId == modeId)
		{
			return;
		}
		if (this.CurrentModeId >= 0)
		{
			this._scopeModeInfos[this.CurrentModeId].ModeGameObject.SetActive(false);
		}
		this.int_0 = modeId;
		this._scopeModeInfos[this.CurrentModeId].ModeGameObject.SetActive(true);
	}

	// Token: 0x060040E4 RID: 16612 RVA: 0x0036E3F4 File Offset: 0x0036C5F4
	public void LookAt(Vector3 point, Vector3 worldUp)
	{
		for (int i = 0; i < this._scopeModeInfos.Length; i++)
		{
			ScopePrefabCache.ScopeModeInfo scopeModeInfo = this._scopeModeInfos[i];
			if (scopeModeInfo.CollimatorSight != null)
			{
				scopeModeInfo.CollimatorSight.LookAt(point, worldUp);
			}
			if (scopeModeInfo.OpticSight != null)
			{
				scopeModeInfo.OpticSight.LookAt(point, worldUp);
			}
		}
	}

	// Token: 0x060040E5 RID: 16613 RVA: 0x0036E454 File Offset: 0x0036C654
	public void LookAtCollimatorOnly(Vector3 point, Vector3 worldUp)
	{
		for (int i = 0; i < this._scopeModeInfos.Length; i++)
		{
			ScopePrefabCache.ScopeModeInfo scopeModeInfo = this._scopeModeInfos[i];
			if (scopeModeInfo.CollimatorSight != null)
			{
				scopeModeInfo.CollimatorSight.LookAt(point, worldUp);
			}
		}
	}

	// Token: 0x060040E6 RID: 16614 RVA: 0x001A2CA7 File Offset: 0x001A0EA7
	public Transform GetLensCenter()
	{
		return this.FirstCollimator.transform;
	}

	// Token: 0x060040E7 RID: 16615 RVA: 0x001A2CB4 File Offset: 0x001A0EB4
	public Vector3 GetLocalCollimatorCameraTarget(Vector3 worldCameraTarget)
	{
		return this.FirstCollimator.transform.InverseTransformPoint(worldCameraTarget);
	}

	// Token: 0x060040E8 RID: 16616 RVA: 0x001A2CC7 File Offset: 0x001A0EC7
	public Vector3 GetLocalOpticCameraTarget(Vector3 worldCameraTarget)
	{
		return this.FirstOptic.transform.InverseTransformPoint(worldCameraTarget);
	}

	// Token: 0x060040E9 RID: 16617 RVA: 0x001A2CDA File Offset: 0x001A0EDA
	public Vector3 GetLensTransformForward()
	{
		return this.FirstCollimator.transform.forward;
	}

	// Token: 0x060040EA RID: 16618 RVA: 0x001A2CEC File Offset: 0x001A0EEC
	public Vector3 GetCollimatorWorldCameraPosition(Vector3 localCameraTarget)
	{
		return this._scopeModeInfos[0].CollimatorSight.transform.TransformPoint(localCameraTarget);
	}

	// Token: 0x060040EB RID: 16619 RVA: 0x001A2D06 File Offset: 0x001A0F06
	public Vector3 GetOpticsWorldCameraPosition(Vector3 localCameraTarget)
	{
		return this.FirstOptic.transform.TransformPoint(localCameraTarget);
	}

	// Token: 0x060040EC RID: 16620 RVA: 0x001A2D19 File Offset: 0x001A0F19
	public float GetAnyOpticsDistanceToCamera()
	{
		if (this._scopeModeInfos[this.CurrentModeId].OpticSight != null)
		{
			return this._scopeModeInfos[this.CurrentModeId].OpticSight.DistanceToCamera;
		}
		return this.FirstOptic.DistanceToCamera;
	}

	// Token: 0x040034A6 RID: 13478
	[SerializeField]
	public bool CanChangeAngleByDistance;

	// Token: 0x040034A7 RID: 13479
	[SerializeField]
	public Transform WeaponScopeAxis;

	// Token: 0x040034A8 RID: 13480
	[SerializeField]
	public ScopePrefabCache.DistaneAngle[] AngleByRange;

	// Token: 0x040034A9 RID: 13481
	private const string string_0 = "mode_";

	// Token: 0x040034AA RID: 13482
	[SerializeField]
	private ScopePrefabCache.ScopeModeInfo[] _scopeModeInfos = new ScopePrefabCache.ScopeModeInfo[0];

	// Token: 0x040034AB RID: 13483
	private int int_0;

	// Token: 0x040034AC RID: 13484
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x040034AD RID: 13485
	[CompilerGenerated]
	private bool bool_1;

	// Token: 0x020024CD RID: 9421
	[Serializable]
	public class ScopeModeInfo
	{
		// Token: 0x0400D9AC RID: 55724
		public GameObject ModeGameObject;

		// Token: 0x0400D9AD RID: 55725
		public CollimatorSight CollimatorSight;

		// Token: 0x0400D9AE RID: 55726
		public OpticSight OpticSight;

		// Token: 0x0400D9AF RID: 55727
		public bool IgnoreOpticsForCameraPlane;
	}

	// Token: 0x020024CE RID: 9422
	[Serializable]
	public struct DistaneAngle
	{
		// Token: 0x0400D9B0 RID: 55728
		public float Distance;

		// Token: 0x0400D9B1 RID: 55729
		public float Angle;
	}

	// Token: 0x020024CF RID: 9423
	[CompilerGenerated]
	[Serializable]
	public class Class564
	{
		// Token: 0x06011579 RID: 71033 RVA: 0x002343F6 File Offset: 0x002325F6
		public bool method_0(ScopePrefabCache.ScopeModeInfo sm)
		{
			return sm.OpticSight != null;
		}

		// Token: 0x0601157A RID: 71034 RVA: 0x00234404 File Offset: 0x00232604
		public bool method_1(ScopePrefabCache.ScopeModeInfo sm)
		{
			return sm.CollimatorSight != null;
		}

		// Token: 0x0400D9B2 RID: 55730
		public static readonly ScopePrefabCache.Class564 class564_0 = new ScopePrefabCache.Class564();

		// Token: 0x0400D9B3 RID: 55731
		public static Func<ScopePrefabCache.ScopeModeInfo, bool> func_0;

		// Token: 0x0400D9B4 RID: 55732
		public static Func<ScopePrefabCache.ScopeModeInfo, bool> func_1;
	}
}
