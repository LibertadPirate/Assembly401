using System;
using EFT;
using EFT.Animations;
using UnityEngine;

// Token: 0x0200076B RID: 1899
[Serializable]
public class TurnAwayEffector : IEffector
{
	// Token: 0x170009D9 RID: 2521
	// (set) Token: 0x06003F06 RID: 16134 RVA: 0x001A183A File Offset: 0x0019FA3A
	public bool IsInPronePose
	{
		set
		{
			this.IsInProne = value;
			this.UpdatePreset();
		}
	}

	// Token: 0x170009DA RID: 2522
	// (set) Token: 0x06003F07 RID: 16135 RVA: 0x001A1849 File Offset: 0x0019FA49
	public bool LeftStance
	{
		set
		{
			this.IsLeftStance = value;
		}
	}

	// Token: 0x170009DB RID: 2523
	// (set) Token: 0x06003F08 RID: 16136 RVA: 0x001A1852 File Offset: 0x0019FA52
	public bool InMountState
	{
		set
		{
			this.IsInMountState = value;
		}
	}

	// Token: 0x170009DC RID: 2524
	// (set) Token: 0x06003F09 RID: 16137 RVA: 0x001A185B File Offset: 0x0019FA5B
	public bool IsPistol
	{
		set
		{
			this.IsPistol_1 = value;
			this.UpdatePreset();
		}
	}

	// Token: 0x170009DD RID: 2525
	// (get) Token: 0x06003F0A RID: 16138 RVA: 0x001A186A File Offset: 0x0019FA6A
	public Vector3 Position
	{
		get
		{
			return this.Position_1;
		}
	}

	// Token: 0x170009DE RID: 2526
	// (get) Token: 0x06003F0B RID: 16139 RVA: 0x001A1872 File Offset: 0x0019FA72
	public Vector3 Rotation
	{
		get
		{
			return this.Rotation_1;
		}
	}

	// Token: 0x170009DF RID: 2527
	// (set) Token: 0x06003F0C RID: 16140 RVA: 0x001A187A File Offset: 0x0019FA7A
	public float FovScale
	{
		set
		{
			this.FovInput = value;
			this.FovScale_1 = ((this.Pov == EPointOfView.ThirdPerson) ? 1f : this.FovInput);
			this.NormalFovScale = Mathf.InverseLerp(0.65f, 1f, this.FovScale_1);
		}
	}

	// Token: 0x170009E0 RID: 2528
	// (set) Token: 0x06003F0D RID: 16141 RVA: 0x001A18BA File Offset: 0x0019FABA
	public EPointOfView PointOfView
	{
		set
		{
			this.Pov = value;
			this.FovScale = this.FovInput;
			this.UpdatePreset();
		}
	}

	// Token: 0x170009E1 RID: 2529
	// (get) Token: 0x06003F0E RID: 16142 RVA: 0x001A18D5 File Offset: 0x0019FAD5
	public Vector3 CameraShift
	{
		get
		{
			return this.CameraShift_1;
		}
	}

	// Token: 0x170009E2 RID: 2530
	// (get) Token: 0x06003F0F RID: 16143 RVA: 0x001A18DD File Offset: 0x0019FADD
	public Vector3 LElbowShift
	{
		get
		{
			return this.LElbowShift_1;
		}
	}

	// Token: 0x170009E3 RID: 2531
	// (get) Token: 0x06003F10 RID: 16144 RVA: 0x001A18E5 File Offset: 0x0019FAE5
	public Vector3 RElbowShift
	{
		get
		{
			return this.RElbowShift_1;
		}
	}

