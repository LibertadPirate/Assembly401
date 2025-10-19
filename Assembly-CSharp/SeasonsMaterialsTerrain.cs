using System;
using System.Threading.Tasks;
using JBooth.MicroSplat;
using Sirenix.OdinInspector;
using UnityEngine;

// Token: 0x020007D7 RID: 2007
public class SeasonsMaterialsTerrain : SerializedMonoBehaviour, GInterface43
{
	// Token: 0x17000A4F RID: 2639
	// (get) Token: 0x06004280 RID: 17024 RVA: 0x001A3E66 File Offset: 0x001A2066
	public static LoggerClass LoggerClass
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x06004281 RID: 17025 RVA: 0x00375D20 File Offset: 0x00373F20
	public void Start()
	{
		SeasonsMaterialsFixer instance = MonoBehaviourSingleton<SeasonsMaterialsFixer>.Instance;
		if (instance != null)
		{
			instance.Add(this);
			return;
		}
		SeasonsMaterialsTerrain.LoggerClass.LogError("Can't find SeasonsMaterialsFixer.Instance", Array.Empty<object>());
	}

	// Token: 0x06004282 RID: 17026 RVA: 0x00375D58 File Offset: 0x00373F58
	public void OnDestroy()
	{
		SeasonsMaterialsFixer instance = MonoBehaviourSingleton<SeasonsMaterialsFixer>.Instance;
		if (instance != null)
		{
			instance.Remove(this);
		}
	}

	// Token: 0x06004283 RID: 17027 RVA: 0x001A3E6D File Offset: 0x001A206D
	public Task LoadSummer()
	{
		SeasonsMaterialsTerrain.LoggerClass.LogTrace("LoadSummer", new object[]
		{
			this
		});
		MicroSplatObject.currentSeason = TextureArrayConfig.Season.Summer;
		return Task.CompletedTask;
	}

	// Token: 0x06004284 RID: 17028 RVA: 0x001A3E93 File Offset: 0x001A2093
	public Task LoadWinter()
	{
		SeasonsMaterialsTerrain.LoggerClass.LogTrace("LoadWinter", new object[]
		{
			this
		});
		MicroSplatObject.currentSeason = TextureArrayConfig.Season.Winter;
		return Task.CompletedTask;
	}

	// Token: 0x06004285 RID: 17029 RVA: 0x001A3EB9 File Offset: 0x001A20B9
	public Task LoadSpring()
	{
		SeasonsMaterialsTerrain.LoggerClass.LogTrace("LoadSpring", new object[]
		{
			this
		});
		MicroSplatObject.currentSeason = TextureArrayConfig.Season.Spring;
		return Task.CompletedTask;
	}

	// Token: 0x06004286 RID: 17030 RVA: 0x001A3EDF File Offset: 0x001A20DF
	public Task LoadSpringEarly()
	{
		SeasonsMaterialsTerrain.LoggerClass.LogTrace("LoadSpringEarly", new object[]
		{
			this
		});
		MicroSplatObject.currentSeason = TextureArrayConfig.Season.SpringEarly;
		return Task.CompletedTask;
	}

	// Token: 0x06004287 RID: 17031 RVA: 0x001A3F05 File Offset: 0x001A2105
	public Task LoadAutumn()
	{
		SeasonsMaterialsTerrain.LoggerClass.LogTrace("LoadAutumn", new object[]
		{
			this
		});
		MicroSplatObject.currentSeason = TextureArrayConfig.Season.Autumn;
		return Task.CompletedTask;
	}

	// Token: 0x06004288 RID: 17032 RVA: 0x001A3F2B File Offset: 0x001A212B
	public Task LoadAutumnLate()
	{
		SeasonsMaterialsTerrain.LoggerClass.LogTrace("LoadAutumnLate", new object[]
		{
			this
		});
		MicroSplatObject.currentSeason = TextureArrayConfig.Season.AutumnLate;
		return Task.CompletedTask;
	}

	// Token: 0x06004289 RID: 17033 RVA: 0x00375D7C File Offset: 0x00373F7C
	public void Fix()
	{
		if (this._terrains == null)
		{
			SeasonsMaterialsTerrain.LoggerClass.LogError("_terrains is null", new object[]
			{
				this
			});
			return;
		}
		for (int i = 0; i < this._terrains.Length; i++)
		{
			MicroSplatTerrain microSplatTerrain = this._terrains[i];
			SeasonsMaterialsTerrain.LoggerClass.LogTrace("ApplySeasonMaterial to:" + microSplatTerrain.gameObject.name, new object[]
			{
				this
			});
			microSplatTerrain.ApplySeasonMaterial();
			microSplatTerrain.Sync();
		}
		for (int j = 0; j < this._terrains.Length; j++)
		{
			this._terrains[j].UnloadUnusedSeasonMaterials();
		}
		Resources.UnloadUnusedAssets();
	}

	// Token: 0x0600428A RID: 17034 RVA: 0x001A3F51 File Offset: 0x001A2151
	public void Unload()
	{
	}

	// Token: 0x040035F7 RID: 13815
	[SerializeField]
	public MicroSplatTerrain[] _terrains;
}
