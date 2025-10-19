using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200010E RID: 270
[CreateAssetMenu(fileName = "CoverPointCreatorPresetCollection", menuName = "Scriptable objects/AI/CoverPointCreator Preset Collection")]
public class CoverPointCreatorPresetCollection : ScriptableObject
{
	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000744 RID: 1860 RVA: 0x0017A420 File Offset: 0x00178620
	public List<CoverPointCreatorPreset> Presets
	{
		get
		{
			return this._presets;
		}
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x0017A428 File Offset: 0x00178628
	public static CoverPointCreatorPreset GetDefault()
	{
		return ((CoverPointCreatorPresetCollection)Resources.Load("CoverPointCreatorPresetCollection")).GetPresetByName("Default");
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x00284008 File Offset: 0x00282208
	public CoverPointCreatorPreset GetPresetByName(string name)
	{
		for (int i = 0; i < this._presets.Count; i++)
		{
			if (this._presets[i].Name == name)
			{
				return this._presets[i];
			}
		}
		for (int j = 0; j < this._presets.Count; j++)
		{
			if (this._presets[j].Name == "Default")
			{
				return this._presets[j];
			}
		}
		return null;
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x0017A443 File Offset: 0x00178643
	public void DrawPresetsInspector()
	{
	}

	// Token: 0x0400067E RID: 1662
	[SerializeField]
	private List<CoverPointCreatorPreset> _presets;
}
