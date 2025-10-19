using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Animations;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200076C RID: 1900
[Serializable]
public class WalkEffector : IEffector
{
	// Token: 0x170009E4 RID: 2532
	// (get) Token: 0x06003F16 RID: 16150 RVA: 0x001A18F4 File Offset: 0x0019FAF4
	// (set) Token: 0x06003F17 RID: 16151 RVA: 0x001A18FC File Offset: 0x0019FAFC
	public Transform Transform { get; set; }

	// Token: 0x170009E5 RID: 2533
	// (get) Token: 0x06003F18 RID: 16152 RVA: 0x001A1905 File Offset: 0x0019FB05
	// (set) Token: 0x06003F19 RID: 16153 RVA: 0x0036859C File Offset: 0x0036679C
	public float Speed
	{
		get
		{
			return this.Speed_1;
		}
		set
		{
			this.Speed_1 = value;
			Vector2 vector = (this.CurrentWalkPreset == WalkEffector.EWalkPreset.duck) ? this.IntensityMinMax[1] : this.IntensityMinMax[0];
			this.Intensity = Mathf.Lerp(vector.x, vector.y, this.Speed_1);
		}
	}

	// Token: 0x06003F1A RID: 16154 RVA: 0x003685F4 File Offset: 0x003667F4
	public void Initialize(PlayerSpring playerSpring)
	{
		this.Transform = playerSpring.TrackingTransform;
		this.PresetProcessors = this.Presets.Select(new Func<WalkPreset, GClass2793[]>(WalkEffector.Class547.class547_0.method_0)).ToArray<GClass2793[]>();
		this.OverweightPresetProcessors = this.OverweightPresets.Select(new Func<WalkPreset, GClass2793[]>(WalkEffector.Class547.class547_0.method_2)).ToArray<GClass2793[]>();
		foreach (GClass2793 gclass in this.PresetProcessors.SelectMany(new Func<GClass2793[], IEnumerable<GClass2793>>(WalkEffector.Class547.class547_0.method_4)))
		{
			gclass.Initialize(playerSpring.CameraRotation, playerSpring.HandsPosition, playerSpring.HandsRotation, this.Intensity, this.StepFrequency, true);
		}
		foreach (GClass2793 gclass2 in this.OverweightPresetProcessors.SelectMany(new Func<GClass2793[], IEnumerable<GClass2793>>(WalkEffector.Class547.class547_0.method_5)))
		{
			gclass2.Initialize(playerSpring.CameraRotation, playerSpring.HandsPosition, playerSpring.HandsRotation, this.Intensity, this.StepFrequency, true);
		}
	}

	// Token: 0x06003F1B RID: 16155 RVA: 0x00368778 File Offset: 0x00366978
	public void OnStop()
	{
		if (this.PresetProcessors == null)
		{
			return;
		}
		foreach (GClass2793 gclass in this.PresetProcessors[(int)this.CurrentWalkPreset])
		{
			gclass.SetupParentValues(this.Intensity, this.StepFrequency);
			gclass.method_0();
		}
		foreach (GClass2793 gclass2 in this.OverweightPresetProcessors[(int)this.CurrentWalkPreset])
		{
			gclass2.SetupParentValues(this.Intensity, this.StepFrequency);
			gclass2.method_0();
		}
	}

