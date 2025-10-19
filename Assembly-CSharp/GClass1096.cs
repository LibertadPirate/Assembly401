using System;
using System.Collections.Generic;
using Audio.BackendSettings;
using CommonAssets.Scripts.Audio;
using EFT;
using EFT.Weather;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02000A3A RID: 2618
public class GClass1096
{
	// Token: 0x060054C1 RID: 21697 RVA: 0x003DB3D0 File Offset: 0x003D95D0
	public bool TryGetPreset(int type, out GClass1096.GClass1098 preset)
	{
		if (this.Dictionary_0 != null)
		{
			return this.Dictionary_0.TryGetValue(type, out preset);
		}
		this.Dictionary_0 = new Dictionary<int, GClass1096.GClass1098>();
		if (this.Presets != null)
		{
			foreach (GClass1096.GClass1098 gclass in this.Presets)
			{
				this.Dictionary_0.Add(gclass.GroupType, gclass);
			}
		}
		return this.Dictionary_0.TryGetValue(type, out preset);
	}

	// Token: 0x04004ABF RID: 19135
	[JsonProperty("AudioGroupPresets")]
	public GClass1096.GClass1098[] Presets;

	// Token: 0x04004AC0 RID: 19136
	[JsonProperty("EnvironmentSettings")]
	public GClass1096.GClass1099 EnvironmentSettings = new GClass1096.GClass1099();

	// Token: 0x04004AC1 RID: 19137
	[JsonProperty("PlayerSettings")]
	public GClass1096.GClass1104 PlayerSettings = new GClass1096.GClass1104();

	// Token: 0x04004AC2 RID: 19138
	[JsonProperty("MetaXRAudioPluginSettings")]
	public GClass1096.GClass1106 MetaXRPluginSettings = new GClass1096.GClass1106();

	// Token: 0x04004AC3 RID: 19139
	[JsonProperty("HeadphonesSettings")]
	public GClass1096.GClass1107 HeadphonesSettings = new GClass1096.GClass1107();

	// Token: 0x04004AC4 RID: 19140
	[JsonProperty("OcclusionSettings")]
	public ClientAudioOcclusionSettings OcclusionSettings = new ClientAudioOcclusionSettings();

	// Token: 0x04004AC5 RID: 19141
	[NonSerialized]
	public Dictionary<int, GClass1096.GClass1098> Dictionary_0;

	// Token: 0x02002680 RID: 9856
	public class GClass1097
	{
		// Token: 0x060119C5 RID: 72133 RVA: 0x002373C5 File Offset: 0x002355C5
		public float GetVolume(EPointOfView pointOfView)
		{
			if (!pointOfView.IsFirstPerson())
			{
				return this.TpVolume;
			}
			return this.FpVolume;
		}

		// Token: 0x0400E0EB RID: 57579
		public float FpVolume = 1f;

		// Token: 0x0400E0EC RID: 57580
		public float TpVolume = 1f;
	}

	// Token: 0x02002681 RID: 9857
	public class GClass1098
	{
		// Token: 0x0400E0ED RID: 57581
		public string Name;

		// Token: 0x0400E0EE RID: 57582
		public int GroupType;

		// Token: 0x0400E0EF RID: 57583
		public float OverallVolume;

		// Token: 0x0400E0F0 RID: 57584
		public bool DisabledBinauralByDistance;

		// Token: 0x0400E0F1 RID: 57585
		public float DistanceToAllowBinaural = 60f;

		// Token: 0x0400E0F2 RID: 57586
		public float HeightToAllowBinaural = 10f;

		// Token: 0x0400E0F3 RID: 57587
		public float AngleToAllowBinaural = 30f;
	}

	// Token: 0x02002682 RID: 9858
	public class GClass1099
	{
		// Token: 0x060119C8 RID: 72136 RVA: 0x00237423 File Offset: 0x00235623
		public float GetMultBySurface(BaseBallistic.ESurfaceSound surfaceType)
		{
			if (this.Dictionary_1.Count == 0)
			{
				this.method_0();
			}
			return this.Dictionary_1.GetValueOrDefault(surfaceType, 0f);
		}

