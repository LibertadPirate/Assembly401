using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using GPUInstancer;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020007CE RID: 1998
[CreateAssetMenu(menuName = "Seasons/SeasonsGrass")]
[Serializable]
public class SeasonsGrass : ScriptableObject
{
	// Token: 0x17000A47 RID: 2631
	// (get) Token: 0x0600421A RID: 16922 RVA: 0x001A38BE File Offset: 0x001A1ABE
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x0600421B RID: 16923 RVA: 0x00375058 File Offset: 0x00373258
	public void Fix(GPUInstancerDetailPrototype prototype)
	{
		if (this._season == ESeason.Winter)
		{
			prototype.detailDryColor = this._detailDryColor;
			prototype.detailHealthyColor = this._detailHealthyColor;
			prototype.windWaveTintColor = this._windWaveTintColor;
		}
		else if (this._season == ESeason.Spring)
		{
			prototype.detailDryColor = this._detailDryColor;
			prototype.detailHealthyColor = this._detailHealthyColor;
		}
		else if (this._season == ESeason.SpringEarly)
		{
			prototype.detailDryColor = this._detailDryColor;
			prototype.detailHealthyColor = this._detailHealthyColor;
		}
		else if (this._season == ESeason.Autumn)
		{
			prototype.detailDryColor = this._detailDryColor;
			prototype.detailHealthyColor = this._detailHealthyColor;
		}
		else if (this._season == ESeason.AutumnLate)
		{
			prototype.detailDryColor = this._detailDryColor;
			prototype.detailHealthyColor = this._detailHealthyColor;
		}
		if (this._texture != null)
		{
			prototype.prototypeTexture = this._texture;
		}
		else
		{
			SeasonsGrass.Logger.LogWarn("Texture is null", new object[]
			{
				this
			});
		}
		if (this._bump != null)
		{
			prototype.bumpMap = this._bump;
		}
		else
		{
			SeasonsGrass.Logger.LogWarn("BumpMap is null", new object[]
			{
				this
			});
		}
		SeasonsGrass.Logger.LogTrace("SeasonsGrass fixed", new object[]
		{
			this
		});
	}

	// Token: 0x0600421C RID: 16924 RVA: 0x001A38C5 File Offset: 0x001A1AC5
	public Task LoadSummer()
	{
		this._season = ESeason.Summer;
		return this.Load(this.SummerGrass);
	}

	// Token: 0x0600421D RID: 16925 RVA: 0x001A38DA File Offset: 0x001A1ADA
	public Task LoadWinter()
	{
		this._season = ESeason.Winter;
		return this.Load(this.WinterGrass);
	}

	// Token: 0x0600421E RID: 16926 RVA: 0x001A38EF File Offset: 0x001A1AEF
	public Task LoadSpring()
	{
		this._season = ESeason.Spring;
		return this.Load(this.SpringGrass);
	}

	// Token: 0x0600421F RID: 16927 RVA: 0x001A3904 File Offset: 0x001A1B04
	public Task LoadSpringEarly()
	{
		this._season = ESeason.SpringEarly;
		return this.Load(this.SpringEarlyGrass);
	}

	// Token: 0x06004220 RID: 16928 RVA: 0x001A3919 File Offset: 0x001A1B19
	public Task LoadAutumn()
	{
		this._season = ESeason.Autumn;
		return this.Load(this.AutumnGrass);
	}

	// Token: 0x06004221 RID: 16929 RVA: 0x001A392E File Offset: 0x001A1B2E
	public Task LoadAutumnLate()
	{
		this._season = ESeason.AutumnLate;
		return this.Load(this.AutumnLateGrass);
	}

	// Token: 0x06004222 RID: 16930 RVA: 0x001A3943 File Offset: 0x001A1B43
	public void Unload()
	{
		this._texture = null;
		this._bump = null;
	}

	// Token: 0x06004223 RID: 16931 RVA: 0x001A3953 File Offset: 0x001A1B53
	public Task Load(in SeasonGrass seasonGrass)
	{
		if (this._loaded)
		{
			return Task.CompletedTask;
		}
		this._loaded = true;
		return this.LoadAsync(seasonGrass);
	}

	// Token: 0x06004224 RID: 16932 RVA: 0x003751A4 File Offset: 0x003733A4
	public Task LoadAsync(SeasonGrass seasonGrass)
	{
		SeasonsGrass.<LoadAsync>d__24 <LoadAsync>d__;
		<LoadAsync>d__.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		<LoadAsync>d__.seasonsGrass_0 = this;
		<LoadAsync>d__.seasonGrass = seasonGrass;
		<LoadAsync>d__.int_0 = -1;
		<LoadAsync>d__.asyncTaskMethodBuilder_0.Start<SeasonsGrass.<LoadAsync>d__24>(ref <LoadAsync>d__);
		return <LoadAsync>d__.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004225 RID: 16933 RVA: 0x003751F0 File Offset: 0x003733F0
	[ItemCanBeNull]
	public Task<Texture2D> Load(ResourceKey resourceKey)
	{
		SeasonsGrass.<Load>d__25 <Load>d__;
		<Load>d__.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Texture2D>.Create();
		<Load>d__.resourceKey = resourceKey;
		<Load>d__.int_0 = -1;
		<Load>d__.asyncTaskMethodBuilder_0.Start<SeasonsGrass.<Load>d__25>(ref <Load>d__);
		return <Load>d__.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x040035D9 RID: 13785
	[SerializeField]
	private SeasonGrass SummerGrass;

	// Token: 0x040035DA RID: 13786
	[SerializeField]
	private SeasonGrass AutumnGrass;

	// Token: 0x040035DB RID: 13787
	[SerializeField]
	private SeasonGrass AutumnLateGrass;

	// Token: 0x040035DC RID: 13788
	[SerializeField]
	private SeasonGrass SpringGrass;

	// Token: 0x040035DD RID: 13789
	[SerializeField]
	private SeasonGrass SpringEarlyGrass;

	// Token: 0x040035DE RID: 13790
	[SerializeField]
	private SeasonGrass WinterGrass;

	// Token: 0x040035DF RID: 13791
	private bool _loaded;

	// Token: 0x040035E0 RID: 13792
	private ESeason _season;

	// Token: 0x040035E1 RID: 13793
	private Texture2D _texture;

	// Token: 0x040035E2 RID: 13794
	private Texture2D _bump;

	// Token: 0x040035E3 RID: 13795
	private Color _detailHealthyColor;

	// Token: 0x040035E4 RID: 13796
	private Color _detailDryColor;

	// Token: 0x040035E5 RID: 13797
	private Color _windWaveTintColor;
}
