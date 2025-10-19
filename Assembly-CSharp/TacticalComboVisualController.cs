using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000621 RID: 1569
public class TacticalComboVisualController : MonoBehaviour
{
	// Token: 0x06003470 RID: 13424 RVA: 0x001999FE File Offset: 0x00197BFE
	public void Awake()
	{
		this.Init();
	}

	// Token: 0x06003471 RID: 13425 RVA: 0x0033F2F8 File Offset: 0x0033D4F8
	public void Init()
	{
		this.light_0 = base.GetComponentsInChildren<Light>(true);
		this.laserBeam_0 = base.GetComponentsInChildren<LaserBeam>(true);
		if (this.list_0.Count == 0)
		{
			List<Transform> list = TransformHelperClass.smethod_4(base.transform, "mode_", false, Array.Empty<string>());
			if (list == null || list.Count == 0)
			{
				Debug.LogErrorFormat(base.transform, "There is no '{0}XXX' transforms in {1}", new object[]
				{
					"mode_",
					base.transform.name
				});
				return;
			}
			this.transform_0 = list.Find(new Predicate<Transform>(TacticalComboVisualController.Class431.class431_0.method_0));
			if (this.transform_0 == null)
			{
				Debug.LogErrorFormat(base.transform, "There is no {0} in {1}", new object[]
				{
					"mode_000",
					base.transform.name
				});
				return;
			}
			list.Remove(this.transform_0);
			this.list_0.AddRange(list);
		}
	}

	// Token: 0x06003472 RID: 13426 RVA: 0x0033F408 File Offset: 0x0033D608
	public void UpdateBeams(bool isYourPlayer = false)
	{
		if (this.LightMod == null)
		{
			return;
		}
		if (this.transform_0 != null)
		{
			this.transform_0.gameObject.SetActive(!this.LightMod.IsActive);
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.list_0[i].gameObject.SetActive(this.LightMod.IsActive && this.LightMod.SelectedMode == i);
		}
		for (int j = 0; j < this.laserBeam_0.Length; j++)
		{
			this.laserBeam_0[j].SetOwner(isYourPlayer);
		}
	}

	// Token: 0x06003473 RID: 13427 RVA: 0x00199A06 File Offset: 0x00197C06
	public void SetPointOfView(EPointOfView pointOfView)
	{
	}

	// Token: 0x040028A2 RID: 10402
	public const string DISABLED_TRANSFORM_NAME = "mode_000";

	// Token: 0x040028A3 RID: 10403
	public const string LIGHT_BEAM_TRANSFORM_NAME = "mode_";

	// Token: 0x040028A4 RID: 10404
	private readonly List<Transform> list_0 = new List<Transform>();

	// Token: 0x040028A5 RID: 10405
	public LightComponent LightMod;

	// Token: 0x040028A6 RID: 10406
	private Transform transform_0;

	// Token: 0x040028A7 RID: 10407
	[SerializeField]
	private float _shadowNearPlaneShift = 0.05f;

	// Token: 0x040028A8 RID: 10408
	private Light[] light_0;

	// Token: 0x040028A9 RID: 10409
	private LaserBeam[] laserBeam_0;

	// Token: 0x020023D4 RID: 9172
	[CompilerGenerated]
	[Serializable]
	public class Class431
	{
		// Token: 0x06011264 RID: 70244 RVA: 0x002324C4 File Offset: 0x002306C4
		public bool method_0(Transform mod)
		{
			return mod.name == "mode_000";
		}

		// Token: 0x0400D5A3 RID: 54691
		public static readonly TacticalComboVisualController.Class431 class431_0 = new TacticalComboVisualController.Class431();

		// Token: 0x0400D5A4 RID: 54692
		public static Predicate<Transform> predicate_0;
	}
}