		// Token: 0x060119C9 RID: 72137 RVA: 0x0066A4B4 File Offset: 0x006686B4
		public void method_0()
		{
			foreach (GClass1096.GClass1100 gclass in this.SurfaceMultipliers)
			{
				this.Dictionary_1[gclass.SurfaceType] = gclass.VolumeMult;
			}
		}

		// Token: 0x060119CA RID: 72138 RVA: 0x00237449 File Offset: 0x00235649
		public GClass1096.GClass1103 GetSeasonSettings(ESeasonStatus season)
		{
			if (this.Dictionary_0.Count == 0)
			{
				this.method_1();
			}
			return this.Dictionary_0.GetValueOrDefault(season, new GClass1096.GClass1103());
		}

		// Token: 0x060119CB RID: 72139 RVA: 0x0066A518 File Offset: 0x00668718
		public void method_1()
		{
			this.Dictionary_0[ESeasonStatus.Summer] = this.SummerSettings;
			this.Dictionary_0[ESeasonStatus.Autumn] = this.AutumnSettings;
			this.Dictionary_0[ESeasonStatus.Winter] = this.WinterSettings;
			this.Dictionary_0[ESeasonStatus.Spring] = this.SpringSettings;
			this.Dictionary_0[ESeasonStatus.AutumnLate] = this.AutumnLateSettings;
			this.Dictionary_0[ESeasonStatus.SpringEarly] = this.SpringEarlySettings;
			this.Dictionary_0[ESeasonStatus.Storm] = this.StormSettings;
		}

		// Token: 0x0400E0F4 RID: 57588
		public List<GClass1096.GClass1100> SurfaceMultipliers = new List<GClass1096.GClass1100>();

		// Token: 0x0400E0F5 RID: 57589
		public GClass1096.GClass1103 SummerSettings = new GClass1096.GClass1103();

		// Token: 0x0400E0F6 RID: 57590
		public GClass1096.GClass1103 AutumnSettings = new GClass1096.GClass1103();

		// Token: 0x0400E0F7 RID: 57591
		public GClass1096.GClass1103 WinterSettings = new GClass1096.GClass1103();

		// Token: 0x0400E0F8 RID: 57592
		public GClass1096.GClass1103 SpringSettings = new GClass1096.GClass1103();

		// Token: 0x0400E0F9 RID: 57593
		public GClass1096.GClass1103 AutumnLateSettings = new GClass1096.GClass1103();

		// Token: 0x0400E0FA RID: 57594
		public GClass1096.GClass1103 SpringEarlySettings = new GClass1096.GClass1103();

		// Token: 0x0400E0FB RID: 57595
		public GClass1096.GClass1103 StormSettings = new GClass1096.GClass1103();

		// Token: 0x0400E0FC RID: 57596
		[NonSerialized]
		public Dictionary<ESeasonStatus, GClass1096.GClass1103> Dictionary_0 = new Dictionary<ESeasonStatus, GClass1096.GClass1103>();

		// Token: 0x0400E0FD RID: 57597
		[NonSerialized]
		public Dictionary<BaseBallistic.ESurfaceSound, float> Dictionary_1 = new Dictionary<BaseBallistic.ESurfaceSound, float>();
	}

	// Token: 0x02002683 RID: 9859
	public class GClass1100
	{
		// Token: 0x0400E0FE RID: 57598
		public BaseBallistic.ESurfaceSound SurfaceType;

		// Token: 0x0400E0FF RID: 57599
		public float VolumeMult;
	}

	// Token: 0x02002684 RID: 9860
	public class GClass1101
	{
		// Token: 0x0400E100 RID: 57600
		public EWindSpeed WindSpeed;

		// Token: 0x0400E101 RID: 57601
		public float VolumeMult = 1f;
	}

	// Token: 0x02002685 RID: 9861
	public class GClass1102
	{
		// Token: 0x0400E102 RID: 57602
		public RainController.ERainIntensity RainIntensity;

