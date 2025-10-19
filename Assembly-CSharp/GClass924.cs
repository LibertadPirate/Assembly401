using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Jobs;
using EFT.UI.WeaponModding;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020007A2 RID: 1954
public abstract class GClass924<T, U> : IDisposable where U : GInterface39
{
	// Token: 0x17000A2D RID: 2605
	// (get) Token: 0x0600413C RID: 16700 RVA: 0x001A3107 File Offset: 0x001A1307
	public virtual GInterface40 ShaderReplacer { get; } = new GClass933();

	// Token: 0x17000A2E RID: 2606
	// (get) Token: 0x0600413D RID: 16701
	public abstract string Folder { get; }

	// Token: 0x17000A2F RID: 2607
	// (get) Token: 0x0600413E RID: 16702 RVA: 0x001A310F File Offset: 0x001A130F
	public virtual string IconCameraName
	{
		get
		{
			return "IconCamera";
		}
	}

	// Token: 0x17000A30 RID: 2608
	// (get) Token: 0x0600413F RID: 16703 RVA: 0x001A3116 File Offset: 0x001A1316
	public virtual Camera RenderCamera
	{
		get
		{
			return this.Camera_0;
		}
	}

	// Token: 0x06004140 RID: 16704 RVA: 0x0036F4C4 File Offset: 0x0036D6C4
	public GClass924()
	{
		string path = Path.Combine(GClass930.Path, BackendConfigAbstractClass.Config.MatchingVersion ?? "Editor");
		this.String_0 = Path.Combine(path, this.Folder);
		this.String_1 = Path.Combine(this.String_0, "index.json");
	}

