using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

// Token: 0x0200095C RID: 2396
public class GClass999 : GInterface55, IDisposable, IAutocullAutomated
{
	// Token: 0x140000F5 RID: 245
	// (add) Token: 0x06004DEF RID: 19951 RVA: 0x003B6E5C File Offset: 0x003B505C
	// (remove) Token: 0x06004DF0 RID: 19952 RVA: 0x003B6E94 File Offset: 0x003B5094
	public event Action<bool> OnVisibilityChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000B74 RID: 2932
	// (get) Token: 0x06004DF1 RID: 19953 RVA: 0x001ABF4A File Offset: 0x001AA14A
	public float Radius { get; }

	// Token: 0x17000B75 RID: 2933
	// (get) Token: 0x06004DF2 RID: 19954 RVA: 0x001ABF52 File Offset: 0x001AA152
	// (set) Token: 0x06004DF3 RID: 19955 RVA: 0x001ABF5A File Offset: 0x001AA15A
	public Vector3 Position { get; set; }

	// Token: 0x17000B76 RID: 2934
	// (get) Token: 0x06004DF4 RID: 19956 RVA: 0x001ABF63 File Offset: 0x001AA163
	// (set) Token: 0x06004DF5 RID: 19957 RVA: 0x001ABF6B File Offset: 0x001AA16B
	public int Index { get; set; } = -1;

	// Token: 0x17000B77 RID: 2935
	// (get) Token: 0x06004DF6 RID: 19958 RVA: 0x001ABF74 File Offset: 0x001AA174
	public float CullDistanceSqr { get; }

	// Token: 0x17000B78 RID: 2936
	// (get) Token: 0x06004DF7 RID: 19959 RVA: 0x001ABF7C File Offset: 0x001AA17C
	// (set) Token: 0x06004DF8 RID: 19960 RVA: 0x001ABF84 File Offset: 0x001AA184
	public bool CullByDistanceOnly { get; set; }

	// Token: 0x17000B79 RID: 2937
	// (get) Token: 0x06004DF9 RID: 19961 RVA: 0x001ABF8D File Offset: 0x001AA18D
	// (set) Token: 0x06004DFA RID: 19962 RVA: 0x001ABF95 File Offset: 0x001AA195
	public float SqrCameraDistance { get; set; }

	// Token: 0x17000B7A RID: 2938
	// (get) Token: 0x06004DFB RID: 19963 RVA: 0x001ABF9E File Offset: 0x001AA19E
	// (set) Token: 0x06004DFC RID: 19964 RVA: 0x001ABFA6 File Offset: 0x001AA1A6
	public bool IsVisible { get; set; }

	// Token: 0x17000B7B RID: 2939
	// (get) Token: 0x06004DFD RID: 19965 RVA: 0x001ABFAF File Offset: 0x001AA1AF
	// (set) Token: 0x06004DFE RID: 19966 RVA: 0x001ABFB7 File Offset: 0x001AA1B7
	public bool IsVisibleByCamera { get; set; }

	// Token: 0x17000B7C RID: 2940
	// (get) Token: 0x06004DFF RID: 19967 RVA: 0x001ABFC0 File Offset: 0x001AA1C0
	public Vector3 ClearTransformPosition
	{
		get
		{
			return this.Position;
		}
	}

	// Token: 0x17000B7D RID: 2941
	// (get) Token: 0x06004E00 RID: 19968 RVA: 0x001ABFC8 File Offset: 0x001AA1C8
	public Vector3 SafeMultithreadedPosition
	{
		get
		{
			return this.Position;
		}
	}

	// Token: 0x17000B7E RID: 2942
	// (get) Token: 0x06004E01 RID: 19969 RVA: 0x001ABFD0 File Offset: 0x001AA1D0
	// (set) Token: 0x06004E02 RID: 19970 RVA: 0x001ABFD8 File Offset: 0x001AA1D8
	public bool IsAutocullVisible
	{
		get
		{
			return this.Bool_5;
		}
		set
		{
			this.Bool_5 = value;
			this.method_0();
		}
	}