		// Token: 0x0400E103 RID: 57603
		public float IndoorVolumeMult = 1f;

		// Token: 0x0400E104 RID: 57604
		public float OutdoorVolumeMult = 1f;
	}

	// Token: 0x02002686 RID: 9862
	public class GClass1103
	{
		// Token: 0x060119D0 RID: 72144 RVA: 0x0066A628 File Offset: 0x00668828
		public float GetWindMult(EWindSpeed windSpeed)
		{
			if (this.Dictionary_0.Count == 0)
			{
				foreach (GClass1096.GClass1101 gclass in this.WindMultipliers)
				{
					this.Dictionary_0[gclass.WindSpeed] = gclass.VolumeMult;
				}
			}
			return this.Dictionary_0.GetValueOrDefault(windSpeed, 1f);
		}

		// Token: 0x060119D1 RID: 72145 RVA: 0x0066A6AC File Offset: 0x006688AC
		public float GetRainMult(EnvironmentType environment, RainController.ERainIntensity rainIntensity)
		{
			if (this.Dictionary_1.Count == 0)
			{
				foreach (GClass1096.GClass1102 gclass in this.RainSettings)
				{
					this.Dictionary_1[gclass.RainIntensity] = gclass;
				}
			}
			GClass1096.GClass1102 gclass2;
			if (!this.Dictionary_1.TryGetValue(rainIntensity, out gclass2))
			{
				return 1f;
			}
			if (environment != EnvironmentType.Indoor)
			{
				return gclass2.OutdoorVolumeMult;
			}
			return gclass2.IndoorVolumeMult;
		}

		// Token: 0x0400E105 RID: 57605
		public float StepsVolumeMultiplier = 1f;

		// Token: 0x0400E106 RID: 57606
		public List<GClass1096.GClass1101> WindMultipliers = new List<GClass1096.GClass1101>();

		// Token: 0x0400E107 RID: 57607
		public List<GClass1096.GClass1102> RainSettings = new List<GClass1096.GClass1102>();

		// Token: 0x0400E108 RID: 57608
		[NonSerialized]
		public Dictionary<EWindSpeed, float> Dictionary_0 = new Dictionary<EWindSpeed, float>();

		// Token: 0x0400E109 RID: 57609
		[NonSerialized]
		public Dictionary<RainController.ERainIntensity, GClass1096.GClass1102> Dictionary_1 = new Dictionary<RainController.ERainIntensity, GClass1096.GClass1102>();
	}

	// Token: 0x02002687 RID: 9863
	public class GClass1104
	{
		// Token: 0x060119D3 RID: 72147 RVA: 0x002374E7 File Offset: 0x002356E7
		public float GetMultByMovement(EAudioMovementState movementState)
		{
			if (this.Dictionary_0.Count == 0)
			{
				this.method_0();
			}
			return this.Dictionary_0.GetValueOrDefault(movementState, 1f);
		}

		// Token: 0x060119D4 RID: 72148 RVA: 0x0023750D File Offset: 0x0023570D
		public float GetRolloffMultByEnvironment(EnvironmentType environment)
		{
			if (environment != EnvironmentType.Outdoor)
			{
				return this.IndoorRolloffMult;
			}
			return this.OutdoorRolloffMult;
		}

		// Token: 0x060119D5 RID: 72149 RVA: 0x0066A740 File Offset: 0x00668940
		public void method_0()
		{
			foreach (GClass1096.GClass1105 gclass in this.MovementRolloffMultipliers)
			{
				this.Dictionary_0[gclass.MovementState] = gclass.RolloffMultiplier;
			}
		}

		// Token: 0x0400E10A RID: 57610
		public float BaseMaxMovementRolloff = 70f;

		// Token: 0x0400E10B RID: 57611
		public List<GClass1096.GClass1105> MovementRolloffMultipliers = new List<GClass1096.GClass1105>();

		// Token: 0x0400E10C RID: 57612
		public float MinSpeedVolumeMult = 0.15f;

