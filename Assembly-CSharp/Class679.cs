using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200092E RID: 2350
public class Class679
{
	// Token: 0x17000B2C RID: 2860
	// (get) Token: 0x06004C17 RID: 19479 RVA: 0x001AA881 File Offset: 0x001A8A81
	public static Class679 Class679_0
	{
		get
		{
			Class679 result;
			if ((result = Class679.Class679_0_1) == null)
			{
				result = (Class679.Class679_0_1 = new Class679());
			}
			return result;
		}
	}

	// Token: 0x06004C18 RID: 19480 RVA: 0x003B00B8 File Offset: 0x003AE2B8
	public void Update()
	{
		int i = 0;
		while (i < this.List_0.Count)
		{
			if (this.List_0[i].method_2())
			{
				i++;
			}
			else
			{
				this.List_0.RemoveAt(i);
			}
		}
	}

	// Token: 0x06004C19 RID: 19481 RVA: 0x001AA897 File Offset: 0x001A8A97
	public Struct160 method_0(Camera currentCamera, UnityEngine.Object owner)
	{
		return this.method_5(currentCamera, owner).Struct160_0;
	}

	// Token: 0x06004C1A RID: 19482 RVA: 0x001AA8A6 File Offset: 0x001A8AA6
	public RenderTexture method_1(Camera currentCamera, UnityEngine.Object owner)
	{
		return this.method_5(currentCamera, owner).Struct160_0.RenderTexture_1;
	}