	// Token: 0x06004141 RID: 16705 RVA: 0x0036F554 File Offset: 0x0036D754
	public Task Init()
	{
		GClass924<T, U>.Struct120 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass924_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass924<T, U>.Struct120>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004142 RID: 16706 RVA: 0x0036F598 File Offset: 0x0036D798
	public void ClearMemoryCache()
	{
		foreach (U icon in this.Dictionary_0.Values)
		{
			GClass924<T, U>.smethod_1(icon);
		}
		this.Dictionary_0.Clear();
		this.Dictionary_1.Clear();
		if (Directory.Exists(this.String_0))
		{
			Directory.Delete(this.String_0, true);
		}
	}

	// Token: 0x06004143 RID: 16707 RVA: 0x0036F620 File Offset: 0x0036D820
	public Task method_0()
	{
		GClass924<T, U>.Struct122 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass924_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass924<T, U>.Struct122>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004144 RID: 16708 RVA: 0x0036F664 File Offset: 0x0036D864
	public Task<Sprite> GetItemSpriteAsync(T item, XYCellSizeStruct size)
	{
		GClass924<T, U>.Struct119 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Sprite>.Create();
		@struct.gclass924_0 = this;
		@struct.item = item;
		@struct.size = size;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass924<T, U>.Struct119>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004145 RID: 16709 RVA: 0x0036F6B8 File Offset: 0x0036D8B8
	public Task method_1(U icon, T item, XYCellSizeStruct size, bool saveToFile, bool requireZeroMip)
	{
		GClass924<T, U>.Struct118 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass924_0 = this;
		@struct.icon = icon;
		@struct.item = item;
		@struct.size = size;
		@struct.saveToFile = saveToFile;
		@struct.requireZeroMip = requireZeroMip;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass924<T, U>.Struct118>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004146 RID: 16710 RVA: 0x0036F728 File Offset: 0x0036D928
	public void method_2(GameObject model, in XYCellSizeStruct textureSize, PreviewPivot previewPivot)
	{
		float num = (float)textureSize.X / (float)textureSize.Y;
		model.transform.SetParent(this.Camera_0.transform);
		if (previewPivot != null)
		{
			model.transform.localPosition = Vector3.zero;
			model.transform.rotation = Quaternion.identity;
			model.transform.localScale = Vector3.one;
			this.PoseModelByPivot(model, this.Camera_0, num, previewPivot.Icon);
		}
		else
		{
			this.Camera_0.orthographic = true;
			Camera camera_ = this.Camera_0;
			Bounds bounds = this.GetBounds(model);
			this.PoseModelByBounds(model, camera_, bounds);
		}
		this.Camera_0.aspect = num;
	}

	// Token: 0x06004147 RID: 16711 RVA: 0x0036F7DC File Offset: 0x0036D9DC
	public Texture2D method_3(in XYCellSizeStruct size)
	{
		int x = size.X;
		int width = x * 2;
		int y = size.Y;
		int height = y * 2;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 16, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 8);
		temporary.name = "IconCreator TextureDouble";
		this.Camera_0.gameObject.SetActive(true);
		this.Camera_0.targetTexture = temporary;
		this.Camera_0.clearFlags = CameraClearFlags.Color;
		this.Camera_0.backgroundColor = new Color(0f, 0f, 0f, 0f);
		this.Camera_0.useOcclusionCulling = false;
		this.IconShadow_0.SetTexDimension(width, height);
		RenderTexture temporary2 = RenderTexture.GetTemporary(x, y);
		temporary2.ClearTexture();
		this.Camera_0.Render();
		Graphics.Blit(temporary, temporary2);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary2;
		Texture2D texture2D = GClass924<T, U>.smethod_0(x, y);
		texture2D.ReadPixels(new Rect(0f, 0f, (float)this.Camera_0.pixelWidth, (float)this.Camera_0.pixelHeight), 0, 0, false);
		texture2D.Apply();
		RenderTexture.active = active;
		this.Camera_0.targetTexture = null;
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
		this.Camera_0.gameObject.SetActive(false);
		return texture2D;
	}

	// Token: 0x06004148 RID: 16712 RVA: 0x001A311E File Offset: 0x001A131E
	public static Texture2D smethod_0(int width, int height)
	{
		return new Texture2D(width, height, TextureFormat.ARGB32, false)
		{
			filterMode = FilterMode.Trilinear,
			name = "Icon"
		};
	}

	// Token: 0x06004149 RID: 16713 RVA: 0x0036F91C File Offset: 0x0036DB1C
	public Sprite method_4(GameObject model, in XYCellSizeStruct size, PreviewPivot previewPivot)
	{
		if (model == null)
		{
			return null;
		}
		GClass924<T, U>.Struct115 @struct = GClass924<T, U>.Struct115.Store();
		GClass924<T, U>.Struct115.Reset();
		this.ShaderReplacer.Replace(model);
		this.method_2(model, size, previewPivot);
		Light[] light_ = this.Light_0;
		for (int i = 0; i < light_.Length; i++)
		{
			light_[i].enabled = true;
		}
		model.SetActive(true);
		Texture2D texture = this.method_3(size);
		model.SetActive(false);
		this.ShaderReplacer.Restore();
		@struct.Restore();
		return GClass924<T, U>.smethod_2(texture);
	}

	// Token: 0x0600414A RID: 16714 RVA: 0x0036F9A0 File Offset: 0x0036DBA0
	public Task method_5(U icon)
	{
		GClass924<T, U>.Struct123 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass924_0 = this;
		@struct.icon = icon;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass924<T, U>.Struct123>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600414B RID: 16715 RVA: 0x0036F9EC File Offset: 0x0036DBEC
	public Task method_6(U icon, string iconPath, XYCellSizeStruct size)
	{
		GClass924<T, U>.Struct121 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass924_0 = this;
		@struct.icon = icon;
		@struct.iconPath = iconPath;
		@struct.size = size;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass924<T, U>.Struct121>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600414C RID: 16716 RVA: 0x001A313B File Offset: 0x001A133B
	public bool method_7(int hash, out U icon)
	{
		return this.Dictionary_0.TryGetValue(hash, out icon);
	}

	// Token: 0x0600414D RID: 16717 RVA: 0x0036FA48 File Offset: 0x0036DC48
	public bool method_8(int hash, out string path)
	{
		path = null;
		int fileId;
		if (!this.Dictionary_1.TryGetValue(hash, out fileId))
		{
			return false;
		}
		path = this.method_9(fileId);
		return File.Exists(path);
	}

	// Token: 0x0600414E RID: 16718 RVA: 0x001A314A File Offset: 0x001A134A
	public string method_9(int fileId)
	{
		return Path.Combine(this.String_0, fileId.ToString() + ".png");
	}

	// Token: 0x0600414F RID: 16719
	public abstract Task<GClass924<T, U>.RenderModelResult> RenderModel(T item, GClass924<T, U>.SpriteFactory spriteFactory);

	// Token: 0x06004150 RID: 16720
	public abstract void PoseModelByPivot(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings settings);

	// Token: 0x06004151 RID: 16721
	public abstract void PoseModelByBounds(GameObject model, Camera camera, in Bounds bounds);

	// Token: 0x06004152 RID: 16722 RVA: 0x001A3168 File Offset: 0x001A1368
	public virtual Bounds GetBounds(GameObject model)
	{
		return WeaponPreview.GetBounds(model);
	}

	// Token: 0x06004153 RID: 16723 RVA: 0x001A3170 File Offset: 0x001A1370
	public static void smethod_1(U icon)
	{
		if (icon.Sprite != null)
		{
			UnityEngine.Object.Destroy(icon.Sprite.texture);
			UnityEngine.Object.Destroy(icon.Sprite);
		}
	}

	// Token: 0x06004154 RID: 16724 RVA: 0x0036FA7C File Offset: 0x0036DC7C
	public virtual void Dispose()
	{
		if (this.Camera_0 == null)
		{
			return;
		}
		this.Camera_0.RemoveAllCommandBuffers();
		if (this.CommandBuffer_0 != null)
		{
			this.CommandBuffer_0.Dispose();
			this.CommandBuffer_0 = null;
		}
		if (this.CommandBuffer_1 != null)
		{
			this.CommandBuffer_1.Dispose();
			this.CommandBuffer_1 = null;
		}
		UnityEngine.Object.DestroyImmediate(this.Camera_0.gameObject);
		this.Camera_0 = null;
	}

	// Token: 0x06004155 RID: 16725 RVA: 0x001A31B0 File Offset: 0x001A13B0
	public static Sprite smethod_2(Texture2D texture)
	{
		return Sprite.Create(texture, new Rect(0f, 0f, (float)texture.width, (float)texture.height), new Vector2(0f, 0f), 100f);
	}

	// Token: 0x06004156 RID: 16726 RVA: 0x001A31E9 File Offset: 0x001A13E9
	public void method_10()
	{
		if (!Directory.Exists(this.String_0))
		{
			Directory.CreateDirectory(this.String_0);
		}
	}

	// Token: 0x040034E1 RID: 13537
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x040034E2 RID: 13538
	[NonSerialized]
	public Dictionary<int, U> Dictionary_0 = new Dictionary<int, U>(1024);

	// Token: 0x040034E3 RID: 13539
	[NonSerialized]
	public Dictionary<int, int> Dictionary_1 = new Dictionary<int, int>(1024);

	// Token: 0x040034E4 RID: 13540
	[CompilerGenerated]
	[NonSerialized]
	public GInterface40 Ginterface40_0;

	// Token: 0x040034E5 RID: 13541
	[NonSerialized]
	public string String_0;

	// Token: 0x040034E6 RID: 13542
	[NonSerialized]
	public string String_1;

	// Token: 0x040034E7 RID: 13543
	[NonSerialized]
	public int? Nullable_0;

	// Token: 0x040034E8 RID: 13544
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040034E9 RID: 13545
	[NonSerialized]
	public int Int_1;

	// Token: 0x040034EA RID: 13546
	[NonSerialized]
	public int Int_2;

	// Token: 0x040034EB RID: 13547
	[NonSerialized]
	public Camera Camera_0;

	// Token: 0x040034EC RID: 13548
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040034ED RID: 13549
	[NonSerialized]
	public IconShadow IconShadow_0;

	// Token: 0x040034EE RID: 13550
	[NonSerialized]
	public Light[] Light_0;

	// Token: 0x040034EF RID: 13551
	[NonSerialized]
	public CommandBuffer CommandBuffer_0;

	// Token: 0x040034F0 RID: 13552
	[NonSerialized]
	public CommandBuffer CommandBuffer_1;

	// Token: 0x040034F1 RID: 13553
	[NonSerialized]
	public GClass931 Gclass931_0 = new GClass931();

	// Token: 0x020024D6 RID: 9430
	// (Invoke) Token: 0x0601158D RID: 71053
	public delegate Task<Sprite> SpriteFactory(GameObject model, PreviewPivot pivot);

	// Token: 0x020024D7 RID: 9431
	public struct RenderModelResult
	{
		// Token: 0x0400D9CC RID: 55756
		public Sprite sprite;

		// Token: 0x0400D9CD RID: 55757
		public bool zeroMipWasLoaded;
	}

	// Token: 0x020024D8 RID: 9432
	public struct Struct115
	{
		// Token: 0x06011590 RID: 71056 RVA: 0x0065A174 File Offset: 0x00658374
		public static GClass924<T, U>.Struct115 Store()
		{
			return new GClass924<T, U>.Struct115
			{
				AmbientEquatorColor = RenderSettings.ambientEquatorColor,
				AmbientGroundColor = RenderSettings.ambientGroundColor,
				AmbientIntensity = RenderSettings.ambientIntensity,
				AmbientLight = RenderSettings.ambientLight,
				AmbientMode = RenderSettings.ambientMode,
				AmbientSkyColor = RenderSettings.ambientSkyColor,
				Fog = RenderSettings.fog
			};
		}

		// Token: 0x06011591 RID: 71057 RVA: 0x002344CA File Offset: 0x002326CA
		public static void Reset()
		{
			RenderSettings.ambientEquatorColor = Color.black;
			RenderSettings.ambientGroundColor = Color.black;
			RenderSettings.ambientIntensity = 0f;
			RenderSettings.ambientLight = Color.black;
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientSkyColor = Color.black;
			RenderSettings.fog = false;
		}

		// Token: 0x06011592 RID: 71058 RVA: 0x0065A1E0 File Offset: 0x006583E0
		public void Restore()
		{
			RenderSettings.ambientEquatorColor = this.AmbientEquatorColor;
			RenderSettings.ambientGroundColor = this.AmbientGroundColor;
			RenderSettings.ambientIntensity = this.AmbientIntensity;
			RenderSettings.ambientLight = this.AmbientLight;
			RenderSettings.ambientMode = this.AmbientMode;
			RenderSettings.ambientSkyColor = this.AmbientSkyColor;
			RenderSettings.fog = this.Fog;
		}

		// Token: 0x0400D9CE RID: 55758
		public Color AmbientEquatorColor;

		// Token: 0x0400D9CF RID: 55759
		public Color AmbientGroundColor;

		// Token: 0x0400D9D0 RID: 55760
		public float AmbientIntensity;

		// Token: 0x0400D9D1 RID: 55761
		public Color AmbientLight;

		// Token: 0x0400D9D2 RID: 55762
		public AmbientMode AmbientMode;

		// Token: 0x0400D9D3 RID: 55763
		public Color AmbientSkyColor;

		// Token: 0x0400D9D4 RID: 55764
		public bool Fog;
	}

	// Token: 0x020024D9 RID: 9433
	[CompilerGenerated]
	public class Class569
	{
		// Token: 0x06011594 RID: 71060 RVA: 0x0065A23C File Offset: 0x0065843C
		public Task<Sprite> method_0(GameObject model, PreviewPivot pivot)
		{
			GClass924<T, U>.Class569.Struct116 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Sprite>.Create();
			@struct.class569_0 = this;
			@struct.model = model;
			@struct.pivot = pivot;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GClass924<T, U>.Class569.Struct116>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400D9D5 RID: 55765
		public GClass924<T, U> gclass924_0;

		// Token: 0x0400D9D6 RID: 55766
		public XYCellSizeStruct size;

		// Token: 0x02003947 RID: 14663
		[StructLayout(LayoutKind.Auto)]
		public struct Struct116 : IAsyncStateMachine
		{
			// Token: 0x06015A38 RID: 88632 RVA: 0x00722320 File Offset: 0x00720520
			public void MoveNext()
			{
				int num = this.int_0;
				GClass924<T, U>.Class569 @class = this.class569_0;
				Sprite result;
				try
				{
					TaskAwaiter taskAwaiter_;
					if (num != 0)
					{
						taskAwaiter_ = @class.gclass924_0.method_0().GetAwaiter();
						if (!taskAwaiter_.IsCompleted)
						{
							this.int_0 = 0;
							this.TaskAwaiter_0 = taskAwaiter_;
							this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, GClass924<T, U>.Class569.Struct116>(ref taskAwaiter_, ref this);
							return;
						}
					}
					else
					{
						taskAwaiter_ = this.TaskAwaiter_0;
						this.TaskAwaiter_0 = default(TaskAwaiter);
						this.int_0 = -1;
					}
					taskAwaiter_.GetResult();
					result = @class.gclass924_0.method_4(this.model, @class.size, this.pivot);
				}
				catch (Exception exception)
				{
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				this.int_0 = -2;
				this.asyncTaskMethodBuilder_0.SetResult(result);
			}

			// Token: 0x06015A39 RID: 88633 RVA: 0x0026399A File Offset: 0x00261B9A
			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
			}

			// Token: 0x040126D3 RID: 75475
			public int int_0;

			// Token: 0x040126D4 RID: 75476
			public AsyncTaskMethodBuilder<Sprite> asyncTaskMethodBuilder_0;

			// Token: 0x040126D5 RID: 75477
			public GClass924<T, U>.Class569 class569_0;

			// Token: 0x040126D6 RID: 75478
			public GameObject model;

			// Token: 0x040126D7 RID: 75479
			public PreviewPivot pivot;

			// Token: 0x040126D8 RID: 75480
			[NonSerialized]
			public TaskAwaiter TaskAwaiter_0;
		}
	}

	// Token: 0x020024DA RID: 9434
	[CompilerGenerated]
	public class Class570
	{
		// Token: 0x06011596 RID: 71062 RVA: 0x0065A290 File Offset: 0x00658490
		public Task<Sprite> method_0(GameObject model, PreviewPivot pivot)
		{
			GClass924<T, U>.Class570.Struct117 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Sprite>.Create();
			@struct.class570_0 = this;
			@struct.model = model;
			@struct.pivot = pivot;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GClass924<T, U>.Class570.Struct117>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400D9D7 RID: 55767
		public GClass924<T, U> gclass924_0;

		// Token: 0x0400D9D8 RID: 55768
		public XYCellSizeStruct size;

		// Token: 0x02003948 RID: 14664
		[StructLayout(LayoutKind.Auto)]
		public struct Struct117 : IAsyncStateMachine
		{
			// Token: 0x06015A3A RID: 88634 RVA: 0x007223F8 File Offset: 0x007205F8
			public void MoveNext()
			{
				int num = this.int_0;
				GClass924<T, U>.Class570 @class = this.class570_0;
				Sprite sprite_;
				try
				{
					TaskAwaiter taskAwaiter_;
					GInterface151 ginterface;
					switch (num)
					{
					case 0:
						taskAwaiter_ = this.TaskAwaiter_0;
						this.TaskAwaiter_0 = default(TaskAwaiter);
						this.int_0 = -1;
						break;
					case 1:
						ginterface = (GInterface151)this.Object_0;
						this.Object_0 = null;
						this.int_0 = -1;
						goto IL_C9;
					case 2:
						ginterface = (GInterface151)this.Object_0;
						this.Object_0 = null;
						this.int_0 = -1;
						goto IL_15A;
					case 3:
						ginterface = (GInterface151)this.Object_0;
						this.Object_0 = null;
						this.int_0 = -1;
						goto IL_1D9;
					default:
						taskAwaiter_ = @class.gclass924_0.method_0().GetAwaiter();
						if (!taskAwaiter_.IsCompleted)
						{
							this.int_0 = 0;
							this.TaskAwaiter_0 = taskAwaiter_;
							this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, GClass924<T, U>.Class570.Struct117>(ref taskAwaiter_, ref this);
							return;
						}
						break;
					}
					taskAwaiter_.GetResult();
					IL_A5:
					if (@class.gclass924_0.Bool_0)
					{
						ginterface = JobScheduler.Yield(EJobPriority.General, null).GetAwaiter();
						if (!ginterface.IsCompleted)
						{
							this.int_0 = 1;
							this.Object_0 = ginterface;
							this.asyncTaskMethodBuilder_0.AwaitOnCompleted<GInterface151, GClass924<T, U>.Class570.Struct117>(ref ginterface, ref this);
							return;
						}
					}
					else
					{
						@class.gclass924_0.Bool_0 = true;
						ginterface = JobScheduler.Yield(EJobPriority.General, null).GetAwaiter();
						if (!ginterface.IsCompleted)
						{
							this.int_0 = 2;
							this.Object_0 = ginterface;
							this.asyncTaskMethodBuilder_0.AwaitOnCompleted<GInterface151, GClass924<T, U>.Class570.Struct117>(ref ginterface, ref this);
							return;
						}
						goto IL_15A;
					}
					IL_C9:
					ginterface.GetResult();
					goto IL_A5;
					IL_15A:
					ginterface.GetResult();
					this.Sprite_0 = @class.gclass924_0.method_4(this.model, @class.size, this.pivot);
					ginterface = JobScheduler.Yield(EJobPriority.General, null).GetAwaiter();
					if (!ginterface.IsCompleted)
					{
						this.int_0 = 3;
						this.Object_0 = ginterface;
						this.asyncTaskMethodBuilder_0.AwaitOnCompleted<GInterface151, GClass924<T, U>.Class570.Struct117>(ref ginterface, ref this);
						return;
					}
					IL_1D9:
					ginterface.GetResult();
					@class.gclass924_0.Bool_0 = false;
					sprite_ = this.Sprite_0;
				}
				catch (Exception exception)
				{
					this.int_0 = -2;
					this.Sprite_0 = null;
					this.asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				this.int_0 = -2;
				this.Sprite_0 = null;
				this.asyncTaskMethodBuilder_0.SetResult(sprite_);
			}

			// Token: 0x06015A3B RID: 88635 RVA: 0x002639A8 File Offset: 0x00261BA8
			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
			}

			// Token: 0x040126D9 RID: 75481
			public int int_0;

			// Token: 0x040126DA RID: 75482
			public AsyncTaskMethodBuilder<Sprite> asyncTaskMethodBuilder_0;

			// Token: 0x040126DB RID: 75483
			public GClass924<T, U>.Class570 class570_0;

			// Token: 0x040126DC RID: 75484
			public GameObject model;

			// Token: 0x040126DD RID: 75485
			public PreviewPivot pivot;

			// Token: 0x040126DE RID: 75486
			[NonSerialized]
			public Sprite Sprite_0;

			// Token: 0x040126DF RID: 75487
			[NonSerialized]
			public TaskAwaiter TaskAwaiter_0;

			// Token: 0x040126E0 RID: 75488
			[NonSerialized]
			public object Object_0;
		}
	}
}