		// Token: 0x0400E10D RID: 57613
		public float MinSpeedRolloffMult = 0.8f;

		// Token: 0x0400E10E RID: 57614
		public float OutdoorRolloffMult = 0.9f;

		// Token: 0x0400E10F RID: 57615
		public float IndoorRolloffMult = 1f;

		// Token: 0x0400E110 RID: 57616
		public GClass1096.GClass1097 SearchSoundVolume = new GClass1096.GClass1097();

		// Token: 0x0400E111 RID: 57617
		[NonSerialized]
		public Dictionary<EAudioMovementState, float> Dictionary_0 = new Dictionary<EAudioMovementState, float>();
	}

	// Token: 0x02002688 RID: 9864
	public class GClass1105
	{
		// Token: 0x0400E112 RID: 57618
		public EAudioMovementState MovementState;

		// Token: 0x0400E113 RID: 57619
		public float RolloffMultiplier = 1f;
	}

	// Token: 0x02002689 RID: 9865
	public class GClass1106
	{
		// Token: 0x060119D8 RID: 72152 RVA: 0x0066A810 File Offset: 0x00668A10
		public bool TryGetSettingsForGroup(BetterAudio.AudioSourceGroupType groupType, out string jsonSettings)
		{
			jsonSettings = string.Empty;
			if (this.Dictionary_0.Count == 0 || this.Dictionary_0.Count != this.audioGroupAcousticSettings.Length)
			{
				this.Dictionary_0.Clear();
				foreach (GClass1096.AudioGroupAcousticBackendSettings audioGroupAcousticBackendSettings in this.audioGroupAcousticSettings)
				{
					this.Dictionary_0[audioGroupAcousticBackendSettings.groupType] = audioGroupAcousticBackendSettings;
				}
			}
			GClass1096.AudioGroupAcousticBackendSettings audioGroupAcousticBackendSettings2;
			if (!this.Dictionary_0.TryGetValue(groupType, out audioGroupAcousticBackendSettings2))
			{
				return false;
			}
			JToken acousticSettings = audioGroupAcousticBackendSettings2.acousticSettings;
			jsonSettings = ((acousticSettings != null) ? acousticSettings.ToString(Formatting.None, Array.Empty<JsonConverter>()) : null);
			return !string.IsNullOrEmpty(jsonSettings);
		}

		// Token: 0x0400E114 RID: 57620
		public bool EnabledPluginErrorChecker = true;

		// Token: 0x0400E115 RID: 57621
		public float OutputVolumeCheckCooldown = 0.3f;

		// Token: 0x0400E116 RID: 57622
		public GClass1096.AudioGroupAcousticBackendSettings[] audioGroupAcousticSettings = Array.Empty<GClass1096.AudioGroupAcousticBackendSettings>();

		// Token: 0x0400E117 RID: 57623
		[NonSerialized]
		public Dictionary<BetterAudio.AudioSourceGroupType, GClass1096.AudioGroupAcousticBackendSettings> Dictionary_0 = new Dictionary<BetterAudio.AudioSourceGroupType, GClass1096.AudioGroupAcousticBackendSettings>();
	}

	// Token: 0x0200268A RID: 9866
	[Serializable]
	public class AudioGroupAcousticBackendSettings
	{
		// Token: 0x0400E118 RID: 57624
		public BetterAudio.AudioSourceGroupType groupType = BetterAudio.AudioSourceGroupType.Environment;

		// Token: 0x0400E119 RID: 57625
		public JToken acousticSettings;
	}

	// Token: 0x0200268B RID: 9867
	public class GClass1107
	{
		// Token: 0x0400E11A RID: 57626
		public float FadeDuration = 0.7f;

		// Token: 0x0400E11B RID: 57627
		public EAudioFadeType FadeIn = EAudioFadeType.InverseExponential;

		// Token: 0x0400E11C RID: 57628
		public EAudioFadeType FadeOut = EAudioFadeType.EaseIn;
	}
}