	// Token: 0x17000B7F RID: 2943
	// (get) Token: 0x06004E03 RID: 19971 RVA: 0x001ABFE7 File Offset: 0x001AA1E7
	public Bounds AutocullObjectBounds
	{
		get
		{
			return new Bounds(this.Position, Vector3.one * this.Radius);
		}
	}

	// Token: 0x17000B80 RID: 2944
	// (get) Token: 0x06004E04 RID: 19972 RVA: 0x001AC004 File Offset: 0x001AA204
	public bool IsDynamicCullingObject
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004E05 RID: 19973 RVA: 0x001AC007 File Offset: 0x001AA207
	public GClass999(Transform o, float radius, float cullingDistance)
	{
		this.Transform_0 = o;
		this.Radius = radius;
		this.CullDistanceSqr = cullingDistance * cullingDistance;
	}

	// Token: 0x06004E06 RID: 19974 RVA: 0x001AC02D File Offset: 0x001AA22D
	public void SetAutocullingWorkingStatus(bool isWorking)
	{
		this.Bool_6 = isWorking;
	}

	// Token: 0x06004E07 RID: 19975 RVA: 0x001AC036 File Offset: 0x001AA236
	public void CustomUpdate()
	{
		this.Position = this.Transform_0.position;
		if (Singleton<ObservedCullingManager>.Instantiated && this.Index != -1)
		{
			Singleton<ObservedCullingManager>.Instance.UpdateSphere(this);
		}
	}

	// Token: 0x06004E08 RID: 19976 RVA: 0x001AC064 File Offset: 0x001AA264
	public void Register()
	{
		if (Singleton<ObservedCullingManager>.Instantiated)
		{
			this.Index = Singleton<ObservedCullingManager>.Instance.Register(this);
			this.SetAutocullingWorkingStatus(Singleton<ObservedCullingManager>.Instance.IsUsingGrid);
		}
		GClass1237.AddDynamic(this);
	}

	// Token: 0x06004E09 RID: 19977 RVA: 0x003B6ECC File Offset: 0x003B50CC
	public void method_0()
	{
		if (this.Bool_6)
		{
			if (this.Bool_4)
			{
				this.IsVisible = true;
			}
			else
			{
				this.IsVisible = (this.Bool_5 && this.IsVisibleByCamera);
			}
		}
		else
		{
			this.IsVisible = this.Bool_4;
		}
		if (this.IsVisible != this.Bool_3)
		{
			Action<bool> action = this.action_0;
			if (action != null)
			{
				action(this.IsVisible);
			}
			this.Bool_3 = this.IsVisible;
		}
	}

	// Token: 0x06004E0A RID: 19978 RVA: 0x001AC094 File Offset: 0x001AA294
	public void SetVisibility(bool isVisible)
	{
		this.Bool_4 = isVisible;
		this.method_0();
	}

	// Token: 0x06004E0B RID: 19979 RVA: 0x001AC0A3 File Offset: 0x001AA2A3
	public void Dispose()
	{
		if (Singleton<ObservedCullingManager>.Instantiated && this.Index != -1)
		{
			Singleton<ObservedCullingManager>.Instance.Unregister(this);
		}
		GClass1237.RemoveDynamic(this);
		this.Index = -1;
	}

	// Token: 0x040044F3 RID: 17651
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x040044F4 RID: 17652
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040044F5 RID: 17653
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x040044F6 RID: 17654
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040044F7 RID: 17655
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040044F8 RID: 17656
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x040044F9 RID: 17657
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040044FA RID: 17658
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x040044FB RID: 17659
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040044FC RID: 17660
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040044FD RID: 17661
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040044FE RID: 17662
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040044FF RID: 17663
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04004500 RID: 17664
	[NonSerialized]
	public bool Bool_6;
}