	// Token: 0x06003F11 RID: 16145 RVA: 0x00368158 File Offset: 0x00366358
	public void Initialize(PlayerSpring playerSpring)
	{
		foreach (TurnAwayPose turnAwayPose in new TurnAwayPose[]
		{
			this._rifleShift,
			this._pistolShift,
			this._proneShift
		})
		{
			TurnAwayEffector.AnimVal[] array2 = turnAwayPose.Pos;
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].Initialize();
			}
			array2 = turnAwayPose.Rot;
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].Initialize();
			}
		}
		TurnAwayPose[] array = this._elbows;
		for (int i = 0; i < array.Length; i++)
		{
			TurnAwayEffector.AnimVal[] array2 = array[i].Pos;
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].Initialize();
			}
		}
		this.UpdatePreset();
	}

	// Token: 0x06003F12 RID: 16146 RVA: 0x0036821C File Offset: 0x0036641C
	public void UpdatePreset()
	{
		this.CurrentShift = (this.IsInProne ? this._proneShift : (this.IsPistol_1 ? this._pistolShift : this._rifleShift));
		this.MaxZShift = ((this.Pov == EPointOfView.FirstPerson) ? this.CurrentShift.Pos[1].Intensity : this.CurrentShift.Pos[1].AltIntensity);
	}

	// Token: 0x06003F13 RID: 16147 RVA: 0x0036828C File Offset: 0x0036648C
	public void Process(float deltaTime)
	{
		this.Position_1 = (this.Rotation_1 = (this.LElbowShift_1 = (this.RElbowShift_1 = (this.CameraShift_1 = Vector3.zero))));
		float num = this.OverlapsWithPlayer ? (this.OverlapDepth / this._playerOverlapThreshold) : (this.OverlapDepth / this._turnAwayThreshold);
		if (this.IsInMountState)
		{
			num = Mathf.Clamp(num, 0f, 1f);
		}
		this.OverlapValue = Mathf.Lerp(this.OverlapValue, num, (num > this.OverlapValue) ? (this._inSmoothTime * deltaTime) : (this._outSmoothTime * deltaTime));
		if (this.OverlapValue <= 0.001f)
		{
			return;
		}
		float b = (float)((this.OverlapValue > 1f) ? 1 : 0);
		this.Blend = Mathf.Lerp(this.Blend, b, this._blendSpeed * deltaTime);
		TurnAwayEffector.AnimVal[] array = this.CurrentShift.Pos;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Process(ref this.Position_1, this.OverlapValue, this.Pov, this.Blend);
		}
		this.Position_1.y = Mathf.Clamp(this.Position_1.y * this.FovScale_1, 0f, this.MaxZShift - this.OriginZShift);
		array = this.CurrentShift.Rot;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Process(ref this.Rotation_1, this.OverlapValue, this.Pov, this.Blend);
		}
		array = this._elbows[0].Pos;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Process(ref this.LElbowShift_1, this.OverlapValue, this.Pov, this.Blend);
		}
		array = this._elbows[1].Pos;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Process(ref this.RElbowShift_1, this.OverlapValue, this.Pov, this.Blend);
		}
		if (this.Pov != EPointOfView.FirstPerson)
		{
			return;
		}
		this.CameraZShift = Mathf.Lerp(this.CameraZShift, (this.OverlapValue > 1f) ? this._cameraShiftAtMaxOverlap : (this.CameraShiftCurve.Evaluate(this.OverlapValue) * this.NormalFovScale), deltaTime * this._blendSpeed);
		this.CameraShift_1 = new Vector3(0f, 0f, this.CameraZShift);
	}

	// Token: 0x06003F14 RID: 16148 RVA: 0x001A18ED File Offset: 0x0019FAED
	public string DebugOutput()
	{
		throw new NotImplementedException();
	}

	// Token: 0x04003351 RID: 13137
	public float OverlapValue;

	// Token: 0x04003352 RID: 13138
	[SerializeField]
	public TurnAwayPose _rifleShift;

	// Token: 0x04003353 RID: 13139
	[SerializeField]
	public TurnAwayPose _pistolShift;

	// Token: 0x04003354 RID: 13140
	[SerializeField]
	public TurnAwayPose _proneShift;

	// Token: 0x04003355 RID: 13141
	[SerializeField]
	public TurnAwayPose[] _elbows;

	// Token: 0x04003356 RID: 13142
	[NonSerialized]
	public TurnAwayPose CurrentShift;

	// Token: 0x04003357 RID: 13143
	[SerializeField]
	public float _blendSpeed = 10f;

	// Token: 0x04003358 RID: 13144
	[SerializeField]
	public float _turnAwayThreshold = 0.5f;

	// Token: 0x04003359 RID: 13145
	[SerializeField]
	public float _turnAwayLeftStanceThreshold = 0.09f;

	// Token: 0x0400335A RID: 13146
	[SerializeField]
	public float _playerOverlapThreshold = 0.6f;

	// Token: 0x0400335B RID: 13147
	[SerializeField]
	public float _playerLeftStanceOverlapThreshold = 0.09f;

	// Token: 0x0400335C RID: 13148
	[SerializeField]
	public float _inSmoothTime = 5f;

	// Token: 0x0400335D RID: 13149
	[SerializeField]
	public float _outSmoothTime = 5f;

	// Token: 0x0400335E RID: 13150
	[NonSerialized]
	public EPointOfView Pov = EPointOfView.ThirdPerson;

	// Token: 0x0400335F RID: 13151
	[NonSerialized]
	public bool IsPistol_1;

	// Token: 0x04003360 RID: 13152
	[NonSerialized]
	public bool IsInProne;

	// Token: 0x04003361 RID: 13153
	[NonSerialized]
	public bool IsLeftStance;

	// Token: 0x04003362 RID: 13154
	[NonSerialized]
	public bool IsInMountState;

	// Token: 0x04003363 RID: 13155
	public bool IsDirty = true;

	// Token: 0x04003364 RID: 13156
	[NonSerialized]
	public float FovInput = 1f;

	// Token: 0x04003365 RID: 13157
	public bool OverlapsWithPlayer;

	// Token: 0x04003366 RID: 13158
	public float OverlapDepth;

	// Token: 0x04003367 RID: 13159
	public float OriginZShift;

	// Token: 0x04003368 RID: 13160
	[NonSerialized]
	public float FovScale_1;

	// Token: 0x04003369 RID: 13161
	[NonSerialized]
	public float NormalFovScale;

	// Token: 0x0400336A RID: 13162
	public float Overlap;

	// Token: 0x0400336B RID: 13163
	[NonSerialized]
	public float Blend;

	// Token: 0x0400336C RID: 13164
	public AnimationCurve CameraShiftCurve;

	// Token: 0x0400336D RID: 13165
	[NonSerialized]
	public Vector3 Position_1;

	// Token: 0x0400336E RID: 13166
	[NonSerialized]
	public Vector3 Rotation_1;

	// Token: 0x0400336F RID: 13167
	[NonSerialized]
	public Vector3 CameraShift_1;

	// Token: 0x04003370 RID: 13168
	[NonSerialized]
	public Vector3 LElbowShift_1;

	// Token: 0x04003371 RID: 13169
	[NonSerialized]
	public Vector3 RElbowShift_1;

	// Token: 0x04003372 RID: 13170
	[NonSerialized]
	public float CameraZShift;

	// Token: 0x04003373 RID: 13171
	[NonSerialized]
	public float MaxZShift = 0.4f;

	// Token: 0x04003374 RID: 13172
	[SerializeField]
	public float _cameraShiftAtMaxOverlap = 0.02f;

	// Token: 0x020024AC RID: 9388
	[Serializable]
	public class AnimVal
	{
		// Token: 0x06011514 RID: 70932 RVA: 0x00234011 File Offset: 0x00232211
		public void Initialize()
		{
			this.Component_1 = (int)this.Component;
		}

		// Token: 0x06011515 RID: 70933 RVA: 0x006583E8 File Offset: 0x006565E8
		public virtual void Process(ref Vector3 vec, float value, EPointOfView pov, float weight)
		{
			if (pov == EPointOfView.FirstPerson)
			{
				vec[this.Component_1] = this.Curve.Evaluate(value) * Mathf.Lerp(this.Intensity, this.Intensity1, weight);
				return;
			}
			vec[this.Component_1] = this.Curve.Evaluate(value) * Mathf.Lerp(this.AltIntensity, this.AltIntensity1, weight);
		}

		// Token: 0x0400D8FA RID: 55546
		public float Intensity;

		// Token: 0x0400D8FB RID: 55547
		public float AltIntensity;

		// Token: 0x0400D8FC RID: 55548
		public float Intensity1;

		// Token: 0x0400D8FD RID: 55549
		public float AltIntensity1;

		// Token: 0x0400D8FE RID: 55550
		public AnimationCurve Curve;

		// Token: 0x0400D8FF RID: 55551
		public TurnAwayEffector.AnimVal.ComponentType Component;

		// Token: 0x0400D900 RID: 55552
		[NonSerialized]
		public int Component_1;

		// Token: 0x02003946 RID: 14662
		public enum ComponentType
		{
			// Token: 0x040126D0 RID: 75472
			X,
			// Token: 0x040126D1 RID: 75473
			Y,
			// Token: 0x040126D2 RID: 75474
			Z
		}
	}
}
