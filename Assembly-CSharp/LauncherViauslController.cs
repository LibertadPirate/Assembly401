using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200061D RID: 1565
public class LauncherViauslController : MonoBehaviour
{
	// Token: 0x06003456 RID: 13398 RVA: 0x00199867 File Offset: 0x00197A67
	public void Awake()
	{
		this.Init();
	}

	// Token: 0x06003457 RID: 13399 RVA: 0x0033ECDC File Offset: 0x0033CEDC
	public void Init()
	{
		if (this.list_0.Count == 0)
		{
			this.transform_0 = TransformHelperClass.FindTransformRecursiveContains(base.transform, "_sight", false);
			TransformHelperClass.smethod_3(base.transform, "LauncherSight", this.list_0, false, Array.Empty<string>());
		}
	}

	// Token: 0x06003458 RID: 13400 RVA: 0x0019986F File Offset: 0x00197A6F
	public void OnEnable()
	{
		if (this.transform_0 != null && this.list_0.Count > 0)
		{
			this.UpdateSightMode();
		}
	}

	// Token: 0x06003459 RID: 13401 RVA: 0x0033ED2C File Offset: 0x0033CF2C
	public void UpdateSightMode()
	{
		if (this.Launcher != null && !(this.transform_0 == null) && this.list_0.Count != 0)
		{
			Transform transform = this.list_0[this.Launcher.SelectedSight];
			this.transform_0.localRotation = transform.localRotation;
			return;
		}
	}

	// Token: 0x0400288F RID: 10383
	public const string LAUNCHER_SIGHT = "_sight";

	// Token: 0x04002890 RID: 10384
	public const string LAUNCHER_SIGHT_MODE = "LauncherSight";

	// Token: 0x04002891 RID: 10385
	private Transform transform_0;

	// Token: 0x04002892 RID: 10386
	private readonly List<Transform> list_0 = new List<Transform>();

	// Token: 0x04002893 RID: 10387
	public LauncherItemClass Launcher;
}
