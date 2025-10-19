using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000AF5 RID: 2805
public class SourceContainerClass : IEnumerable, GInterface86
{
	// Token: 0x17000CF4 RID: 3316
	// (get) Token: 0x0600596F RID: 22895 RVA: 0x001B3B64 File Offset: 0x001B1D64
	// (set) Token: 0x06005970 RID: 22896 RVA: 0x001B3B6C File Offset: 0x001B1D6C
	public int ID { get; set; }

	// Token: 0x17000CF5 RID: 3317
	// (get) Token: 0x06005971 RID: 22897 RVA: 0x001B3B75 File Offset: 0x001B1D75
	// (set) Token: 0x06005972 RID: 22898 RVA: 0x001B3B7D File Offset: 0x001B1D7D
	public float ObstructionEffect { get; set; }

	// Token: 0x17000CF6 RID: 3318
	// (get) Token: 0x06005973 RID: 22899 RVA: 0x001B3B86 File Offset: 0x001B1D86
	// (set) Token: 0x06005974 RID: 22900 RVA: 0x001B3B8E File Offset: 0x001B1D8E
	public float PropagationEffect { get; set; }

	// Token: 0x17000CF7 RID: 3319
	// (get) Token: 0x06005975 RID: 22901 RVA: 0x001B3B97 File Offset: 0x001B1D97
	// (set) Token: 0x06005976 RID: 22902 RVA: 0x001B3B9F File Offset: 0x001B1D9F
	public float OcclusionEffect { get; set; }

	// Token: 0x17000CF8 RID: 3320
	// (get) Token: 0x06005977 RID: 22903 RVA: 0x001B3BA8 File Offset: 0x001B1DA8
	// (set) Token: 0x06005978 RID: 22904 RVA: 0x001B3BB0 File Offset: 0x001B1DB0
	public EOcclusionTest OcclusionTest { get; set; }

	// Token: 0x17000CF9 RID: 3321
	// (get) Token: 0x06005979 RID: 22905 RVA: 0x001B3BB9 File Offset: 0x001B1DB9
	// (set) Token: 0x0600597A RID: 22906 RVA: 0x001B3BC1 File Offset: 0x001B1DC1
	public ISpatialAudioRoom CurrentAudioRoom { get; set; } = SourceContainerClass.IspatialAudioRoom_0;

	// Token: 0x17000CFA RID: 3322
	// (get) Token: 0x0600597B RID: 22907 RVA: 0x001B3BCA File Offset: 0x001B1DCA
	public bool IsValid
	{
		get
		{
			return this.Bool_0 && (this.IsLongTermSupported || this.List_0.Count > 0);
		}
	}

	// Token: 0x17000CFB RID: 3323
	// (get) Token: 0x0600597C RID: 22908 RVA: 0x001B3BEE File Offset: 0x001B1DEE
	// (set) Token: 0x0600597D RID: 22909 RVA: 0x001B3BF6 File Offset: 0x001B1DF6
	public bool IsLongTermSupported { get; set; }

