using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Animations;
using UnityEngine;

// Token: 0x0200075F RID: 1887
[Serializable]
public class CustomEffector : IEffector
{
	// Token: 0x06003EC7 RID: 16071 RVA: 0x001A1503 File Offset: 0x0019F703
	public void UpdateActivityTime()
	{
		this.LastActivityTime = Time.time;
	}

	// Token: 0x170009D1 RID: 2513
	// (get) Token: 0x06003EC8 RID: 16072 RVA: 0x001A1510 File Offset: 0x0019F710
	public Vector3 Offset
	{
		get
		{
			return new Vector3(-0.002f, 0f, 0.02f) * (1f - this.PoseBlender.Value);
		}
	}

	// Token: 0x06003EC9 RID: 16073 RVA: 0x003670B0 File Offset: 0x003652B0
	public void Initialize(PlayerSpring playerSpring)
	{
		this.UpdateActivityTime();
		this._aimPose = this.AimPose.Curves.Select(new Func<AnimVal, GClass2793>(CustomEffector.Class543.class543_0.method_0)).ToArray<GClass2793>();
		GClass2793[] aimPose = this._aimPose;
		for (int i = 0; i < aimPose.Length; i++)
		{
			aimPose[i].Initialize(null, playerSpring.HandsPosition, playerSpring.HandsRotation, 1f, 1f, false);
		}
		if (this.RestValues != null)
		{
			this.RestProcessor = new GClass2793(this.RestValues);
			this.RestProcessor.Initialize(null, playerSpring.HandsPosition, playerSpring.HandsRotation, 1f, 1f, false);
		}
		this.InitAimRotation = this.AimPose[0].Vals[1].Intensity;
		this.Inited = true;
	}

	// Token: 0x06003ECA RID: 16074 RVA: 0x00367194 File Offset: 0x00365394
	public void Process(float intensity)
	{
		if (Math.Abs(this.PoseBlender.Value) < 1E-45f)
		{
			return;
		}
		GClass2793[] aimPose = this._aimPose;
		for (int i = 0; i < aimPose.Length; i++)
		{
			aimPose[i].ProcessAtTime(this.PoseBlender.Value, intensity);
		}
	}

	// Token: 0x06003ECB RID: 16075 RVA: 0x003671E4 File Offset: 0x003653E4
	public void ProcessRestPose()
	{
		if (this.RestProcessor != null)
		{
			float num = Time.time - this.LastActivityTime - this.RestDelay;
			if (num > 0f)
			{
				num = Mathf.Clamp01(num * this.RestTransitionSpeed);
				this.RestProcessor.ProcessAtTime(num, 1f);
			}
		}
	}

	// Token: 0x170009D2 RID: 2514
	// (set) Token: 0x06003ECC RID: 16076 RVA: 0x00367234 File Offset: 0x00365434
	public bool Aim
	{
		set
		{
			if (!this.Inited)
			{
				return;
			}
			this.PoseBlender.Target = (float)(value ? 1 : 0);
			this._aimPose[0].Processors[1].Intensity = ((this.PoseBlender.Target == 1f) ? this.InitAimRotation : (-this.InitAimRotation));
		}
	}

	// Token: 0x06003ECD RID: 16077 RVA: 0x001A153C File Offset: 0x0019F73C
	public string DebugOutput()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003ECE RID: 16078 RVA: 0x001A1543 File Offset: 0x0019F743
	public void Clear()
	{
		this.RestValues = null;
		this.RestProcessor = null;
	}

	// Token: 0x040032F4 RID: 13044
	[NonSerialized]
	public bool Inited;

	// Token: 0x040032F5 RID: 13045
	public WalkPreset AimPose;

	// Token: 0x040032F6 RID: 13046
	public float RestTransitionSpeed = 2f;

	// Token: 0x040032F7 RID: 13047
	public float RestDelay = 10f;

	// Token: 0x040032F8 RID: 13048
	public AnimVal RestValues;

	// Token: 0x040032F9 RID: 13049
	public GClass2793[] _aimPose;

	// Token: 0x040032FA RID: 13050
	[NonSerialized]
	public GClass2793 RestProcessor;

	// Token: 0x040032FB RID: 13051
	[NonSerialized]
	public float LastActivityTime;

	// Token: 0x040032FC RID: 13052
	[NonSerialized]
	public float InitAimRotation;

	// Token: 0x040032FD RID: 13053
	public Player.ValueBlender PoseBlender = new Player.ValueBlender(0)
	{
		Speed = 4f
	};

	// Token: 0x040032FE RID: 13054
	[NonSerialized]
	public float PoseNormalTime;

	// Token: 0x040032FF RID: 13055
	[NonSerialized]
	public float AimTarget;

	// Token: 0x020024A5 RID: 9381
	[CompilerGenerated]
	[Serializable]
	public class Class543
	{
		// Token: 0x060114ED RID: 70893 RVA: 0x00233E4D File Offset: 0x0023204D
		public GClass2793 method_0(AnimVal c)
		{
			return new GClass2793(c);
		}

		// Token: 0x0400D8C0 RID: 55488
		public static readonly CustomEffector.Class543 class543_0 = new CustomEffector.Class543();

		// Token: 0x0400D8C1 RID: 55489
		public static Func<AnimVal, GClass2793> func_0;
	}
}
