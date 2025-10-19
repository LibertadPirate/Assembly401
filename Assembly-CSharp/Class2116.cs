using System;
using EFT.SpeedTree;

// Token: 0x02001578 RID: 5496
public abstract class Class2116
{
	// Token: 0x0600AE49 RID: 44617 RVA: 0x0050C540 File Offset: 0x0050A740
	public static GStruct309 smethod_0(in TreeWind.Settings settings)
	{
		return new GStruct309
		{
			Global = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindGlobal,
				ParamA = settings.BaseMaxWindData._ST_WindGlobal,
				ParamB = settings.MaxWindData._ST_WindGlobal_B,
				ParamC = settings.MinWindData._ST_WindGlobal_B
			},
			Branch = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindBranch,
				ParamA = settings.BaseMaxWindData._ST_WindBranch,
				ParamB = settings.MaxWindData._ST_WindBranch_B,
				ParamC = settings.MinWindData._ST_WindBranch_B
			},
			Leaf1Ripple = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindLeaf1Ripple,
				ParamA = settings.BaseMaxWindData._ST_WindLeaf1Ripple,
				ParamB = settings.MaxWindData._ST_WindLeaf1Ripple_B,
				ParamC = settings.MinWindData._ST_WindLeaf1Ripple_B
			},
			Leaf2Ripple = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindLeaf2Ripple,
				ParamA = settings.BaseMaxWindData._ST_WindLeaf2Ripple,
				ParamB = settings.MaxWindData._ST_WindLeaf2Ripple_B,
				ParamC = settings.MinWindData._ST_WindLeaf2Ripple_B
			},
			Leaf1Tumble = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindLeaf1Tumble,
				ParamA = settings.BaseMaxWindData._ST_WindLeaf1Tumble,
				ParamB = settings.MaxWindData._ST_WindLeaf1Tumble_B,
				ParamC = settings.MinWindData._ST_WindLeaf1Tumble_B
			},
			Leaf2Tumble = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindLeaf2Tumble,
				ParamA = settings.BaseMaxWindData._ST_WindLeaf2Tumble,
				ParamB = settings.MaxWindData._ST_WindLeaf2Tumble_B,
				ParamC = settings.MinWindData._ST_WindLeaf2Tumble_B
			},
			Leaf1Twitch = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindLeaf1Twitch,
				ParamA = settings.BaseMaxWindData._ST_WindLeaf1Twitch,
				ParamB = settings.MaxWindData._ST_WindLeaf1Twitch_B,
				ParamC = settings.MinWindData._ST_WindLeaf1Twitch_B
			},
			Leaf2Twitch = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindLeaf2Twitch,
				ParamA = settings.BaseMaxWindData._ST_WindLeaf2Twitch,
				ParamB = settings.MaxWindData._ST_WindLeaf2Twitch_B,
				ParamC = settings.MinWindData._ST_WindLeaf2Twitch_B
			},
			FrondRipple = new GStruct308
			{
				Param = settings.BaseMinWindData._ST_WindFrondRipple,
				ParamA = settings.BaseMaxWindData._ST_WindFrondRipple,
				ParamB = settings.MaxWindData._ST_WindFrondRipple_B,
				ParamC = settings.MinWindData._ST_WindFrondRipple_B
			}
		};
	}
}