	// Token: 0x17000CFC RID: 3324
	// (get) Token: 0x0600597E RID: 22910 RVA: 0x003ECF5C File Offset: 0x003EB15C
	public bool IsPlaying
	{
		get
		{
			using (List<BetterSource>.Enumerator enumerator = this.List_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.PlayBackState == BetterSource.EPlayBackState.Playing)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	// Token: 0x17000CFD RID: 3325
	// (get) Token: 0x0600597F RID: 22911 RVA: 0x001B3BFF File Offset: 0x001B1DFF
	public bool IsOutOfHearingRange
	{
		get
		{
			return !CameraClass.Exist || CameraClass.Instance.SqrDistance(this.CurrentPosition) > this.Float_1;
		}
	}

	// Token: 0x17000CFE RID: 3326
	// (get) Token: 0x06005980 RID: 22912 RVA: 0x001B3C22 File Offset: 0x001B1E22
	public Vector3 CurrentPosition
	{
		get
		{
			return this.method_0();
		}
	}

	// Token: 0x17000CFF RID: 3327
	// (get) Token: 0x06005981 RID: 22913 RVA: 0x001B3C2A File Offset: 0x001B1E2A
	// (set) Token: 0x06005982 RID: 22914 RVA: 0x001B3C32 File Offset: 0x001B1E32
	public float MaxDistance { get; set; }

	// Token: 0x17000D00 RID: 3328
	// (get) Token: 0x06005983 RID: 22915 RVA: 0x001B3C3B File Offset: 0x001B1E3B
	public float SqrMaxDistance
	{
		get
		{
			return this.Float_1;
		}
	}

	// Token: 0x17000D01 RID: 3329
	// (get) Token: 0x06005984 RID: 22916 RVA: 0x001B3C43 File Offset: 0x001B1E43
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x17000D02 RID: 3330
	public BetterSource this[int i]
	{
		get
		{
			return this.List_0[i];
		}
	}

	// Token: 0x14000104 RID: 260
	// (add) Token: 0x06005986 RID: 22918 RVA: 0x003ECFB8 File Offset: 0x003EB1B8
	// (remove) Token: 0x06005987 RID: 22919 RVA: 0x003ECFF0 File Offset: 0x003EB1F0
	public event Action<BetterSource> OnSourceAdded
	{
		[CompilerGenerated]
		add
		{
			Action<BetterSource> action = this.action_0;
			Action<BetterSource> action2;
			do
			{
				action2 = action;
				Action<BetterSource> value2 = (Action<BetterSource>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BetterSource>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BetterSource> action = this.action_0;
			Action<BetterSource> action2;
			do
			{
				action2 = action;
				Action<BetterSource> value2 = (Action<BetterSource>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BetterSource>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000105 RID: 261
	// (add) Token: 0x06005988 RID: 22920 RVA: 0x003ED028 File Offset: 0x003EB228
	// (remove) Token: 0x06005989 RID: 22921 RVA: 0x003ED060 File Offset: 0x003EB260
	public event Action OnSourceRemoved
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000106 RID: 262
	// (add) Token: 0x0600598A RID: 22922 RVA: 0x003ED098 File Offset: 0x003EB298
	// (remove) Token: 0x0600598B RID: 22923 RVA: 0x003ED0D0 File Offset: 0x003EB2D0
	public event Action OnSourcePlayed
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000107 RID: 263
	// (add) Token: 0x0600598C RID: 22924 RVA: 0x003ED108 File Offset: 0x003EB308
	// (remove) Token: 0x0600598D RID: 22925 RVA: 0x003ED140 File Offset: 0x003EB340
	public event Action<int> OnContainerEmpty
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.action_3;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = this.action_3;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000D03 RID: 3331
	// (get) Token: 0x0600598E RID: 22926 RVA: 0x001B3C5E File Offset: 0x001B1E5E
	public Bounds SourceBounds
	{
		get
		{
			return new Bounds(this.CurrentPosition, Vector3.one * 0.15f);
		}
	}

	// Token: 0x17000D04 RID: 3332
	// (get) Token: 0x0600598F RID: 22927 RVA: 0x001B3C7A File Offset: 0x001B1E7A
	// (set) Token: 0x06005990 RID: 22928 RVA: 0x001B3C82 File Offset: 0x001B1E82
	public float MaxOcclusionQualityFactor
	{
		get
		{
			return this.Float_2;
		}
		set
		{
			this.Float_2 = Mathf.Clamp01(value);
		}
	}

	// Token: 0x17000D05 RID: 3333
	// (get) Token: 0x06005991 RID: 22929 RVA: 0x001B3C90 File Offset: 0x001B1E90
	// (set) Token: 0x06005992 RID: 22930 RVA: 0x001B3C98 File Offset: 0x001B1E98
	public bool UseQualityCompression { get; set; }

	// Token: 0x06005993 RID: 22931 RVA: 0x001B3CA1 File Offset: 0x001B1EA1
	public void Initialize(Transform parentTransform, EOcclusionTest test, int id, bool isLongTermSupported = false)
	{
		this.OcclusionTest = test;
		this.ID = id;
		this.IsLongTermSupported = isLongTermSupported;
		this.Transform_0 = parentTransform;
		this.Vector3_0 = parentTransform.position;
		this.Bool_0 = true;
	}

	// Token: 0x06005994 RID: 22932 RVA: 0x003ED178 File Offset: 0x003EB378
	public void AddSource(BetterSource source, bool limit = false)
	{
		if (!this.Bool_0)
		{
			Debug.LogWarning("Container not initialized!");
			return;
		}
		if (this.List_0.Contains(source))
		{
			return;
		}
		source.OnReleased += this.RemoveSource;
		source.OnPlayed += this.method_1;
		this.List_0.Add(source);
		this.Dictionary_0[source.GetInstanceID()] = limit;
		this.method_2();
		Action<BetterSource> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(source);
	}

	// Token: 0x06005995 RID: 22933 RVA: 0x003ED200 File Offset: 0x003EB400
	public void RemoveSource(BetterSource source)
	{
		if (!this.List_0.Contains(source))
		{
			return;
		}
		source.OnReleased -= this.RemoveSource;
		source.OnPlayed -= this.method_1;
		this.List_0.Remove(source);
		this.Dictionary_0.Remove(source.GetInstanceID());
		this.method_2();
		Action action = this.action_1;
		if (action != null)
		{
			action();
		}
		if (this.List_0.Count == 0)
		{
			Action<int> action2 = this.action_3;
			if (action2 == null)
			{
				return;
			}
			action2(this.ID);
		}
	}

	// Token: 0x06005996 RID: 22934 RVA: 0x003ED29C File Offset: 0x003EB49C
	public bool IsSourceAllowedLimit(int sourceInstanceID)
	{
		bool flag;
		return this.Dictionary_0.TryGetValue(sourceInstanceID, out flag) && flag;
	}

	// Token: 0x06005997 RID: 22935 RVA: 0x001B3CD3 File Offset: 0x001B1ED3
	public bool IsOutOfHearingRangeWithOffset(Vector3 targetPos, float offset = 5f)
	{
		offset *= offset;
		return Vector3.SqrMagnitude(this.CurrentPosition - targetPos) > this.Float_1 + offset;
	}

	// Token: 0x06005998 RID: 22936 RVA: 0x001B3CF7 File Offset: 0x001B1EF7
	public void SetPositionOffset(Vector3 offset)
	{
		this.Vector3_1 = offset;
	}

	// Token: 0x06005999 RID: 22937 RVA: 0x001B3D00 File Offset: 0x001B1F00
	public Vector3 method_0()
	{
		if (!(this.Transform_0 == null))
		{
			return this.Transform_0.position + this.Vector3_1;
		}
		return this.Vector3_0;
	}

	// Token: 0x0600599A RID: 22938 RVA: 0x001B3D2D File Offset: 0x001B1F2D
	public void method_1()
	{
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600599B RID: 22939 RVA: 0x003ED2BC File Offset: 0x003EB4BC
	public void method_2()
	{
		this.MaxDistance = float.MinValue;
		for (int i = 0; i < this.List_0.Count; i++)
		{
			BetterSource betterSource = this.List_0[i];
			if (betterSource.MaxDistance > this.MaxDistance)
			{
				this.MaxDistance = betterSource.MaxDistance;
				this.Float_1 = this.MaxDistance * this.MaxDistance;
			}
		}
	}

	// Token: 0x0600599C RID: 22940 RVA: 0x003ED324 File Offset: 0x003EB524
	public void Clear()
	{
		for (int i = this.List_0.Count - 1; i >= 0; i--)
		{
			this.RemoveSource(this.List_0[i]);
		}
		this.CurrentAudioRoom = SourceContainerClass.IspatialAudioRoom_0;
		this.OcclusionTest = EOcclusionTest.None;
		this.OcclusionEffect = 0f;
		this.PropagationEffect = 0f;
		this.ObstructionEffect = 0f;
		this.Transform_0 = null;
		this.Vector3_0 = Vector3.zero;
		this.Bool_0 = false;
		this.MaxDistance = 0f;
		this.Float_1 = 0f;
		this.IsLongTermSupported = true;
		this.UseQualityCompression = false;
		this.Float_2 = 1f;
	}

	// Token: 0x0600599D RID: 22941 RVA: 0x001B3D3F File Offset: 0x001B1F3F
	public Vector3 GetCachedPosition()
	{
		return this.Vector3_0;
	}

	// Token: 0x0600599E RID: 22942 RVA: 0x001B3D47 File Offset: 0x001B1F47
	public void UpdateCachedPosition()
	{
		this.Vector3_0 = this.method_0();
	}

	// Token: 0x0600599F RID: 22943 RVA: 0x001B3D55 File Offset: 0x001B1F55
	public void UpdateOcclusionData(GInterface86 newOcclusionData)
	{
		this.OcclusionEffect = newOcclusionData.OcclusionEffect;
		this.ObstructionEffect = newOcclusionData.ObstructionEffect;
		this.PropagationEffect = newOcclusionData.PropagationEffect;
	}

	// Token: 0x060059A0 RID: 22944 RVA: 0x003ED3D8 File Offset: 0x003EB5D8
	public bool IsOutOfHearingRangeWithOffset(float offset = 0f)
	{
		if (!CameraClass.Exist)
		{
			return true;
		}
		float num = offset * offset;
		return CameraClass.Instance.SqrDistance(this.CurrentPosition) > this.Float_1 + num;
	}

	// Token: 0x060059A1 RID: 22945 RVA: 0x001B3D7B File Offset: 0x001B1F7B
	public IEnumerator GetEnumerator()
	{
		return this.List_0.GetEnumerator();
	}

	// Token: 0x060059A2 RID: 22946 RVA: 0x001B3D8D File Offset: 0x001B1F8D
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x04004F46 RID: 20294
	[NonSerialized]
	public const float Float_0 = 0.15f;

	// Token: 0x04004F47 RID: 20295
	public const int INVALID_ID = -1;

	// Token: 0x04004F48 RID: 20296
	[NonSerialized]
	public static ISpatialAudioRoom IspatialAudioRoom_0 = new GClass1149();

	// Token: 0x04004F49 RID: 20297
	[NonSerialized]
	public List<BetterSource> List_0 = new List<BetterSource>();

	// Token: 0x04004F4A RID: 20298
	[NonSerialized]
	public Dictionary<int, bool> Dictionary_0 = new Dictionary<int, bool>();

	// Token: 0x04004F4B RID: 20299
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04004F4C RID: 20300
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04004F4D RID: 20301
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004F4E RID: 20302
	[NonSerialized]
	public float Float_1;

	// Token: 0x04004F4F RID: 20303
	[NonSerialized]
	public Vector3 Vector3_1 = Vector3.zero;

	// Token: 0x04004F50 RID: 20304
	[NonSerialized]
	public float Float_2 = 1f;

	// Token: 0x04004F51 RID: 20305
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004F52 RID: 20306
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x04004F53 RID: 20307
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x04004F54 RID: 20308
	[CompilerGenerated]
	[NonSerialized]
	public float Float_5;

	// Token: 0x04004F55 RID: 20309
	[CompilerGenerated]
	[NonSerialized]
	public EOcclusionTest EocclusionTest_0;

	// Token: 0x04004F56 RID: 20310
	[CompilerGenerated]
	[NonSerialized]
	public ISpatialAudioRoom IspatialAudioRoom_1;

	// Token: 0x04004F57 RID: 20311
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004F58 RID: 20312
	[CompilerGenerated]
	[NonSerialized]
	public float Float_6;

	// Token: 0x04004F59 RID: 20313
	[CompilerGenerated]
	private Action<BetterSource> action_0;

	// Token: 0x04004F5A RID: 20314
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04004F5B RID: 20315
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x04004F5C RID: 20316
	[CompilerGenerated]
	private Action<int> action_3;

	// Token: 0x04004F5D RID: 20317
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;
}