	// Token: 0x06003F1C RID: 16156 RVA: 0x003687FC File Offset: 0x003669FC
	public void Process(float deltaTime)
	{
		GClass2793[] array = this.PresetProcessors[(int)this.CurrentWalkPreset];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ProcessRaw(deltaTime * this.StepFrequency, this.Intensity);
		}
		if (this.Overweight > 0f)
		{
			array = this.OverweightPresetProcessors[(int)this.CurrentWalkPreset];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ProcessRaw(deltaTime * this.StepFrequency, this.Overweight);
			}
		}
	}

	// Token: 0x06003F1D RID: 16157 RVA: 0x001A190D File Offset: 0x0019FB0D
	public string DebugOutput()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003F1E RID: 16158 RVA: 0x001A1914 File Offset: 0x0019FB14
	public void AdjustPose()
	{
		this.Speed = this.Speed_1;
	}

	// Token: 0x04003376 RID: 13174
	public float StepFrequency = 1f;

	// Token: 0x04003377 RID: 13175
	public float Intensity = 1f;

	// Token: 0x04003378 RID: 13176
	public float SideSpeedMultyplyer = 1.6f;

	// Token: 0x04003379 RID: 13177
	public float BackSpeedMultyplyer = 2f;

	// Token: 0x0400337A RID: 13178
	public float Treshold = 0.01f;

	// Token: 0x0400337B RID: 13179
	[NonSerialized]
	public Vector3 LastPosition;

	// Token: 0x0400337C RID: 13180
	[NonSerialized]
	public bool IsWalking;

	// Token: 0x0400337D RID: 13181
	public WalkPreset[] Presets;

	// Token: 0x0400337E RID: 13182
	[FormerlySerializedAs("CameraPresets")]
	public WalkPreset[] OverweightPresets;

	// Token: 0x0400337F RID: 13183
	public GClass2793[][] PresetProcessors;

	// Token: 0x04003380 RID: 13184
	public GClass2793[][] OverweightPresetProcessors;

	// Token: 0x04003381 RID: 13185
	public Vector2[] IntensityMinMax = new Vector2[]
	{
		new Vector2(0.5f, 1.33f),
		new Vector2(0.5f, 0.7f)
	};

	// Token: 0x04003382 RID: 13186
	public float Overweight;

	// Token: 0x04003383 RID: 13187
	public WalkEffector.EWalkPreset CurrentWalkPreset;

	// Token: 0x04003384 RID: 13188
	[NonSerialized]
	public float Speed_1;

	// Token: 0x020024AD RID: 9389
	public enum EWalkPreset
	{
		// Token: 0x0400D902 RID: 55554
		normal,
		// Token: 0x0400D903 RID: 55555
		lame,
		// Token: 0x0400D904 RID: 55556
		sprint,
		// Token: 0x0400D905 RID: 55557
		duck
	}

	// Token: 0x020024AE RID: 9390
	[CompilerGenerated]
	[Serializable]
	public class Class547
	{
		// Token: 0x06011519 RID: 70937 RVA: 0x0023403B File Offset: 0x0023223B
		public GClass2793[] method_0(WalkPreset p)
		{
			return p.Curves.Select(new Func<AnimVal, GClass2793>(WalkEffector.Class547.class547_0.method_1)).ToArray<GClass2793>();
		}

		// Token: 0x0601151A RID: 70938 RVA: 0x0023406C File Offset: 0x0023226C
		public GClass2793 method_1(AnimVal curve)
		{
			return new GClass2793(curve);
		}

		// Token: 0x0601151B RID: 70939 RVA: 0x00234074 File Offset: 0x00232274
		public GClass2793[] method_2(WalkPreset p)
		{
			return p.Curves.Select(new Func<AnimVal, GClass2793>(WalkEffector.Class547.class547_0.method_3)).ToArray<GClass2793>();
		}

		// Token: 0x0601151C RID: 70940 RVA: 0x002340A5 File Offset: 0x002322A5
		public GClass2793 method_3(AnimVal curve)
		{
			return new GClass2793(curve);
		}

		// Token: 0x0601151D RID: 70941 RVA: 0x002340AD File Offset: 0x002322AD
		public IEnumerable<GClass2793> method_4(GClass2793[] presets)
		{
			return presets;
		}

		// Token: 0x0601151E RID: 70942 RVA: 0x002340B0 File Offset: 0x002322B0
		public IEnumerable<GClass2793> method_5(GClass2793[] presets)
		{
			return presets;
		}

		// Token: 0x0400D906 RID: 55558
		public static readonly WalkEffector.Class547 class547_0 = new WalkEffector.Class547();

		// Token: 0x0400D907 RID: 55559
		public static Func<AnimVal, GClass2793> func_0;

		// Token: 0x0400D908 RID: 55560
		public static Func<WalkPreset, GClass2793[]> func_1;

		// Token: 0x0400D909 RID: 55561
		public static Func<AnimVal, GClass2793> func_2;

		// Token: 0x0400D90A RID: 55562
		public static Func<WalkPreset, GClass2793[]> func_3;

		// Token: 0x0400D90B RID: 55563
		public static Func<GClass2793[], IEnumerable<GClass2793>> func_4;

		// Token: 0x0400D90C RID: 55564
		public static Func<GClass2793[], IEnumerable<GClass2793>> func_5;
	}
}
