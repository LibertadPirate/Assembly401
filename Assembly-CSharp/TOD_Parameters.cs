using System;

// Token: 0x020000AE RID: 174
[Serializable]
public class TOD_Parameters
{
	// Token: 0x06000417 RID: 1047 RVA: 0x00178310 File Offset: 0x00176510
	public TOD_Parameters()
	{
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00277610 File Offset: 0x00275810
	public TOD_Parameters(TOD_Sky sky)
	{
		this.Cycle = sky.Cycle;
		this.World = sky.World;
		this.Atmosphere = sky.Atmosphere;
		this.Day = sky.Day;
		this.Night = sky.Night;
		this.Sun = sky.Sun;
		this.Moon = sky.Moon;
		this.Light = sky.Light;
		this.Stars = sky.Stars;
		this.Fog = sky.Fog;
		this.Ambient = sky.Ambient;
		this.Reflection = sky.Reflection;
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x002776B4 File Offset: 0x002758B4
	public void ToSky(TOD_Sky sky)
	{
		sky.Cycle = this.Cycle;
		sky.World = this.World;
		sky.Atmosphere = this.Atmosphere;
		sky.Day = this.Day;
		sky.Night = this.Night;
		sky.Sun = this.Sun;
		sky.Moon = this.Moon;
		sky.Light = this.Light;
		sky.Stars = this.Stars;
		sky.Fog = this.Fog;
		sky.Ambient = this.Ambient;
		sky.Reflection = this.Reflection;
	}

	// Token: 0x04000386 RID: 902
	public TOD_CycleParameters Cycle;

	// Token: 0x04000387 RID: 903
	public TOD_WorldParameters World;

	// Token: 0x04000388 RID: 904
	public TOD_AtmosphereParameters Atmosphere;

	// Token: 0x04000389 RID: 905
	public TOD_DayParameters Day;

	// Token: 0x0400038A RID: 906
	public TOD_NightParameters Night;

	// Token: 0x0400038B RID: 907
	public TOD_SunParameters Sun;

	// Token: 0x0400038C RID: 908
	public TOD_MoonParameters Moon;

	// Token: 0x0400038D RID: 909
	public TOD_LightParameters Light;

	// Token: 0x0400038E RID: 910
	public TOD_StarParameters Stars;

	// Token: 0x0400038F RID: 911
	public TOD_FogParameters Fog;

	// Token: 0x04000390 RID: 912
	public TOD_AmbientParameters Ambient;

	// Token: 0x04000391 RID: 913
	public TOD_ReflectionParameters Reflection;
}
