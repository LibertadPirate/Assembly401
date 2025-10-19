using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000620 RID: 1568
public class SightModVisualControllers : MonoBehaviour
{
	// Token: 0x17000870 RID: 2160
	// (get) Token: 0x06003467 RID: 13415 RVA: 0x00199973 File Offset: 0x00197B73
	// (set) Token: 0x06003468 RID: 13416 RVA: 0x0019997B File Offset: 0x00197B7B
	public SightComponent SightMod
	{
		get
		{
			return this.sightComponent_0;
		}
		set
		{
			this.sightComponent_0 = value;
			this.UpdateSightMode(false);
		}
	}

	// Token: 0x06003469 RID: 13417 RVA: 0x0019998B File Offset: 0x00197B8B
	public void Awake()
	{
		this.Init();
	}

	// Token: 0x0600346A RID: 13418 RVA: 0x00199993 File Offset: 0x00197B93
	public void Init()
	{
		if (this.scopePrefabCache_0 == null)
		{
			this.scopePrefabCache_0 = base.GetComponent<ScopePrefabCache>();
		}
		if (this.scopeZoomHandler_0 == null)
		{
			this.scopeZoomHandler_0 = base.GetComponent<ScopeZoomHandler>();
		}
	}

	// Token: 0x0600346B RID: 13419 RVA: 0x001999C9 File Offset: 0x00197BC9
	public void OnEnable()
	{
		if (this.scopePrefabCache_0 != null)
		{
			this.UpdateSightMode(true);
		}
	}

	// Token: 0x0600346C RID: 13420 RVA: 0x001999E0 File Offset: 0x00197BE0
	public bool TryGetZoomHandler(out ScopeZoomHandler zoomHandler)
	{
		zoomHandler = this.scopeZoomHandler_0;
		return this.scopeZoomHandler_0 != null;
	}

	// Token: 0x0600346D RID: 13421 RVA: 0x0033F23C File Offset: 0x0033D43C
	public void UpdateSightMode(bool setupZeroModeAnyway = false)
	{
		if (this.SightMod != null && !(this.scopePrefabCache_0 == null))
		{
			bool flag = false;
			int i = 0;
			while (i < this.SightMod.ScopesCount)
			{
				if (i < this.SightMod.ScopesSelectedModes.Length)
				{
					if (this.SightMod.GetScopeModesCount(i) != this.scopePrefabCache_0.ModesCount)
					{
						i++;
						continue;
					}
					this.scopePrefabCache_0.SetMode(this.SightMod.ScopesSelectedModes[i]);
					flag = true;
				}
				IL_78:
				if (!flag && setupZeroModeAnyway)
				{
					this.scopePrefabCache_0.SetMode(0);
				}
				return;
			}
			goto IL_78;
		}
	}

	// Token: 0x0600346E RID: 13422 RVA: 0x0033F2D8 File Offset: 0x0033D4D8
	public void ForceChangeScopeState()
	{
		ScopeZoomHandler scopeZoomHandler;
		if (this.TryGetZoomHandler(out scopeZoomHandler))
		{
			scopeZoomHandler.ForceChangeScopeState();
		}
	}

	// Token: 0x0400289F RID: 10399
	private ScopePrefabCache scopePrefabCache_0;

	// Token: 0x040028A0 RID: 10400
	private ScopeZoomHandler scopeZoomHandler_0;

	// Token: 0x040028A1 RID: 10401
	private SightComponent sightComponent_0;
}