	// Token: 0x06004C1B RID: 19483 RVA: 0x003B00FC File Offset: 0x003AE2FC
	public void method_2(UnityEngine.Object owner)
	{
		Debug.Log("TryUnregister owner:" + owner.name);
		int i = 0;
		while (i < this.List_0.Count)
		{
			Class679.Class680 @class = this.List_0[i];
			if (@class.method_3(owner))
			{
				@class.List_0.Remove(owner);
				Debug.Log(string.Concat(new string[]
				{
					"SnowRenderer:",
					@class.String_0,
					" owner:",
					owner.name,
					" removed"
				}));
			}
			if (@class.List_0.Count == 0)
			{
				this.List_0.RemoveAt(i);
				@class.Dispose();
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06004C1C RID: 19484 RVA: 0x003B01B8 File Offset: 0x003AE3B8
	public void method_3(UnityEngine.Object owner, Camera currentCamera)
	{
		Class679.Class680 @class = this.method_4(currentCamera);
		if (@class == null)
		{
			Debug.LogError("Invalid currentCamera:" + currentCamera.name);
			return;
		}
		if (@class.method_3(owner))
		{
			@class.List_0.Remove(owner);
			Debug.Log(string.Concat(new string[]
			{
				"SnowRenderer:",
				@class.String_0,
				" owner:",
				owner.name,
				" removed"
			}));
		}
		else
		{
			Debug.LogError("Invalid SnowRenderer data owner:" + owner.name + " camera:" + currentCamera.name);
		}
		if (@class.List_0.Count == 0)
		{
			this.List_0.Remove(@class);
			@class.Dispose();
		}
	}

	// Token: 0x06004C1D RID: 19485 RVA: 0x003B0278 File Offset: 0x003AE478
	[CanBeNull]
	public Class679.Class680 method_4(Camera currentCamera)
	{
		int i = 0;
		Class679.Class680 result = null;
		while (i < this.List_0.Count)
		{
			Class679.Class680 @class = this.List_0[i];
			if (@class.Camera_0 == currentCamera)
			{
				result = @class;
			}
			if (@class.Camera_0 != null)
			{
				i++;
			}
			else
			{
				Debug.Log("SnowRenderer:" + @class.String_0 + " camera is null");
				this.List_0.RemoveAt(i);
				@class.Dispose();
			}
		}
		return result;
	}

	// Token: 0x06004C1E RID: 19486 RVA: 0x003B02F8 File Offset: 0x003AE4F8
	public Class679.Class680 method_5(Camera currentCamera, UnityEngine.Object owner)
	{
		Class679.Class680 @class = this.method_4(currentCamera);
		if (@class == null)
		{
			@class = Class679.Class680.smethod_0(currentCamera);
			@class.List_0.Add(owner);
			this.List_0.Add(@class);
			Debug.Log(string.Concat(new string[]
			{
				"SnowRenderer:",
				currentCamera.name,
				" owner:",
				owner.name,
				" Created"
			}));
		}
		else if (!@class.method_3(owner))
		{
			@class.List_0.Add(owner);
			Debug.Log(string.Concat(new string[]
			{
				"SnowRenderer:",
				currentCamera.name,
				" owner:",
				owner.name,
				" Added"
			}));
		}
		return @class;
	}

	// Token: 0x04004344 RID: 17220
	[NonSerialized]
	public List<Class679.Class680> List_0 = new List<Class679.Class680>();

	// Token: 0x04004345 RID: 17221
	[NonSerialized]
	public static Class679 Class679_0_1;

	// Token: 0x020025C6 RID: 9670
	public class Class680 : IDisposable
	{
		// Token: 0x17002DC8 RID: 11720
		// (get) Token: 0x060117EB RID: 71659 RVA: 0x0023609C File Offset: 0x0023429C
		public string String_0 { get; }

		// Token: 0x17002DC9 RID: 11721
		// (get) Token: 0x060117EC RID: 71660 RVA: 0x002360A4 File Offset: 0x002342A4
		// (set) Token: 0x060117ED RID: 71661 RVA: 0x002360AC File Offset: 0x002342AC
		public Camera Camera_0 { get; set; }

		// Token: 0x17002DCA RID: 11722
		// (get) Token: 0x060117EE RID: 71662 RVA: 0x002360B5 File Offset: 0x002342B5
		// (set) Token: 0x060117EF RID: 71663 RVA: 0x002360BD File Offset: 0x002342BD
		public Struct160 Struct160_0 { get; set; }

		// Token: 0x17002DCB RID: 11723
		// (get) Token: 0x060117F0 RID: 71664 RVA: 0x002360C6 File Offset: 0x002342C6
		public List<UnityEngine.Object> List_0 { get; } = new List<UnityEngine.Object>();

		// Token: 0x060117F1 RID: 71665 RVA: 0x006643FC File Offset: 0x006625FC
		public static Class679.Class680 smethod_0(Camera camera)
		{
			SSAA ssaa;
			camera.TryGetComponent<SSAA>(out ssaa);
			int num = (ssaa != null) ? ssaa.GetInputWidth() : camera.pixelWidth;
			int num2 = (ssaa != null) ? ssaa.GetInputHeight() : camera.pixelHeight;
			return new Class679.Class680(camera.name)
			{
				Camera_0 = camera,
				Struct160_0 = Struct160.smethod_0(num, num2, camera.allowHDR),
				Int_0 = num,
				Int_1 = num2,
				Bool_0 = camera.allowHDR,
				Ssaa_0 = ssaa
			};
		}

		// Token: 0x060117F2 RID: 71666 RVA: 0x002360CE File Offset: 0x002342CE
		public Class680(string name)
		{
			this.String_0 = name;
		}

		// Token: 0x060117F3 RID: 71667 RVA: 0x00664488 File Offset: 0x00662688
		public void Dispose()
		{
			Struct160 struct160_ = this.Struct160_0;
			Struct160.smethod_1(struct160_);
			struct160_ = default(Struct160);
			this.Struct160_0 = struct160_;
			this.Camera_0 = null;
			this.Ssaa_0 = null;
			this.List_0.Clear();
		}

		// Token: 0x060117F4 RID: 71668 RVA: 0x002360E8 File Offset: 0x002342E8
		public int method_0()
		{
			if (!(this.Ssaa_0 != null))
			{
				return this.Camera_0.pixelWidth;
			}
			return this.Ssaa_0.GetInputWidth();
		}

		// Token: 0x060117F5 RID: 71669 RVA: 0x0023610F File Offset: 0x0023430F
		public int method_1()
		{
			if (!(this.Ssaa_0 != null))
			{
				return this.Camera_0.pixelHeight;
			}
			return this.Ssaa_0.GetInputHeight();
		}

		// Token: 0x060117F6 RID: 71670 RVA: 0x006644CC File Offset: 0x006626CC
		public bool method_2()
		{
			if (this.Camera_0 == null)
			{
				return false;
			}
			int num = this.method_0();
			int num2 = this.method_1();
			bool allowHDR = this.Camera_0.allowHDR;
			if (this.Int_0 == num && this.Int_1 == num2 && this.Bool_0 == allowHDR)
			{
				return true;
			}
			Struct160 struct160_ = this.Struct160_0;
			Struct160.smethod_1(struct160_);
			this.Int_0 = num;
			this.Int_1 = num2;
			this.Bool_0 = allowHDR;
			this.Struct160_0 = Struct160.smethod_0(num, num2, allowHDR);
			Debug.Log(string.Format("Data {0} updated to width:{1} height:{2}", this.String_0, this.Int_0, this.Int_1));
			return true;
		}

		// Token: 0x060117F7 RID: 71671 RVA: 0x00664580 File Offset: 0x00662780
		public bool method_3(UnityEngine.Object owner)
		{
			for (int i = 0; i < this.List_0.Count; i++)
			{
				if (this.List_0[i] == owner)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400DDF0 RID: 56816
		[CompilerGenerated]
		[NonSerialized]
		public string String_0_1;

		// Token: 0x0400DDF1 RID: 56817
		[CompilerGenerated]
		[NonSerialized]
		public Camera Camera_0_1;

		// Token: 0x0400DDF2 RID: 56818
		[CompilerGenerated]
		[NonSerialized]
		public Struct160 Struct160_0_1;

		// Token: 0x0400DDF3 RID: 56819
		[CompilerGenerated]
		[NonSerialized]
		public List<UnityEngine.Object> List_0_1;

		// Token: 0x0400DDF4 RID: 56820
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400DDF5 RID: 56821
		[NonSerialized]
		public int Int_1;

		// Token: 0x0400DDF6 RID: 56822
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400DDF7 RID: 56823
		[NonSerialized]
		public SSAA Ssaa_0;
	}
}
